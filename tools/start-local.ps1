param(
    [int]$Port = 25177
)

$ErrorActionPreference = 'Stop'

$projectRoot = Split-Path -Parent $PSScriptRoot
$sitePath = Join-Path $projectRoot 'CLINICA.BancoSangre.Web'
$iisExpress = @(
    'C:\Program Files\IIS Express\iisexpress.exe',
    'C:\Program Files (x86)\IIS Express\iisexpress.exe'
) | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1

if (-not $iisExpress) {
    throw 'IIS Express no está instalado.'
}

$stdoutLog = Join-Path $env:TEMP 'BancoSangre-iisexpress.log'
$stderrLog = Join-Path $env:TEMP 'BancoSangre-iisexpress-error.log'
Remove-Item -LiteralPath $stdoutLog, $stderrLog -Force -ErrorAction SilentlyContinue

Start-Process -FilePath $iisExpress `
    -ArgumentList @((('/path:"{0}"') -f $sitePath), "/port:$Port", '/clr:v4.0', '/systray:false') `
    -WorkingDirectory $sitePath `
    -RedirectStandardOutput $stdoutLog `
    -RedirectStandardError $stderrLog `
    -WindowStyle Hidden

Write-Output "Sitio iniciado en http://localhost:$Port/"
