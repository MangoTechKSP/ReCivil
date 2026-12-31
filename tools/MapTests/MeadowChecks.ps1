#requires -Version 7.0
# Compile the actual cache, footprint guard and matrix builder with CPU stand-ins.
$ErrorActionPreference = 'Stop'
$source = Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot '../../src/Area.cs')
$fixture = Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot 'MeadowChecks.cs')
$pattern = '(?ms)^        sealed class Ground\s*\{.*?^        void Meadow\(ref GrassCell\b.*?^        \}[ \t]*\r?$'
$hits = [regex]::Matches($source, $pattern)
if ($hits.Count -ne 1) { throw "Expected one Grove meadow implementation, found $($hits.Count)" }
$code = $fixture.Replace('/* MEADOW_METHODS */', $hits[0].Value)
foreach($name in 'Put','Queue','PlantBatch'){
    $method=[regex]::Matches($source,'(?ms)^        void '+$name+'\([^\r\n]*\{.*?^        \}')
    if($method.Count -ne 1){throw "Expected one Grove.$name method"}
    $code=$code.Replace("/* $($name.ToUpperInvariant())_METHOD */",$method[0].Value)
}
$garden=[regex]::Matches($source,'(?ms)^ +int id=item\.Model;.*?(?=^ +Grass\+\+;)')
if($garden.Count -ne 1){throw 'Expected one garden submission'}
$code=$code.Replace('/* GARDEN_SUBMISSION */',$garden[0].Value)
$trim=[regex]::Matches($source,'(?ms)^        static int CanopyTrim\(.*?^        static bool TrimTree\(.*?;')
if($trim.Count -ne 1){throw 'Expected the canopy transition methods'}
$code=$code.Replace('/* CANOPY_TRIM */',$trim[0].Value)
foreach($window in 'GRASS_WINDOW','INFILL_WINDOW'){
    $start=if($window -eq 'GRASS_WINDOW'){'float grassRadius='}else{'int west=Mathf.CeilToInt'}
    $block=[regex]::Matches($source,'(?ms)^ +'+[regex]::Escape($start)+'.*?(?=^ +for\(int x=)')
    if($block.Count -ne 1){throw "Expected one $window block"}
    $code=$code.Replace("/* $window */",$block[0].Value)
}
Add-Type -TypeDefinition $code -CompilerOptions '/define:MEADOW_OFFLINE'
[ReCivil.MapTests.MeadowChecks]::Run()
