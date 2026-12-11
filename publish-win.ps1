$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$out = Join-Path (Split-Path $PSScriptRoot -Parent) 'practica_publish'
# Do not put build output inside the source tree (avoids duplicate static assets).
dotnet publish .\WebApplicationMVCShoes.csproj -c Release -r win-x64 --self-contained true -o $out
if ($LASTEXITCODE -ne 0) { throw 'dotnet publish failed' }
Write-Host "Published: $out"
Write-Host "Run WebApplicationMVCShoes.exe from the published folder."
