#requires -Version 5.1
<#
.SYNOPSIS
    Coleccion de pruebas de la v2 de Gestion Profesoral.

.DESCRIPTION
    Cubre los casos felices y los que deben fallar (409, 422, 404, 405) que
    exigen 7_quickstart.md y 9_checklist.md (Compuerta 3), tanto de la v2
    como de la regresion de la v1.

    Requiere la pila levantada:
        docker compose up -d --build
    y el servicio db-init en verde.

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File docs/pruebas_v2.ps1
    pwsh docs/pruebas_v2.ps1 -Base http://localhost:8036/api

.NOTES
    Cada caso imprime PASS o FAIL. El script termina con codigo 1 si algun
    caso falla, para que sirva en una tuberia de CI. Los datos que crea usan
    claves unicas por corrida y se retiran al final.
#>
param(
    [string]$Base = "http://localhost:8036/api"
)

$ErrorActionPreference = "Stop"

$script:Total = 0
$script:Fallidos = 0
$script:Fallos = @()
$script:Token = $null

function Invoke-Api {
    param(
        [Parameter(Mandatory)][string]$Metodo,
        [Parameter(Mandatory)][string]$Ruta,
        $Cuerpo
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

    if ($script:Token) {
        $parametros.Headers = @{ Authorization = "Bearer $script:Token" }
    }

    try {
        $respuesta = Invoke-WebRequest @parametros
        $json = $null
        if ($respuesta.Content) {
            try { $json = $respuesta.Content | ConvertFrom-Json } catch { $json = $null }
        }
        return [pscustomobject]@{ Estado = [int]$respuesta.StatusCode; Json = $json }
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

        return [pscustomobject]@{ Estado = $estado; Json = $json }
    }
}

function Caso {
    param(
        [Parameter(Mandatory)][string]$Nombre,
        [Parameter(Mandatory)][string]$Metodo,
        [Parameter(Mandatory)][string]$Ruta,
        $Cuerpo,
        [Parameter(Mandatory)][int[]]$Espera,
        [scriptblock]$Verifica
    )

    $r = Invoke-Api -Metodo $Metodo -Ruta $Ruta -Cuerpo $Cuerpo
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

function Json-Tiene {
    param($Objeto, [string]$Propiedad)
    return ($null -ne $Objeto) -and ($null -ne $Objeto.PSObject.Properties[$Propiedad])
}

# ---------------------------------------------------------------------------
# Datos unicos por corrida (evita choques con corridas anteriores)
# ---------------------------------------------------------------------------
$sufijo = (Get-Date -Format "HHmmss") + (Get-Random -Minimum 10 -Maximum 99)
$cedula = [int](Get-Random -Minimum 2000000 -Maximum 8999999)
$areaId = "Z" + (Get-Random -Minimum 10000 -Maximum 99999)
$termino = "prueba v2 $sufijo"
$terminoRetirado = "prueba retirada $sufijo"
$nombrePrograma = "Programa de prueba $sufijo"
$nombreRed = "Red de prueba $sufijo"
$nombreLinea = "Linea de prueba $sufijo"
$terminoUrl = [uri]::EscapeDataString($termino)

Write-Host ""
Write-Host "Base: $Base" -ForegroundColor Cyan
Write-Host "Cedula de prueba: $cedula" -ForegroundColor Cyan
Write-Host ""

# ---------------------------------------------------------------------------
# Autenticacion (v3): toda la coleccion corre como admin.
# ---------------------------------------------------------------------------
Write-Host "== Autenticacion (v3) ==" -ForegroundColor Cyan

$loginBody = @{ username = "admin"; password = "Admin123!" }
$loginResp = Invoke-Api -Metodo "POST" -Ruta "/login" -Cuerpo $loginBody
if ($loginResp.Estado -ne 200 -or -not $loginResp.Json.token) {
    Write-Host "FAIL  login inicial  (HTTP $($loginResp.Estado))" -ForegroundColor Red
    exit 1
}
$script:Token = $loginResp.Json.token
Write-Host ("PASS  login inicial  (token de {0} caracteres)" -f $script:Token.Length) -ForegroundColor Green
Write-Host ""


# ---------------------------------------------------------------------------
# 1. Opciones para desplegables (6_contracts.md seccion 1)
# ---------------------------------------------------------------------------
Write-Host "== Opciones ==" -ForegroundColor Cyan

Caso "opciones/programas responde 200 o 204" "GET" "/opciones/programas" $null @(200, 204) | Out-Null
Caso "opciones/areas-conocimiento responde 200 o 204" "GET" "/opciones/areas-conocimiento" $null @(200, 204) | Out-Null
Caso "opciones/estudios-realizados responde 200 o 204" "GET" "/opciones/estudios-realizados" $null @(200, 204) | Out-Null
Caso "opciones desconocido responde 404" "GET" "/opciones/no-existe" $null @(404) | Out-Null

# ---------------------------------------------------------------------------
# 2. Regresion de la v1: area de conocimiento
# ---------------------------------------------------------------------------
Write-Host ""
Write-Host "== v1: areas de conocimiento ==" -ForegroundColor Cyan

$area = @{
    id = $areaId
    granArea = "Ciencias de prueba"
    area = "Area de prueba"
    disciplina = "Disciplina de prueba"
}

$r = Caso "POST area crea 201" "POST" "/areas-conocimiento" $area @(201) {
    param($r) if ($r.Json.id -eq $areaId) { $true } else { "id=$($r.Json.id)" }
}
Caso "POST area duplicada responde 409" "POST" "/areas-conocimiento" $area @(409) | Out-Null
Caso "POST area sin obligatorios responde 422" "POST" "/areas-conocimiento" @{ id = "$areaId" } @(422) | Out-Null
Caso "PATCH area responde 200" "PATCH" "/areas-conocimiento/$areaId" @{ disciplina = "Disciplina corregida" } @(200) | Out-Null
Caso "GET areas conserva el catalogo (total >= 218)" "GET" "/areas-conocimiento" $null @(200) {
    param($r) if ($r.Json.total -ge 218) { $true } else { "total=$($r.Json.total)" }
} | Out-Null

# ---------------------------------------------------------------------------
# 3. Docente: alta, duplicado, validaciones y paginacion
# ---------------------------------------------------------------------------
Write-Host ""
Write-Host "== Docente ==" -ForegroundColor Cyan

$docente = @{
    cedula = $cedula
    nombres = "Ana"
    apellidos = "Torres $sufijo"
    genero = "F"
    cargo = "Profesora"
    fechaNacimiento = "1985-04-12"
    correo = "ana$sufijo@universidad.edu.co"
    telefono = "3001234567"
    urlCvlac = "https://cvlac.example/$sufijo"
    escalafon = "Asociado"
    perfil = "Doctora en Educacion."
    catMinciencia = "Senior"
    convMinciencia = "Si"
    nacionalidad = "Colombiana"
    lineaInvestigacionPrincipal = $null
}

Caso "POST docente crea con totalEstudios 0" "POST" "/docentes" $docente @(201) {
    param($r)
    if ($r.Json.totalEstudios -ne 0) { "totalEstudios=$($r.Json.totalEstudios)" }
    elseif ($r.Json.activo -ne $true) { "activo=$($r.Json.activo)" }
    else { $true }
} | Out-Null

Caso "POST docente con cedula duplicada responde 409" "POST" "/docentes" $docente @(409) | Out-Null

$docenteFuturo = $docente.Clone()
$docenteFuturo.cedula = $cedula + 1
$docenteFuturo.fechaNacimiento = "2999-01-01"
Caso "POST docente con fecha futura responde 422" "POST" "/docentes" $docenteFuturo @(422) | Out-Null

$docenteTotal = $docente.Clone()
$docenteTotal.cedula = $cedula + 2
$docenteTotal.totalEstudios = 5
Caso "POST docente con totalEstudios en el body responde 422" "POST" "/docentes" $docenteTotal @(422) {
    param($r) if ($r.Json.error -eq "validacion") { $true } else { "error=$($r.Json.error)" }
} | Out-Null

$docenteActivo = $docente.Clone()
$docenteActivo.cedula = $cedula + 3
$docenteActivo.activo = $false
Caso "POST docente con activo en el body responde 422" "POST" "/docentes" $docenteActivo @(422) | Out-Null

Caso "GET docente responde 200" "GET" "/docentes/$cedula" $null @(200) | Out-Null
Caso "GET docente inexistente responde 404" "GET" "/docentes/999999999" $null @(404) | Out-Null
Caso "GET docentes con limite no numerico responde 422" "GET" "/docentes?limite=abc" $null @(422) | Out-Null
Caso "GET docentes con limite 0 responde 422" "GET" "/docentes?limite=0" $null @(422) | Out-Null
Caso "GET docentes con limite 101 responde 422" "GET" "/docentes?limite=101" $null @(422) | Out-Null
Caso "GET docentes con limite 1 devuelve una fila" "GET" "/docentes?limite=1" $null @(200) {
    param($r) if (@($r.Json.datos).Count -eq 1) { $true } else { "datos=$(@($r.Json.datos).Count)" }
} | Out-Null

Caso "PATCH docente cambia el cargo" "PATCH" "/docentes/$cedula" @{ cargo = "Profesora titular" } @(200) {
    param($r) if ($r.Json.cargo -eq "Profesora titular") { $true } else { "cargo=$($r.Json.cargo)" }
} | Out-Null

Caso "PATCH docente con body vacio responde 422" "PATCH" "/docentes/$cedula" @{} @(422) | Out-Null
Caso "PATCH docente que intenta cambiar la cedula responde 422" "PATCH" "/docentes/$cedula" @{ cedula = ($cedula + 9) } @(422) | Out-Null

# ---------------------------------------------------------------------------
# 4. Detalle anidado: estudios realizados en lote
# ---------------------------------------------------------------------------
Write-Host ""
Write-Host "== Estudios realizados ==" -ForegroundColor Cyan

$loteEstudios = @{
    filas = @(
        @{
            titulo = "Maestria en Educacion"
            universidad = "Universidad de Antioquia"
            fecha = "2010-06-30"
            tipo = "maestria"
            ciudad = "Medellin"
            insAcreditada = $true
            metodologia = "Presencial"
            perfilEgresado = "Magister en Educacion."
            pais = "Colombia"
        },
        @{
            titulo = "Especializacion en Pedagogia"
            universidad = "Universidad de Antioquia"
            fecha = "2008-11-30"
            tipo = "especializacion"
            ciudad = "Medellin"
            insAcreditada = $false
            metodologia = "Presencial"
            perfilEgresado = "Especialista en Pedagogia."
            pais = "Colombia"
        }
    )
}

$rLote = Caso "POST lote de dos estudios responde 201" "POST" "/docentes/$cedula/estudios-realizados" $loteEstudios @(201) {
    param($r) if (@($r.Json.datos).Count -eq 2) { $true } else { "datos=$(@($r.Json.datos).Count)" }
}
$estudioIds = @($rLote.Json.datos | ForEach-Object { $_.id })

Caso "GET docente refleja totalEstudios 2" "GET" "/docentes/$cedula" $null @(200) {
    param($r)
    if ($r.Json.totalEstudios -ne 2) { "totalEstudios=$($r.Json.totalEstudios)" }
    elseif (@($r.Json.estudiosRealizados).Count -ne 2) { "estudios=$(@($r.Json.estudiosRealizados).Count)" }
    else { $true }
} | Out-Null

$loteInvalido = @{
    filas = @(
        @{
            titulo = "Estudio invalido"
            universidad = "X"
            fecha = "2020-01-01"
            tipo = "inexistente"
            ciudad = "X"
            insAcreditada = $false
            metodologia = "X"
            perfilEgresado = "X"
            pais = "X"
        }
    )
}
Caso "POST estudio con tipo invalido responde 422" "POST" "/docentes/$cedula/estudios-realizados" $loteInvalido @(422) | Out-Null

$estudioHuerfano = @{
    titulo = "Estudio huerfano"
    universidad = "X"
    fecha = "2020-01-01"
    tipo = "maestria"
    ciudad = "X"
    docente = 999999999
    insAcreditada = $false
    metodologia = "X"
    perfilEgresado = "X"
    pais = "X"
}
Caso "POST estudio con docente inexistente responde 409" "POST" "/estudios-realizados" $estudioHuerfano @(409) | Out-Null

$loteActivo = @{
    filas = @(
        @{
            titulo = "Estudio con activo"
            universidad = "X"
            fecha = "2020-01-01"
            tipo = "maestria"
            ciudad = "X"
            insAcreditada = $false
            metodologia = "X"
            perfilEgresado = "X"
            pais = "X"
            activo = $true
        }
    )
}
Caso "POST lote con activo anidado responde 422" "POST" "/docentes/$cedula/estudios-realizados" $loteActivo @(422) | Out-Null

Caso "GET estudios del docente con limite invalido responde 422" "GET" "/docentes/$cedula/estudios-realizados?limite=abc" $null @(422) | Out-Null
Caso "GET estudios del docente responde 200" "GET" "/docentes/$cedula/estudios-realizados?limite=20" $null @(200) | Out-Null

$primerEstudio = $estudioIds[0]
Caso "PATCH estudio responde 200" "PATCH" "/estudios-realizados/$primerEstudio" @{ titulo = "Maestria en Educacion (corregida)" } @(200) | Out-Null
Caso "PUT estudio incompleto responde 422" "PUT" "/estudios-realizados/$primerEstudio" @{ titulo = "Solo titulo" } @(422) | Out-Null
Caso "DELETE estudio responde 204" "DELETE" "/estudios-realizados/$primerEstudio" $null @(204) | Out-Null
Caso "DELETE del mismo estudio responde 404" "DELETE" "/estudios-realizados/$primerEstudio" $null @(404) | Out-Null

Caso "GET docente refleja totalEstudios 1" "GET" "/docentes/$cedula" $null @(200) {
    param($r) if ($r.Json.totalEstudios -eq 1) { $true } else { "totalEstudios=$($r.Json.totalEstudios)" }
} | Out-Null

# ---------------------------------------------------------------------------
# 5. Evaluaciones, experiencias y reconocimientos en lote
# ---------------------------------------------------------------------------
Write-Host ""
Write-Host "== Evaluaciones, experiencias y reconocimientos ==" -ForegroundColor Cyan

Caso "POST lote de evaluaciones responde 201" "POST" "/docentes/$cedula/evaluaciones-docente" @{
    filas = @(
        @{ calificacion = 4.5; semestre = "2025-2" },
        @{ calificacion = 4.8; semestre = "2026-1" }
    )
} @(201) | Out-Null

Caso "POST evaluacion con calificacion negativa responde 422" "POST" "/docentes/$cedula/evaluaciones-docente" @{
    filas = @(@{ calificacion = -1; semestre = "2026-2" })
} @(422) | Out-Null

Caso "GET evaluaciones del docente responde 200" "GET" "/docentes/$cedula/evaluaciones-docente" $null @(200) | Out-Null

Caso "POST lote de experiencias responde 201" "POST" "/docentes/$cedula/experiencias" @{
    filas = @(@{
        nombreCargo = "Docente de planta"
        institucion = "Universidad Nacional"
        tipo = "Docencia"
        fechaInicio = "2010-01-15"
        fechaFin = $null
    })
} @(201) | Out-Null

Caso "POST experiencia con fechaFin anterior responde 422" "POST" "/docentes/$cedula/experiencias" @{
    filas = @(@{
        nombreCargo = "Cargo invalido"
        institucion = "X"
        tipo = "Docencia"
        fechaInicio = "2020-01-01"
        fechaFin = "2019-01-01"
    })
} @(422) | Out-Null

Caso "POST lote de reconocimientos responde 201" "POST" "/docentes/$cedula/reconocimientos" @{
    filas = @(@{
        tipo = "Premio"
        fecha = "2020-06-01"
        institucion = "Ministerio de Educacion"
        nombre = "Mejor docente"
        ambito = "Nacional"
    })
} @(201) | Out-Null

# ---------------------------------------------------------------------------
# 6. Tabla puente con atributos: programa y vinculacion
# ---------------------------------------------------------------------------
Write-Host ""
Write-Host "== Vinculacion docente-programa ==" -ForegroundColor Cyan

$rPrograma = Caso "POST programa responde 201" "POST" "/programas" @{
    nombre = $nombrePrograma
    tipo = "pregrado"
    nivel = "profesional"
    fechaInicio = "2000-01-15"
    ciudad = "Medellin"
    facultad = "Facultad de Prueba"
} @(201)
$programaId = $rPrograma.Json.id

$vinculacion = @{
    docente = $cedula
    programa = $programaId
    dedicacion = "Tiempo completo"
    modalidad = "Presencial"
    fechaIngreso = "2018-01-20"
    fechaSalida = $null
}

Caso "POST vinculacion responde 201" "POST" "/vinculaciones-docente" $vinculacion @(201) | Out-Null
Caso "POST vinculacion repetida responde 409" "POST" "/vinculaciones-docente" $vinculacion @(409) | Out-Null
Caso "PATCH vinculacion responde 200" "PATCH" "/vinculaciones-docente/$cedula/$programaId" @{ dedicacion = "Medio tiempo" } @(200) | Out-Null
Caso "DELETE programa con vinculacion activa responde 409" "DELETE" "/programas/$programaId" $null @(409) | Out-Null

# ---------------------------------------------------------------------------
# 7. Tabla puente sin atributos: intereses futuros
# ---------------------------------------------------------------------------
Write-Host ""
Write-Host "== Intereses futuros ==" -ForegroundColor Cyan

Caso "POST termino clave responde 201" "POST" "/terminos-clave" @{
    termino = $termino
    terminoIngles = "test term"
} @(201) | Out-Null

Caso "POST interes futuro responde 201" "POST" "/intereses-futuros" @{
    docente = $cedula
    terminoClave = $termino
} @(201) | Out-Null

Caso "POST interes futuro repetido responde 409" "POST" "/intereses-futuros" @{
    docente = $cedula
    terminoClave = $termino
} @(409) | Out-Null

Caso "PUT interes futuro responde 405" "PUT" "/intereses-futuros/$cedula/$terminoUrl" @{} @(405) | Out-Null
Caso "PATCH interes futuro responde 405" "PATCH" "/intereses-futuros/$cedula/$terminoUrl" @{} @(405) | Out-Null

# ---------------------------------------------------------------------------
# 8. Tabla puente con atributos: red docente
# ---------------------------------------------------------------------------
Write-Host ""
Write-Host "== Red docente ==" -ForegroundColor Cyan

$rRed = Caso "POST red responde 201" "POST" "/redes" @{
    nombre = $nombreRed
    pais = "Colombia"
} @(201)
$redId = $rRed.Json.idr

$redDocente = @{
    red = $redId
    docente = $cedula
    fechaInicio = "2020-02-01"
    fechaFin = $null
    actDestacadas = "Participacion en congresos."
}

Caso "POST red docente responde 201" "POST" "/redes-docente" $redDocente @(201) | Out-Null
Caso "POST red docente repetida responde 409" "POST" "/redes-docente" $redDocente @(409) | Out-Null
Caso "PATCH red docente responde 200" "PATCH" "/redes-docente/$redId/$cedula" @{ actDestacadas = "Actualizada." } @(200) | Out-Null

# ---------------------------------------------------------------------------
# 9. Tabla puente sin atributos: estudio y area
# ---------------------------------------------------------------------------
Write-Host ""
Write-Host "== Areas del estudio ==" -ForegroundColor Cyan

$segundoEstudio = $estudioIds[1]
$estudioArea = @{ estudio = $segundoEstudio; areaConocimiento = $areaId }

Caso "POST area del estudio responde 201" "POST" "/estudios-area" $estudioArea @(201) | Out-Null
Caso "POST area del estudio repetida responde 409" "POST" "/estudios-area" $estudioArea @(409) | Out-Null
Caso "PUT area del estudio responde 405" "PUT" "/estudios-area/$segundoEstudio/$areaId" @{} @(405) | Out-Null
Caso "DELETE area con estudio activo responde 409" "DELETE" "/areas-conocimiento/$areaId" $null @(409) | Out-Null
Caso "DELETE area del estudio responde 204" "DELETE" "/estudios-area/$segundoEstudio/$areaId" $null @(204) | Out-Null

# ---------------------------------------------------------------------------
# 10. Uno a uno: apoyo profesional y beca
# ---------------------------------------------------------------------------
Write-Host ""
Write-Host "== Apoyo y beca ==" -ForegroundColor Cyan

$apoyo = @{
    estudios = $segundoEstudio
    conApoyo = $true
    institucion = "Colciencias"
    tipo = "Beca"
}

Caso "POST apoyo responde 201" "POST" "/apoyos-profesorales" $apoyo @(201) | Out-Null
Caso "POST apoyo duplicado responde 409" "POST" "/apoyos-profesorales" $apoyo @(409) | Out-Null
Caso "DELETE apoyo responde 204" "DELETE" "/apoyos-profesorales/$segundoEstudio" $null @(204) | Out-Null
Caso "POST apoyo reactiva la fila inactiva con 200" "POST" "/apoyos-profesorales" $apoyo @(200) | Out-Null

Caso "POST beca responde 201" "POST" "/becas" @{
    estudios = $segundoEstudio
    tipo = "Beca completa"
    institucion = "Universidad Nacional"
    fechaInicio = "2012-01-15"
    fechaFin = "2015-11-30"
} @(201) | Out-Null

Caso "DELETE beca responde 204" "DELETE" "/becas/$segundoEstudio" $null @(204) | Out-Null
Caso "DELETE estudio con apoyo activo responde 409" "DELETE" "/estudios-realizados/$segundoEstudio" $null @(409) | Out-Null

# ---------------------------------------------------------------------------
# 11. Retiro del maestro con detalle activo
# ---------------------------------------------------------------------------
Write-Host ""
Write-Host "== Retiro de maestros ==" -ForegroundColor Cyan

Caso "DELETE docente con detalle activo responde 409" "DELETE" "/docentes/$cedula" $null @(409) | Out-Null

# ---------------------------------------------------------------------------
# 12. Limpieza ordenada (los hijos primero)
# ---------------------------------------------------------------------------
Write-Host ""
Write-Host "== Limpieza ==" -ForegroundColor Cyan

Caso "DELETE apoyo responde 204" "DELETE" "/apoyos-profesorales/$segundoEstudio" $null @(204) | Out-Null
Caso "DELETE estudio restante responde 204" "DELETE" "/estudios-realizados/$segundoEstudio" $null @(204) | Out-Null

foreach ($id in $estudioIds) {
    Caso "DELETE estudio $id (idempotente)" "DELETE" "/estudios-realizados/$id" $null @(204, 404) | Out-Null
}

foreach ($id in @(Caso "GET evaluaciones para limpiar" "GET" "/docentes/$cedula/evaluaciones-docente" $null @(200) | ForEach-Object { $_.Json.datos } | ForEach-Object { $_.id })) {
    Caso "DELETE evaluacion $id" "DELETE" "/evaluaciones-docente/$id" $null @(204) | Out-Null
}

foreach ($id in @(Caso "GET experiencias para limpiar" "GET" "/docentes/$cedula/experiencias" $null @(200) | ForEach-Object { $_.Json.datos } | ForEach-Object { $_.id })) {
    Caso "DELETE experiencia $id" "DELETE" "/experiencias/$id" $null @(204) | Out-Null
}

foreach ($id in @(Caso "GET reconocimientos para limpiar" "GET" "/docentes/$cedula/reconocimientos" $null @(200) | ForEach-Object { $_.Json.datos } | ForEach-Object { $_.id })) {
    Caso "DELETE reconocimiento $id" "DELETE" "/reconocimientos/$id" $null @(204) | Out-Null
}

Caso "DELETE interes futuro responde 204" "DELETE" "/intereses-futuros/$cedula/$terminoUrl" $null @(204) | Out-Null
Caso "DELETE red docente responde 204" "DELETE" "/redes-docente/$redId/$cedula" $null @(204) | Out-Null
Caso "DELETE vinculacion responde 204" "DELETE" "/vinculaciones-docente/$cedula/$programaId" $null @(204) | Out-Null

Caso "DELETE docente sin detalle responde 204" "DELETE" "/docentes/$cedula" $null @(204) | Out-Null
Caso "GET docente retirado responde 404" "GET" "/docentes/$cedula" $null @(404) | Out-Null

Caso "DELETE programa responde 204" "DELETE" "/programas/$programaId" $null @(204) | Out-Null
Caso "DELETE red responde 204" "DELETE" "/redes/$redId" $null @(204) | Out-Null

# ---------------------------------------------------------------------------
# 13. Cierre de la regresion v1
# ---------------------------------------------------------------------------
Write-Host ""
Write-Host "== v1: cierre ==" -ForegroundColor Cyan

Caso "DELETE area responde 204" "DELETE" "/areas-conocimiento/$areaId" $null @(204) | Out-Null
Caso "GET area retirada responde 404" "GET" "/areas-conocimiento/$areaId" $null @(404) | Out-Null
Caso "POST area retirada responde 409" "POST" "/areas-conocimiento" $area @(409) | Out-Null

$rLinea = Caso "POST linea responde 201" "POST" "/lineas-investigacion" @{
    nombre = $nombreLinea
    descripcion = "Linea de prueba de la coleccion."
} @(201)
$lineaId = $rLinea.Json.id

Caso "PATCH linea responde 200" "PATCH" "/lineas-investigacion/$lineaId" @{ descripcion = "Descripcion corregida." } @(200) | Out-Null
Caso "DELETE linea responde 204" "DELETE" "/lineas-investigacion/$lineaId" $null @(204) | Out-Null
Caso "GET linea retirada responde 404" "GET" "/lineas-investigacion/$lineaId" $null @(404) | Out-Null

Caso "POST termino clave retirado responde 409" "POST" "/terminos-clave" @{
    termino = $termino
    terminoIngles = "test term"
} @(409) | Out-Null

Caso "POST termino para retirar responde 201" "POST" "/terminos-clave" @{
    termino = $terminoRetirado
    terminoIngles = "retired term"
} @(201) | Out-Null

$terminoRetiradoUrl = [uri]::EscapeDataString($terminoRetirado)
Caso "DELETE termino responde 204" "DELETE" "/terminos-clave/$terminoRetiradoUrl" $null @(204) | Out-Null
Caso "POST termino retirado responde 409" "POST" "/terminos-clave" @{
    termino = $terminoRetirado
    terminoIngles = "retired term"
} @(409) | Out-Null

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
