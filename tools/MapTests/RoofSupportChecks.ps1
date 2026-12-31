#requires -Version 7.0
# Compile the production selection, scheduling and propagation gates without a Unity scene.
$ErrorActionPreference='Stop'
$fall=Get-Content -Raw -LiteralPath "$PSScriptRoot/../../src/Collateral.cs"
$damage=Get-Content -Raw -LiteralPath "$PSScriptRoot/../../src/Destruction.cs"
$reach=Get-Content -Raw -LiteralPath "$PSScriptRoot/../../Unity/Assets/City/CollapseReach.cs"
$code=Get-Content -Raw -LiteralPath "$PSScriptRoot/RoofSupportChecks.cs"
function Get-CheckedRoofBlock([string]$source,[string]$pattern){
    $found=[regex]::Matches($source,$pattern)
    if($found.Count -ne 1){throw "Expected one roof support block for $pattern"}
    $found[0].Value
}
$methods=foreach($start in 'struct Fall ','static bool LosesRoofSupport\(','void ReleaseRoof\(','void ScheduleFall\('){
    Get-CheckedRoofBlock $fall "(?ms)^        $start.*?^        \}[ \t]*\r?$"
}
$code=$code.Replace('/* FALL_METHODS */',($methods -join [Environment]::NewLine))
$code=$code.Replace('/* EMITS */',(Get-CheckedRoofBlock $reach 'public static bool Emits\(.*?;'))
$code=$code.Replace('/* SECONDARY */',(Get-CheckedRoofBlock $damage 'hit\.Secondary\s*=\s*secondary;'))
$code=$code.Replace('/* GENERATE_GATE */',(Get-CheckedRoofBlock $damage '(?ms)^ +if\(sim\.Total\)a\.Destroyed.*?ScheduleFall\(.*?\);'))
Add-Type -TypeDefinition $code -CompilerOptions '/define:ROOF_SUPPORT_OFFLINE','/optimize+'
[ReCivil.MapTests.RoofSupportChecks]::Run()
