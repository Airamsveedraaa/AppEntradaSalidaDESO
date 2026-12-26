$ErrorActionPreference = "Stop"

Write-Host "=========================================" -ForegroundColor Cyan
Write-Host "   GENERANDO RELEASE - SIMULADOR DISCOS   " -ForegroundColor Cyan
Write-Host "========================================="
Write-Host ""

# Configuracion
$Version     = "1.1.0"
$ProjectRoot = Resolve-Path "$PSScriptRoot\.."
$Project     = "$ProjectRoot\src\AppEntradaSalidaDESO\AppEntradaSalidaDESO.csproj"
$Tests       = "$ProjectRoot\src\AppEntradaSalidaDESO.Tests"
$PublishDir  = "$ProjectRoot\src\AppEntradaSalidaDESO\bin\Release\net8.0-windows\win-x64\publish"
$OutputDir   = "$ProjectRoot\Release_Build"
$AppDir      = "$OutputDir\SimuladorDiscos"
$ZipPath     = "$OutputDir\SimuladorDiscos_v$Version.zip"

# 1. Limpiar releases anteriores
if (Test-Path $OutputDir) {
    Write-Host "[-] Limpiando directorio de salida anterior..." -ForegroundColor Yellow
    Remove-Item -Recurse -Force $OutputDir
}
if (Test-Path $PublishDir) { Remove-Item -Recurse -Force $PublishDir }
New-Item -ItemType Directory -Force -Path $AppDir | Out-Null

# 2. Tests contra las soluciones oficiales (si fallan, no se publica)
Write-Host "[*] Ejecutando tests..." -ForegroundColor Green
dotnet test $Tests --nologo -v q
if ($LASTEXITCODE -ne 0) { Write-Error "Los tests fallan: no se genera la release."; exit $LASTEXITCODE }

# 3. Publicar: un unico .exe autocontenido (no hace falta instalar .NET)
Write-Host "[*] Publicando el ejecutable (Release, win-x64, autocontenido)..." -ForegroundColor Green
dotnet publish $Project -c Release --nologo
if ($LASTEXITCODE -ne 0) { Write-Error "Fallo en la publicacion."; exit $LASTEXITCODE }

$Exe = "$PublishDir\SimuladorDiscos.exe"
if (-not (Test-Path $Exe)) { Write-Error "No se encuentra el .exe en $Exe"; exit 1 }

# 4. Montar la carpeta de la release
Write-Host "[*] Copiando ejecutable, guias e instalador..." -ForegroundColor Green
Copy-Item $Exe $AppDir
Copy-Item "$ProjectRoot\scripts\Setup.bat" "$AppDir\INSTALAR (Crear Acceso Directo).bat"
foreach ($doc in "GUIA_DE_USUARIO.md", "GUIA_RAPIDA.md") {
    if (Test-Path "$ProjectRoot\$doc") { Copy-Item "$ProjectRoot\$doc" $AppDir }
}
if (Test-Path "$ProjectRoot\docs\img") {
    New-Item -ItemType Directory -Force -Path "$AppDir\docs\img" | Out-Null
    Copy-Item "$ProjectRoot\docs\img\*" "$AppDir\docs\img"
}

# 5. ZIP
Write-Host "[*] Comprimiendo en ZIP: $ZipPath" -ForegroundColor Green
Start-Sleep -Seconds 2
Compress-Archive -Path "$AppDir\*" -DestinationPath $ZipPath -Force

$sizeMb = [math]::Round((Get-Item $Exe).Length / 1MB, 1)
Write-Host ""
Write-Host "=========================================" -ForegroundColor Cyan
Write-Host " [EXITO] Ejecutable: $AppDir\SimuladorDiscos.exe ($sizeMb MB)" -ForegroundColor Cyan
Write-Host " [EXITO] Paquete:    $ZipPath" -ForegroundColor Cyan
Write-Host "========================================="
Write-Host "Sube el ZIP a Releases de GitHub. Quien lo descargue solo tiene que:"
Write-Host "1. Descomprimirlo."
Write-Host "2. Abrir SimuladorDiscos.exe (o ejecutar el .bat para tener el icono en el escritorio)."
if (-not $env:NO_EXPLORER) { explorer $OutputDir }
