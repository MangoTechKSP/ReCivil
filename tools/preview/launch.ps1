param([string]$KspRoot)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
Push-Location -LiteralPath $root
try {
    $framework = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
    $compiler = Get-ChildItem "$env:ProgramFiles\dotnet\sdk\*\Roslyn\bincore\csc.dll" |
        Sort-Object -Descending LastWriteTime | Select-Object -First 1
    if (!$compiler) { throw 'Install the .NET SDK to render the launcher.' }
    $refs = 'mscorlib','System','System.Core','System.Drawing','System.IO.Compression' |
        ForEach-Object { "/r:$framework\$_.dll" }
    $files = @('tools/preview/LaunchReview.cs', 'tools/LaunchTests/Program.cs',
        'tools/LaunchTests/DestinationChecks.cs', 'tools/LaunchTests/DeskChecks.cs', 'tools/LaunchTests/MigrationChecks.cs', 'src/MigrationRoute.cs', 'tools/LaunchTests/VehicleChecks.cs', 'tools/LaunchTests/BindingChecks.cs', 'src/PositionApi.cs', 'src/VehicleCamera.cs', 'tools/LaunchTests/PanelChecks.cs', 'src/PanelRoute.cs', 'src/SiteValidation.cs', 'src/DepartureStart.cs', 'src/Runway.cs',
        'src/LaunchDesk.cs', 'src/DestinationBrowser.cs', 'src/LaunchDirectory.cs', 'src/DestinationIndex.cs',
        'src/RocketPad.cs', 'src/Texts.cs', 'src/Places/Coordinates.cs',
        'src/Places/PlaceBook.cs', 'Unity/Assets/City/PadFamily.cs')
    New-Item -Path '.work/review' -ItemType Directory -Force | Out-Null
    $locations = Join-Path $root '.work/review/ReCivilPlaces.gz'
    $stream = [System.IO.File]::Create($locations)
    try {
        $zip = [System.IO.Compression.GzipStream]::new($stream,[System.IO.Compression.CompressionMode]::Compress)
        $writer = [System.IO.StreamWriter]::new($zip,[System.Text.UTF8Encoding]::new($false))
        try {
            foreach ($file in 'src/Places/Places.tsv','src/Places/Sights.tsv') {
                foreach ($line in [System.IO.File]::ReadLines((Join-Path $root $file))) {
                    if ($line.Length) { $writer.WriteLine($line) }
                }
            }
        } finally { $writer.Dispose() }
    } finally { $stream.Dispose() }
    if ($KspRoot) {
        # Build the review against the production catalog and landmark definitions.
        # Keep game assemblies in the user's installation and out of the package.
        $managed = (Resolve-Path -LiteralPath (Join-Path $KspRoot 'KSP_x64_Data/Managed')).Path
        $harmony = (Resolve-Path -LiteralPath (Join-Path $KspRoot 'GameData/000_Harmony/0Harmony.dll')).Path
        $targeting = Join-Path ${env:ProgramFiles(x86)} 'Reference Assemblies/Microsoft/Framework/.NETFramework/v4.7.2'
        $references = @('mscorlib','System','System.Core','System.Drawing','System.IO.Compression','Facades/netstandard') |
            ForEach-Object { Join-Path $targeting "$_.dll" }
        $references += @($harmony, (Join-Path $managed 'Assembly-CSharp.dll'), (Join-Path $managed 'UnityEngine.dll'))
        $references += @(Get-ChildItem -LiteralPath $managed -Filter 'UnityEngine.*Module.dll' -File | ForEach-Object FullName)
        $argsFile = @($references | ForEach-Object { '"/reference:' + $_ + '"' })
        $argsFile += @('"/resource:src/Places/Japan.bin.gz,ReCivil.Japan.gz"','tools/preview/LaunchReview.cs')
        $argsFile += @(Get-ChildItem -LiteralPath 'src','src/Places','Unity/Assets/City' -File -Filter '*.cs' |
            ForEach-Object { '"' + $_.FullName + '"' })
        [IO.File]::WriteAllLines((Join-Path $root '.work/review/ui.rsp'),[string[]]$argsFile,[Text.UTF8Encoding]::new($false))
        $refs = @()
        $files = @('@.work/review/ui.rsp')
    }
    & dotnet exec $compiler.FullName "/resource:$locations,ReCivil.Places.gz" /noconfig /nologo /optimize+ /langversion:7.3 /nostdlib @refs /main:ReCivil.Review /out:.work\review\UiReview.exe @files
    if ($LASTEXITCODE) { throw 'Launch review compilation failed' }
    if ($KspRoot) { & .\.work\review\UiReview.exe $managed $harmony }
    else { & .\.work\review\UiReview.exe }
    if ($LASTEXITCODE) { throw 'Launch review failed' }
    Get-ChildItem .work/review/ui-*.png | Select-Object Name,Length
} finally { Pop-Location }
