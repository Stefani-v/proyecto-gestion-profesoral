#requires -Version 5.1
<#
.SYNOPSIS
    Coleccion de pruebas de la v3 de Gestion Profesoral (control de acceso).

.DESCRIPTION
    Cubre login, 401, 403, token alterado, token vencido, criterio 7 en vivo,
    CRUD de usuarios y roles, invariantes y verificacion de hashes.

    Requiere la pila levantada:
        docker compose up -d --build
    y el servicio db-init en verde.

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File docs/pruebas_v3.ps1
    pwsh docs/pruebas_v3.ps1 -Base http://localhost:8036/api

.NOTES
    Cada caso imprime PASS o FAIL. Termina con codigo 1 si algun caso falla.
#>
param(
    [string]$Base = "http://localhost:8036/api"
)

$ErrorActionPreference = "Stop"

$script:Total = 0
$script:Fallidos = 0
$script:Fallos = @()

function Invoke-Api {
    param(
        [Parameter(Mandatory)][string]$Metodo,
        [Parameter(Mandatory)][string]$Ruta,
        $Cuerpo,
        [string]$Token
    )

    $parametros = @{
        Uri             = "$Base$Ruta"
        Method          = $Metodo
        UseBasicParsing = $true
        TimeoutSec      = 30
    }

    if ($null -ne $Cuerpo) {
        $parametros.ContentType = "application/json"
        $parametros.Body = ($Cuerpo | ConvertTo-Json -Depth 10 -Compress)
    }

    if ($Token) {
        $parametros.Headers = @{ Authorization = "Bearer $Token" }
    }

    try {
        $respuesta = Invoke-WebRequest @parametros
        $json = $null
        if ($respuesta.Content) {
            try { $json = $respuesta.Content | ConvertFrom-Json } catch { $json = $null }
        }
        return [pscustomobject]@{ Estado = [int]$respuesta.StatusCode; Json = $json; Texto = $respuesta.Content }
    }
    catch {
        $respuesta = $_.Exception.Response
        $estado = 0
        $texto = ""

        if ($null -ne $respuesta) {
            $estado = [int]$respuesta.StatusCode
            try {
                $lector = New-Object System.IO.StreamReader($respuesta.GetResponseStream())
                $texto = $lector.ReadToEnd()
                $lector.Dispose()
            }
            catch { }
        }

        $json = $null
        if ($texto) {
            try { $json = $texto | ConvertFrom-Json } catch { $json = $null }
        }

        return [pscustomobject]@{ Estado = $estado; Json = $json; Texto = $texto }
    }
}

function Caso {
    param(
        [Parameter(Mandatory)][string]$Nombre,
        [Parameter(Mandatory)][string]$Metodo,
        [Parameter(Mandatory)][string]$Ruta,
        $Cuerpo,
        [Parameter(Mandatory)][int[]]$Espera,
        [scriptblock]$Verifica,
        [string]$Token
    )

    $r = Invoke-Api -Metodo $Metodo -Ruta $Ruta -Cuerpo $Cuerpo -Token $Token
    $script:Total++
    $ok = $Espera -contains $r.Estado
    $detalle = "HTTP $($r.Estado)"

    if ($ok -and $Verifica) {
        try {
            $resultado = & $Verifica $r
            if ($resultado -ne $true) {
                $ok = $false
                $detalle = "$detalle | $resultado"
            }
        }
        catch {
            $ok = $false
            $detalle = "$detalle | la verificacion lanzo: $($_.Exception.Message)"
        }
    }

    if ($ok) {
        Write-Host ("PASS  {0}  ({1})" -f $Nombre, $detalle) -ForegroundColor Green
    }
    else {
        Write-Host ("FAIL  {0}  esperado {1}, obtenido {2}" -f $Nombre, ($Espera -join "/"), $detalle) -ForegroundColor Red
        $script:Fallidos++
        $script:Fallos += $Nombre
    }

    return $r
}

function New-Jwt {
    param(
        [string]$Clave,
        [int]$ExpOffsetSeconds = 0
    )
    $header = @{ alg = "HS256"; typ = "JWT" } | ConvertTo-Json -Compress
    $now = [DateTimeOffset]::UtcNow.ToUnixTimeSeconds()
    $payload = @{ sub = "1"; unique_name = "admin"; iss = "GestionProfesoral"; aud = "GestionProfesoral"; iat = $now; exp = ($now + $ExpOffsetSeconds) } | ConvertTo-Json -Compress
    $headerB64 = [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes($header)).TrimEnd('=').Replace('+', '-').Replace('/', '_')
    $payloadB64 = [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes($payload)).TrimEnd('=').Replace('+', '-').Replace('/', '_')
    $msg = "$headerB64.$payloadB64"
    $hmac = New-Object System.Security.Cryptography.HMACSHA256
    $hmac.Key = [Text.Encoding]::UTF8.GetBytes($Clave)
    $sig = $hmac.ComputeHash([Text.Encoding]::UTF8.GetBytes($msg))
    $sigB64 = [Convert]::ToBase64String($sig).TrimEnd('=').Replace('+', '-').Replace('/', '_')
    return "$msg.$sigB64"
}

