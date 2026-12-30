$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
Add-Type -Path @((Join-Path $root 'src/MapFrame.cs'), (Join-Path $root 'src/MapContacts.cs'), (Join-Path $PSScriptRoot 'MapFrameChecks.cs'))
[ReCivil.Flight]::Main()
