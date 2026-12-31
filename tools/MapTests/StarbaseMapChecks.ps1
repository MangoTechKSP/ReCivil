#requires -Version 7.0
$ErrorActionPreference='Stop'
$code=Get-Content -Raw -LiteralPath "$PSScriptRoot/StarbaseMapChecks.cs"
$source=Get-Content -Raw -LiteralPath "$PSScriptRoot/../../src/Starbase.cs"
$yard=Get-Content -Raw -LiteralPath "$PSScriptRoot/../../src/StarbaseFacilities.cs"
$flight=Get-Content -Raw -LiteralPath "$PSScriptRoot/../../src/Flight.cs"
$park=[regex]::Matches($source,'(?ms)^        bool mapParked;.*?^        \}[ \t]*\r?$')
$hide=[regex]::Matches($yard,'(?ms)^            internal void Hide\(\).*?^            \}[ \t]*\r?$')
if($park.Count -ne 1 -or $hide.Count -ne 1){throw 'Starbase parking methods missing'}
if(!$flight.Contains('starbase.Tick(earth,material,centreLat,centreLon,localScene,lite,park && !contacts);')){throw 'Solid contact policy'}
if($source -notmatch 'if\(ParkScenery\(suspend\)\)return;\s+UpdateFacilities\('){throw 'Range checks must follow map parking'}
$code=$code.Replace('/* PARK */',$park[0].Value).Replace('/* HIDE */',$hide[0].Value)
Add-Type -TypeDefinition $code -CompilerOptions '/define:STARBASE_MAP_OFFLINE'
[ReCivil.MapTests.StarbaseMapChecks]::Run()
