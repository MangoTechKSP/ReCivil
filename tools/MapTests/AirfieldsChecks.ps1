#requires -Version 7.0
# No KSP or Unity references. Compile the live methods with instrumented stand-ins.
$ErrorActionPreference = 'Stop'
$source = Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot '../../src/Airfields.cs')
$fixture = Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot 'AirfieldsChecks.cs')
$flight = Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot '../../src/Flight.cs')
$sites = Get-Content -Raw -LiteralPath "$PSScriptRoot/../../src/AirportSites.cs"
$contact = [regex]::Matches($sites,'(?m)^        internal (?:const string (?:Prefix|RunwayContactKey)|static bool RunwayContact)[^;]*;')
$departure = [regex]::Matches($sites,'(?m)^        static bool (?:DeckEnabled|TaxiEnabled)=>[^;]+;')
$saveContact = [regex]::Matches($flight,'PlayerPrefs\.SetInt\(LaunchSettings\.RunwayContactKey,[^;]+;')
if ($contact.Count -ne 3 -or $departure.Count -ne 2 -or $saveContact.Count -ne 1) {
    throw 'Expected runway contact read and write paths'
}
$fixture = $fixture.Replace('/* CONTACT_DEFAULT */', ($contact.Value -join [Environment]::NewLine))
$fixture = $fixture.Replace('/* DEPARTURE_PREFS */', ($departure.Value -join [Environment]::NewLine))
$fixture = $fixture.Replace('/* SAVE_CONTACT */', $saveContact[0].Value)
$deck = [regex]::Matches($flight,'\bbool\s+localDeck\s*=[^;]+;')
if ($deck.Count -ne 1) { throw 'Expected one Flight.Update runway contact guard' }
$fixture = $fixture.Replace('/* FLIGHT_DECK */', $deck[0].Value)
$methods = foreach ($name in 'Tick','Dispose') {
    # Only the outer Airfields methods, up to the closing brace at the same indent.
    $pattern = "(?ms)^(?<indent>[ \t]+)public\s+void\s+$name\s*\(.*?^\k<indent>\}[ \t]*\r?$"
    $hits = [regex]::Matches($source, $pattern)
    if ($hits.Count -ne 1) { throw "Expected one Airfields.$name method, found $($hits.Count)" }
    $hits[0].Value
}
$extensions = [regex]::Match($source, '(?ms)^        static void Extensions\(.*?^        \}').Value
$survey = [regex]::Match($source, '(?ms)^        sealed class DeckSurvey \{.*?(?=^        float nextSurvey;)').Value
$code = $fixture.Replace('/* AIRFIELDS_METHODS */', ($methods -join [Environment]::NewLine) + "`n$extensions`n$survey")
Add-Type -TypeDefinition $code -CompilerOptions '/define:AIRFIELDS_OFFLINE'
[ReCivil.MapTests.AirfieldsChecks]::Run()

# Runway registration and flight previews share the production projection.
$starts = Get-Content -Raw -LiteralPath "$PSScriptRoot/RunwayStartChecks.cs"
$starts = $starts.Replace('/* EXTENSIONS */', $extensions)
foreach ($name in 'Register','Datum','Departure','DepartureDatum') {
    $body = if ($name -eq 'Register') { $sites } else { $source }
    $hits = [regex]::Matches($body, "(?ms)^        (?:internal (?:static )?Runway\.Profile|(?:static )?void) $name\(.*?^        \}")
    if ($hits.Count -ne 1) { throw "Expected one $name method" }
    $starts = $starts.Replace("/* $($name.ToUpperInvariant()) */", $hits[0].Value)
}
foreach ($unit in 'Runway','Places/Coordinates') {
    $body = Get-Content -Raw -LiteralPath "$PSScriptRoot/../../src/$unit.cs"
    $starts += [Environment]::NewLine + $body.Substring($body.IndexOf('namespace ReCivil'))
}
Add-Type -TypeDefinition $starts -CompilerOptions '/define:AIRFIELDS_OFFLINE'
[ReCivil.MapTests.RunwayStartChecks]::Run("$PSScriptRoot/../../GameData/ReCivil/PluginData/airports.tsv")
