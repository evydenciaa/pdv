$ErrorActionPreference = 'Stop'
Push-Location (Join-Path $PSScriptRoot '..')
try {
  dotnet --info
  if ($LASTEXITCODE -ne 0) { throw 'SDK unavailable' }
  dotnet run --project tests/PdvLive.Smoke -c Release
  if ($LASTEXITCODE -ne 0) { throw 'Smoke failed' }
  dotnet build src/PdvLive.App -c Release
  if ($LASTEXITCODE -ne 0) { throw 'Desktop build failed' }
  Write-Host 'Build and smoke passed; physical QA still required.'
} finally { Pop-Location }
