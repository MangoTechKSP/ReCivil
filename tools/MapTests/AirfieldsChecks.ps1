#requires -Version 7.0
# No KSP or Unity references. Compile the live methods with instrumented stand-ins.
$ErrorActionPreference = 'Stop'
$source = Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot '../../src/Airfields.cs')
$fixture = Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot 'AirfieldsChecks.cs')
$methods = foreach ($name in 'Tick','Dispose') {
    # Only the outer Airfields methods, up to the closing brace at the same indent.
    $pattern = "(?ms)^(?<indent>[ \t]+)public\s+void\s+$name\s*\(.*?^\k<indent>\}[ \t]*\r?$"
    $hits = [regex]::Matches($source, $pattern)
    if ($hits.Count -ne 1) { throw "Expected one Airfields.$name method, found $($hits.Count)" }
    $hits[0].Value
}
$code = $fixture.Replace('/* AIRFIELDS_METHODS */', ($methods -join [Environment]::NewLine))
Add-Type -TypeDefinition $code -CompilerOptions '/define:AIRFIELDS_OFFLINE'
[ReCivil.MapTests.AirfieldsChecks]::Run()