# ---------------------------------------------------------------------------
# Datos unicos por corrida
# ---------------------------------------------------------------------------
$sufijo = (Get-Date -Format "HHmmss") + (Get-Random -Minimum 10 -Maximum 99)

Write-Host ""
Write-Host "Base: $Base" -ForegroundColor Cyan
Write-Host ""

# ---------------------------------------------------------------------------
# 1. Login
# ---------------------------------------------------------------------------
Write-Host "== Login ==" -ForegroundColor Cyan

$loginAdmin = Caso "login admin responde 200" "POST" "/login" @{ username = "admin"; password = "Admin123!" } @(200) {
    param($r)
    if (-not $r.Json.token) { "sin token" }
    elseif ($r.Json.usuario.username -ne "admin") { "username=$($r.Json.usuario.username)" }
    else { $true }
}
$tokenAdmin = $loginAdmin.Json.token

Caso "login gestor responde 200" "POST" "/login" @{ username = "gestor"; password = "Gestor123!" } @(200) | Out-Null

Caso "login clave incorrecta responde 401" "POST" "/login" @{ username = "admin"; password = "incorrecta" } @(401) {
    param($r) if ($r.Json.error -eq "no_autenticado") { $true } else { "error=$($r.Json.error)" }
} | Out-Null

Caso "login usuario inexistente responde 401" "POST" "/login" @{ username = "noexiste"; password = "Admin123!" } @(401) {
    param($r) if ($r.Json.error -eq "no_autenticado") { $true } else { "error=$($r.Json.error)" }
} | Out-Null

# usuario inactivo: crear y retirar, luego login
$uInactivo = @{ username = "inactivo$sufijo"; password = "Inactivo123"; email = "inactivo$sufijo@u.edu.co"; nombreCompleto = "Inactivo" }
$ri = Caso "alta usuario para inactivar" "POST" "/usuarios" $uInactivo @(201) -Token $tokenAdmin
$uidInactivo = $ri.Json.id
Caso "retirar usuario inactivo de prueba" "DELETE" "/usuarios/$uidInactivo" $null @(204) -Token $tokenAdmin | Out-Null
Caso "login usuario inactivo responde 401" "POST" "/login" @{ username = "inactivo$sufijo"; password = "Inactivo123" } @(401) {
    param($r) if ($r.Json.error -eq "no_autenticado") { $true } else { "error=$($r.Json.error)" }
} | Out-Null

Caso "login body incompleto responde 422" "POST" "/login" @{ username = "admin" } @(422) | Out-Null

# ---------------------------------------------------------------------------
# 2. Token alterado
# ---------------------------------------------------------------------------
Write-Host ""
Write-Host "== Token ==" -ForegroundColor Cyan

$tokenAlterado = $tokenAdmin.Substring(0, $tokenAdmin.Length - 1) + "x"
Caso "token alterado responde 401" "GET" "/yo" $null @(401) -Token $tokenAlterado | Out-Null

# token vencido firmado por el script
$jwtClave = $null
$envFile = Join-Path (Split-Path $PSScriptRoot -Parent) ".env"
if (Test-Path $envFile) {
    $linea = Get-Content $envFile | Where-Object { $_ -match '^\s*JWT_CLAVE=' } | Select-Object -First 1
    if ($linea) { $jwtClave = ($linea -split '=', 2)[1].Trim() }
}
if ($jwtClave) {
    $tokenVencido = New-Jwt -Clave $jwtClave -ExpOffsetSeconds -3600
    Caso "token vencido responde 401" "GET" "/yo" $null @(401) -Token $tokenVencido | Out-Null
} else {
    Write-Host "SKIP  token vencido (JWT_CLAVE no disponible)" -ForegroundColor Yellow
}

# ---------------------------------------------------------------------------
# 3. 401 sin token (barrido)
# ---------------------------------------------------------------------------
Write-Host ""
Write-Host "== Barrido 401 sin token ==" -ForegroundColor Cyan

$rutas401 = @("/docentes", "/programas", "/areas-conocimiento", "/yo", "/usuarios", "/roles", "/rutas", "/opciones/programas")
foreach ($ruta in $rutas401) {
    Caso "sin token $ruta responde 401" "GET" $ruta $null @(401) | Out-Null
}

