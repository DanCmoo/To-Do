@echo off
echo Iniciando aplicacion React...
echo.

REM Agregar Node.js al PATH
set PATH=%PATH%;C:\Program Files\nodejs

REM Ir al directorio del proyecto
cd /d "%~dp0"

REM Instalar dependencias si es necesario
echo Verificando dependencias...
call npm install

REM Iniciar el servidor de desarrollo
echo.
echo Iniciando servidor de desarrollo...
echo La aplicacion se abrira en http://localhost:5173
echo.
call npm run dev

pause
