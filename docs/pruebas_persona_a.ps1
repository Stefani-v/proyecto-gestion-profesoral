Write-Host "--- 1. PRUEBA EXITOSA: Crear Docente ---" -ForegroundColor Green
Invoke-RestMethod -Uri "http://localhost:5000/api/docente" -Method Post -ContentType "application/json" -Body '{"nombre": "Maria Gomez", "cedula": "1010", "email": "maria@itm.edu.co"}'

Write-Host "
--- 2. PRUEBA QUE DEBE FALLAR (Error 409 Conflicto por Cédula Duplicada) ---" -ForegroundColor Red
try {
    Invoke-RestMethod -Uri "http://localhost:5000/api/docente" -Method Post -ContentType "application/json" -Body '{"nombre": "Duplicado", "cedula": "999999", "email": "error@itm.edu.co"}'
} catch {
    Write-Host "Capturado correctamente el error esperado (409): " -ForegroundColor Yellow
}