# ---------------------------------------------------------------------------
# 4. 403 de gestor
# ---------------------------------------------------------------------------
Write-Host ""
Write-Host "== 403 de gestor ==" -ForegroundColor Cyan

$loginGestor = Invoke-Api -Metodo "POST" -Ruta "/login" -Cuerpo @{ username = "gestor"; password = "Gestor123!" }
$tokenGestor = $loginGestor.Json.token

Caso "gestor en /api/usuarios responde 403" "GET" "/usuarios" $null @(403) -Token $tokenGestor | Out-Null
Caso "gestor en /api/roles responde 403" "GET" "/roles" $null @(403) -Token $tokenGestor | Out-Null
Caso "gestor en /api/rutas responde 403" "GET" "/rutas" $null @(403) -Token $tokenGestor | Out-Null
Caso "gestor en /api/docentes responde 200/204" "GET" "/docentes" $null @(200, 204) -Token $tokenGestor | Out-Null

# ---------------------------------------------------------------------------
# 5. Criterio 7 en vivo: permiso revocado
# ---------------------------------------------------------------------------
Write-Host ""
Write-Host "== Criterio 7: permiso revocado en vivo ==" -ForegroundColor Cyan

$uTemp = @{ username = "crit7$sufijo"; password = "Crit7Pass1"; email = "crit7$sufijo@u.edu.co"; nombreCompleto = "Crit7" }
$rt = Caso "alta usuario temporal para criterio 7" "POST" "/usuarios" $uTemp @(201) -Token $tokenAdmin
$uidTemp = $rt.Json.id

$rolGestor = ((Invoke-Api -Metodo "GET" -Ruta "/roles?limite=100" -Token $tokenAdmin).Json.datos | Where-Object { $_.nombre -eq "gestor" } | Select-Object -First 1)
Caso "asignar rol gestor al temporal" "POST" "/usuarios/$uidTemp/roles" @{ rolId = $rolGestor.id } @(201) -Token $tokenAdmin | Out-Null

$loginTemp = Invoke-Api -Metodo "POST" -Ruta "/login" -Cuerpo @{ username = "crit7$sufijo"; password = "Crit7Pass1" }
$tokenTemp = $loginTemp.Json.token

Caso "temporal accede a /api/docentes con 200/204" "GET" "/docentes" $null @(200, 204) -Token $tokenTemp | Out-Null

Caso "retirar rol al temporal" "DELETE" "/usuarios/$uidTemp/roles/$($rolGestor.id)" $null @(204) -Token $tokenAdmin | Out-Null

Caso "mismo token ahora da 403 (criterio 7)" "GET" "/docentes" $null @(403) -Token $tokenTemp | Out-Null

Caso "limpieza temporal criterio 7" "DELETE" "/usuarios/$uidTemp" $null @(204) -Token $tokenAdmin | Out-Null

# ---------------------------------------------------------------------------
# 6. CRUD de usuarios
# ---------------------------------------------------------------------------
Write-Host ""
Write-Host "== CRUD usuarios ==" -ForegroundColor Cyan

$u2 = @{ username = "crudu$sufijo"; password = "CrudPass1"; email = "crudu$sufijo@u.edu.co"; nombreCompleto = "CRUD User" }
$rc = Caso "crear usuario CRUD" "POST" "/usuarios" $u2 @(201) -Token $tokenAdmin
$uid2 = $rc.Json.id

Caso "consultar usuario CRUD" "GET" "/usuarios/$uid2" $null @(200) -Token $tokenAdmin | Out-Null
Caso "reemplazar usuario CRUD" "PUT" "/usuarios/$uid2" @{ username = "crudu$sufijo"; email = "crudu$sufijo@u.edu.co"; nombreCompleto = "CRUD User Editado" } @(200) -Token $tokenAdmin | Out-Null
Caso "patch usuario CRUD" "PATCH" "/usuarios/$uid2" @{ nombreCompleto = "CRUD Patch" } @(200) -Token $tokenAdmin | Out-Null
Caso "password en PUT responde 422" "PUT" "/usuarios/$uid2" @{ username = "crudu$sufijo"; email = "crudu$sufijo@u.edu.co"; password = "Otra1234" } @(422) -Token $tokenAdmin | Out-Null
Caso "cambiar password responde 204" "PUT" "/usuarios/$uid2/password" @{ password = "CrudPass2" } @(204) -Token $tokenAdmin | Out-Null

