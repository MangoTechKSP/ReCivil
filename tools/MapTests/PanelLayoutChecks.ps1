#requires -Version 7.0
$ErrorActionPreference = 'Stop'
$source = Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot '../../src/Flight.cs')
$fixture = Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot 'PanelLayoutChecks.cs')
$pattern = '(?ms)^        bool panelLayout=.*?^        void OnGUI\(\).*?^        \}[ \t]*\r?$'
$hits = [regex]::Matches($source, $pattern)
if ($hits.Count -ne 1) { throw "Expected one panel layout block, found $($hits.Count)" }
if ($source -notmatch 'SyncPanelLayout\(map\);\s*if\(map\)\{MapFrame\(\);return;\}') {
    throw 'Missing layout sync before the map early return'
}
$code = $fixture.Replace('/* PANEL_METHODS */', $hits[0].Value)
Add-Type -TypeDefinition $code -CompilerOptions '/define:PANEL_LAYOUT_OFFLINE'
[ReCivil.MapTests.PanelLayoutChecks]::Run()
