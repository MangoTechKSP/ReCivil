#requires -Version 7.0
$ErrorActionPreference='Stop'
$source=Get-Content -Raw -LiteralPath "$PSScriptRoot/SceneParkingChecks.cs"
foreach($name in 'SpaceportScene','GreatWallScene'){
    $text=Get-Content -Raw -LiteralPath "$PSScriptRoot/../../src/$name.cs"
    $token=if($name -eq 'SpaceportScene'){'PADS'}else{'WALL'}
    $final=if($name -eq 'SpaceportScene'){'Dispose'}else{'Clear'}
    $blocks=foreach($method in 'Park','Tick',$final){
        $pattern="(?ms)^        (?:(?:internal|public) )?void $method\(.*?^        \}[ \t]*\r?$"
        $matchesFound=[regex]::Matches($text,$pattern)
        if($matchesFound.Count -ne 1){throw "Expected one $name.$method"}
        $matchesFound[0].Value
    }
    $source=$source.Replace("/* $token */",($blocks -join [Environment]::NewLine))
}
Add-Type -TypeDefinition $source -CompilerOptions '/define:MAP_SCENERY_OFFLINE','/nowarn:0649'
[ReCivil.MapTests.SceneParkingChecks]::Run()
