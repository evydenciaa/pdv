$ErrorActionPreference = 'Stop'
Get-CimInstance Win32_OperatingSystem | Select-Object Caption,Version,BuildNumber,OSArchitecture
Get-CimInstance Win32_VideoController | Select-Object Name,DriverVersion
Add-Type -AssemblyName System.Windows.Forms
[System.Windows.Forms.Screen]::AllScreens | Select-Object DeviceName,Primary,Bounds,WorkingArea
Get-AppxPackage Microsoft.Windows.Photos | Select-Object Name,Version
Get-ItemProperty 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Explorer\FileExts\.jpg\UserChoice' -ErrorAction SilentlyContinue | Select-Object ProgId
if (Get-Command dotnet -ErrorAction SilentlyContinue) { dotnet --list-sdks }
Write-Host 'Do not commit diagnostics containing personal information.'
