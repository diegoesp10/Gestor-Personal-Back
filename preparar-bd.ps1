# Aplica las migraciones en el SQL Server de ConnectionStrings:DatabaseConnection (secrets.json).
# Si encuentra un .env con APP_PASSWORD, crea también gestor_app, el usuario limitado de Docker.
# Se puede repetir sin riesgo: no borra datos ni cambia un usuario existente.
param([string]$EnvFile = (Join-Path $PSScriptRoot '..\.env'))
$ErrorActionPreference = 'Stop'

$password = $null
if (Test-Path $EnvFile) {
    $line = Get-Content $EnvFile | Where-Object { $_ -match '^APP_PASSWORD=' } | Select-Object -First 1
    $password = ($line -replace '^APP_PASSWORD=', '').Trim()
}
if ($password -and $password -notmatch '^[A-Za-z0-9!_]{24,100}$') {
    throw 'APP_PASSWORD debe tener entre 24 y 100 letras, cifras, ! o _.'
}

Push-Location $PSScriptRoot
try {
    dotnet tool restore
    if ($LASTEXITCODE) { throw 'No se pudo restaurar dotnet-ef.' }
    dotnet ef database update
    if ($LASTEXITCODE) { throw 'No se pudieron aplicar las migraciones.' }

    if ($password) {
        $env:APP_PASSWORD = $password
        sqlcmd -S localhost -E -C -b -i 'sql\usuario-app.sql'
        if ($LASTEXITCODE) { throw 'No se pudo crear el usuario gestor_app.' }
    }
    else { Write-Host 'Sin APP_PASSWORD: no se crea el usuario de Docker.' }
}
finally {
    Remove-Item Env:APP_PASSWORD -ErrorAction SilentlyContinue
    Pop-Location
}
Write-Host 'Base de datos lista.'
