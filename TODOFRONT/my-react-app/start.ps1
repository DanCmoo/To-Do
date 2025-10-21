# Script para iniciar la aplicación React
Write-Host "Iniciando aplicacion React..." -ForegroundColor Green
Write-Host ""

# Agregar Node.js al PATH si no está
$nodePath = "C:\Program Files\nodejs"
if ($env:Path -notlike "*$nodePath*") {
    $env:Path += ";$nodePath"
    Write-Host "Node.js agregado al PATH" -ForegroundColor Yellow
}

# Ir al directorio del proyecto
$scriptPath = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $scriptPath

# Verificar Node.js
Write-Host "Verificando Node.js..." -ForegroundColor Cyan
node --version
npm --version

# Instalar dependencias si es necesario
Write-Host ""
Write-Host "Verificando dependencias..." -ForegroundColor Cyan
npm install

# Iniciar el servidor de desarrollo
Write-Host ""
Write-Host "Iniciando servidor de desarrollo..." -ForegroundColor Green
Write-Host "La aplicacion se abrira en http://localhost:5173" -ForegroundColor Yellow
Write-Host ""
npm run dev