$loginCrud = Invoke-Api -Metodo "POST" -Ruta "/login" -Cuerpo @{ username = "crudu$sufijo"; password = "CrudPass2" }
if ($loginCrud.Estado -eq 200) { Write-Host "PASS  login con clave nueva (HTTP 200)" -ForegroundColor Green } else { Write-Host "FAIL  login con clave nueva (HTTP $($loginCrud.Estado))" -ForegroundColor Red; $script:Fallidos++; $script:Fallos += "login clave nueva" }

Caso "retirar usuario CRUD" "DELETE" "/usuarios/$uid2" $null @(204) -Token $tokenAdmin | Out-Null
Caso "consultar retirado responde 404" "GET" "/usuarios/$uid2" $null @(404) -Token $tokenAdmin | Out-Null

# ---------------------------------------------------------------------------
# 7. CRUD de roles
# ---------------------------------------------------------------------------
Write-Host ""
Write-Host "== CRUD roles ==" -ForegroundColor Cyan

$rol = Caso "crear rol CRUD" "POST" "/roles" @{ nombre = "crudrol$sufijo"; descripcion = "rol de prueba" } @(201) -Token $tokenAdmin
$rid = $rol.Json.id

Caso "consultar rol CRUD" "GET" "/roles/$rid" $null @(200) -Token $tokenAdmin | Out-Null
Caso "reemplazar rol CRUD" "PUT" "/roles/$rid" @{ nombre = "crudrol$sufijo"; descripcion = "editado" } @(200) -Token $tokenAdmin | Out-Null
Caso "patch rol CRUD" "PATCH" "/roles/$rid" @{ descripcion = "patched" } @(200) -Token $tokenAdmin | Out-Null

Caso "permisos iniciales vacios" "GET" "/roles/$rid" $null @(200) {
    param($r) if ($r.Json.permisos.Count -eq 0) { $true } else { "permisos=$($r.Json.permisos.Count)" }
} -Token $tokenAdmin | Out-Null

Caso "reemplazar permisos" "PUT" "/roles/$rid/permisos" @{ rutas = @("interfaz.docentes", "interfaz.programas") } @(200) -Token $tokenAdmin | Out-Null
Caso "verificar permisos asignados" "GET" "/roles/$rid" $null @(200) {
    param($r) if ($r.Json.permisos.Count -eq 2) { $true } else { "permisos=$($r.Json.permisos.Count)" }
} -Token $tokenAdmin | Out-Null
Caso "ruta inventada responde 422" "PUT" "/roles/$rid/permisos" @{ rutas = @("interfaz.inventada") } @(422) -Token $tokenAdmin | Out-Null

# rol con usuarios activos no se retira
$rolEnUso = ((Invoke-Api -Metodo "GET" -Ruta "/roles?limite=100" -Token $tokenAdmin).Json.datos | Where-Object { $_.nombre -eq "gestor" } | Select-Object -First 1)
Caso "retirar rol con usuarios activos responde 409" "DELETE" "/roles/$($rolEnUso.id)" $null @(409) -Token $tokenAdmin | Out-Null

Caso "retirar rol vacio responde 204" "DELETE" "/roles/$rid" $null @(204) -Token $tokenAdmin | Out-Null
Caso "consultar rol retirado responde 404" "GET" "/roles/$rid" $null @(404) -Token $tokenAdmin | Out-Null

# ---------------------------------------------------------------------------
# 8. Invariantes
# ---------------------------------------------------------------------------
Write-Host ""
Write-Host "== Invariantes ==" -ForegroundColor Cyan

Caso "auto-retiro responde 409" "DELETE" "/usuarios/1" $null @(409) -Token $tokenAdmin | Out-Null
Caso "quitar interfaz.usuarios al unico admin responde 409" "PUT" "/roles/1/permisos" @{ rutas = @("interfaz.docentes") } @(409) -Token $tokenAdmin | Out-Null

# verificar que los permisos del admin siguen intactos
Caso "admin sigue con 15 permisos" "GET" "/roles/1" $null @(200) {
    param($r) if ($r.Json.permisos.Count -eq 15) { $true } else { "permisos=$($r.Json.permisos.Count)" }
} -Token $tokenAdmin | Out-Null

# ---------------------------------------------------------------------------
# Resumen
# ---------------------------------------------------------------------------
Write-Host ""
Write-Host "---------------------------------------------" -ForegroundColor Cyan
Write-Host ("Casos: {0}   Fallidos: {1}" -f $script:Total, $script:Fallidos) -ForegroundColor Cyan

if ($script:Fallidos -gt 0) {
    Write-Host "Fallos:" -ForegroundColor Red
    foreach ($fallo in $script:Fallos) {
        Write-Host "  - $fallo" -ForegroundColor Red
    }
    exit 1
}

Write-Host "Todos los casos pasaron." -ForegroundColor Green
exit 0
