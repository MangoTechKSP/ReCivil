#requires -Version 7.0
# Compile the actual cache, footprint guard and matrix builder with CPU stand-ins.
$ErrorActionPreference = 'Stop'
$source = Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot '../../src/Area.cs')
$fixture = Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot 'MeadowChecks.cs')
$pattern = '(?ms)^        sealed class Ground\s*\{.*?^        void Meadow\(ref GrassCell\b.*?^        \}[ \t]*\r?$'
$hits = [regex]::Matches($source, $pattern)
if ($hits.Count -ne 1) { throw "Expected one Grove meadow implementation, found $($hits.Count)" }
$code = $fixture.Replace('/* MEADOW_METHODS */', $hits[0].Value)
Add-Type -TypeDefinition $code -CompilerOptions '/define:MEADOW_OFFLINE'
[ReCivil.MapTests.MeadowChecks]::Run()
