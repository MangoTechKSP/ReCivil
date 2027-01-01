#requires -Version 7.0
# Compile the actual cache, footprint guard and matrix builder with CPU stand-ins.
$ErrorActionPreference = 'Stop'
$source = Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot '../../src/Area.cs')
$fixture = Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot 'MeadowChecks.cs')
$pattern = '(?ms)^        sealed class Ground\s*\{.*?^        void Meadow\(ref GrassCell\b.*?^        \}[ \t]*\r?$'
$hits = [regex]::Matches($source, $pattern)
if ($hits.Count -ne 1) { throw "Expected one Grove meadow implementation, found $($hits.Count)" }
$code = $fixture.Replace('/* MEADOW_METHODS */', $hits[0].Value)
$models=Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot '../../Unity/Assets/City/Foliage.cs')
$fan=[regex]::Matches($models,'(?ms)^ +\}else if\(id==3 \|\| id==LightGrass\)\{(.*?)(?=^ +\}else if\(id==14\))')
if($fan.Count -ne 1){throw 'Expected one grass model branch'}
$code=$code.Replace('/* FAN_MESH */',$fan[0].Groups[1].Value)
$mix=[regex]::Matches($source,'(?m)^        internal static uint Mix\(uint x\).*')
if($mix.Count -ne 1){throw 'Expected one meadow hash'}
$code=$code.Replace('/* MIX_METHOD */',$mix[0].Value)
$infill=[regex]::Matches($source,'(?ms)^ +float infill=.*?^                \}[ \t]*\r?$')
if($infill.Count -ne 1){throw 'Expected one meadow infill pass'}
$code=$code.Replace('/* INFILL */',$infill[0].Value)
$code=$code.Replace('/* INFILL_RADIUS */',[regex]::Match($infill[0].Value,'float infill=[^;]+;').Value)
$code=$code.Replace('/* INFILL_POINT */',[regex]::Match($infill[0].Value,'var p=new Vector2\([^;]+;').Value)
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
    $start,$end=if($window -eq 'GRASS_WINDOW'){'float grassRadius=','for(int x='}else{'int west=Mathf.FloorToInt','int originX='}
    $block=[regex]::Matches($source,'(?ms)^ +'+[regex]::Escape($start)+'.*?(?=^ +'+[regex]::Escape($end)+')')
    if($block.Count -ne 1){throw "Expected one $window block"}
    $code=$code.Replace("/* $window */",$block[0].Value)
}
Add-Type -TypeDefinition $code -CompilerOptions '/define:MEADOW_OFFLINE'
[ReCivil.MapTests.MeadowChecks]::Run()
