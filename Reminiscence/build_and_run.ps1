# ======================================================
# 1. Variables Dinamicas
# ======================================================
$Origen = $PSScriptRoot
$ModName = Split-Path -Leaf $Origen

$Usuario = $env:USERNAME
$Destino = "C:\Users\$Usuario\Documents\My Games\Terraria\tModLoader\ModSources\$ModName"
$ModsDir = "C:\Users\$Usuario\Documents\My Games\Terraria\tModLoader\Mods"
$ModPacksDir = Join-Path $ModsDir "ModPacks"
$ModPackFile = Join-Path $ModPacksDir "Solo$ModName.json"
$ConfigFile = Join-Path $Origen "tmod_path.env"

# ======================================================
# 2. Configurar Ruta de tModLoader
# ======================================================
if (Test-Path $ConfigFile) {
    $TModDir = Get-Content $ConfigFile -Raw
    $TModDir = $TModDir.Trim()
} else {
    Write-Host "======================================================" -ForegroundColor Cyan
    Write-Host "CONFIGURACION INICIAL DE TMODLOADER" -ForegroundColor Cyan
    Write-Host "======================================================" -ForegroundColor Cyan
    Write-Host "No se ha detectado la ruta de tModLoader."
    Write-Host "Ejemplo: C:\Program Files (x86)\Steam\steamapps\common\tModLoader"
    Write-Host ""
    $TModDir = Read-Host "Ingresa la ruta de la carpeta de tModLoader"
    $TModDir = $TModDir.Replace('"', '').Trim()
    
    if ([string]::IsNullOrWhiteSpace($TModDir)) {
        Write-Host "[ERROR] No ingresaste ninguna ruta." -ForegroundColor Red
        Read-Host "Presiona Enter para salir..."
        exit 1
    }
    
    $TModDir | Out-File -FilePath $ConfigFile -Encoding utf8
}

$StartBat = Join-Path $TModDir "start-tModLoader.bat"

if (-not (Test-Path $StartBat)) {
    Write-Host "[ERROR] No se encontro 'start-tModLoader.bat' en: $TModDir" -ForegroundColor Red
    Write-Host "Borra el archivo 'tmod_path.env' para intentar nuevamente." -ForegroundColor Yellow
    Read-Host "Presiona Enter para salir..."
    exit 1
}

# ======================================================
# 3. Verificando Modpack
# ======================================================
if (-not (Test-Path $ModPacksDir)) {
    New-Item -ItemType Directory -Path $ModPacksDir -Force | Out-Null
}

if (-not (Test-Path $ModPackFile)) {
    Write-Host "Creando modpack 'Solo$ModName.json'..." -ForegroundColor Yellow
    $JsonContent = @"
[
  "$ModName"
]
"@
    $JsonContent | Out-File -FilePath $ModPackFile -Encoding utf8
}

# ======================================================
# 4. Copiando Archivos
# ======================================================
Write-Host "======================================================" -ForegroundColor Cyan
Write-Host "Copiando archivos de $ModName a ModSources..." -ForegroundColor Cyan
Write-Host "======================================================" -ForegroundColor Cyan

if (-not (Test-Path $Destino)) {
    New-Item -ItemType Directory -Path $Destino -Force | Out-Null
}

robocopy "$Origen" "$Destino" /MIR /XD .git .vs bin obj /XF tmod_path.env *.bat *.ps1

# ======================================================
# 5. Compilando Mod
# ======================================================
Write-Host "`n======================================================" -ForegroundColor Cyan
Write-Host "Buildeando Mod..." -ForegroundColor Cyan
Write-Host "======================================================" -ForegroundColor Cyan

Set-Location $TModDir

$Process = Start-Process -FilePath $StartBat -ArgumentList "-build `"$Destino`"", "-eac" -NoNewWindow -Wait -PassThru

if ($Process.ExitCode -ne 0) {
    Write-Host "`n[ERROR] Ocurrio un error durante la compilacion." -ForegroundColor Red
    Read-Host "Presiona Enter para salir..."
    exit 1
}

# ======================================================
# 6. Ejecutando Juego
# ======================================================
Write-Host "`n======================================================" -ForegroundColor Green
Write-Host "Compilacion exitosa. Abriendo tModLoader..." -ForegroundColor Green
Write-Host "======================================================" -ForegroundColor Green

Start-Process -FilePath $StartBat -ArgumentList "-modpack `"Solo$ModName`"" -WorkingDirectory $TModDir