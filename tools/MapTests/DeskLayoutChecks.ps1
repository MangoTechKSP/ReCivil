#requires -Version 7.0
$ErrorActionPreference='Stop'
$code=Get-Content -Raw -LiteralPath "$PSScriptRoot/DeskLayoutChecks.cs"
$gui=Get-Content -Raw -LiteralPath "$PSScriptRoot/../../src/DeskGui.cs"
$site=Get-Content -Raw -LiteralPath "$PSScriptRoot/../../src/AirportSites.cs"
$entry=[regex]::Match($site,'(?ms)^        IEnumerator Start\(\)\{(.*?)^            int seen=')
if(!$entry.Success){throw 'Missing AirportSites startup'}
$parts=@('void Begin(){'+$entry.Groups[1].Value.Replace('yield break;','return;')+'}')
foreach($pattern in '(?ms)^        bool deskLayout=.*?(?=^        void ShowIcon\()',
                    '(?ms)^        void OpenDesk\(\).*?(?=^        void OnDestroy\()',
                    '(?ms)^        void OnGUI\(\).*?^        \}[ \t]*\r?$'){
    $hits=[regex]::Matches($gui,$pattern)
    if($hits.Count -ne 1){throw "Missing desk method for $pattern"}
    $parts+=$hits[0].Value
}
$code=$code.Replace('/* DESK_METHODS */',($parts -join [Environment]::NewLine))
Add-Type -TypeDefinition $code -CompilerOptions '/define:DESK_LAYOUT_OFFLINE','/nowarn:0414'
[ReCivil.MapTests.DeskLayoutChecks]::Run()
