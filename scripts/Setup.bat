@echo off
echo Creando acceso directo en el Escritorio...

set "TARGET=%~dp0SimuladorDiscos.exe"
set "SHORTCUT=%UserProfile%\Desktop\Simulador Discos.lnk"

powershell -NoProfile -Command "$WshShell = New-Object -comObject WScript.Shell; $Shortcut = $WshShell.CreateShortcut('%SHORTCUT%'); $Shortcut.TargetPath = '%TARGET%'; $Shortcut.WindowStyle = 1; $Shortcut.IconLocation = '%TARGET%,0'; $Shortcut.WorkingDirectory = '%~dp0'; $Shortcut.Description = 'Simulador de Planificaci??n de Discos'; $Shortcut.Save()"

if %ERRORLEVEL% EQU 0 (
    echo.
    echo [EXITO] Acceso directo creado en el Escritorio!
    echo Puede cerrar esta ventana.
) else (
    echo.
    echo [ERROR] No se pudo crear el acceso directo.
)
pause
