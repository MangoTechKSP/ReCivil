#requires -Version 7.0
# Compile the production record and replay paths without a Unity scene.
$ErrorActionPreference='Stop'
$source=Get-Content -Raw -LiteralPath "$PSScriptRoot/../../src/Destruction.cs"
$fixture=Get-Content -Raw -LiteralPath "$PSScriptRoot/DamageReplayChecks.cs"
$blocks=foreach($pattern in '(?ms)^        sealed class History \{.*?^        \}[ \t]*\r?$','(?m)^        readonly Dictionary<string,.* changed=.*;\r?$','(?ms)^        Hit Record\(.*?^        \}[ \t]*\r?$','(?ms)^        public void Attach\(Area a\).*?^        \}[ \t]*\r?$'){
    $found=[regex]::Matches($source,$pattern)
    if($found.Count -ne 1){throw "Missing damage replay code for $pattern"}
    $found[0].Value
}
if(!$source.Contains('var hit=Record(area,lot);') -or !$source.Contains('changed.Clear();')){throw 'Missing strike or flight reset'}
$code=$fixture.Replace('/* DAMAGE_METHODS */',($blocks -join [Environment]::NewLine))
Add-Type -TypeDefinition $code -CompilerOptions '/define:DAMAGE_REPLAY_OFFLINE','/optimize+'
[ReCivil.MapTests.DamageReplayChecks]::Run()
