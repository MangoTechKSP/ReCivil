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
        'tools/LaunchTests/DeskChecks.cs', 'tools/LaunchTests/MigrationChecks.cs', 'src/MigrationRoute.cs', 'tools/LaunchTests/VehicleChecks.cs', 'src/VehicleCamera.cs', 'tools/LaunchTests/PanelChecks.cs', 'src/PanelRoute.cs', 'src/SiteValidation.cs', 'src/DepartureStart.cs', 'src/Runway.cs',
        'src/LaunchDesk.cs', 'src/LaunchDirectory.cs', 'src/DestinationIndex.cs',
        'src/RocketPad.cs', 'src/Texts.cs', 'src/Places/Coordinates.cs',
        'src/Places/PlaceBook.cs', 'Unity/Assets/City/PadFamily.cs')
    New-Item -Path '.work/review' -ItemType Directory -Force | Out-Null
    & dotnet exec $compiler.FullName /noconfig /nologo /optimize+ /langversion:7.3 /nostdlib @refs /main:ReCivil.Review /out:.work\review\UiReview.exe @files
    if ($LASTEXITCODE) { throw 'Launch review compilation failed' }
    & .\.work\review\UiReview.exe
    if ($LASTEXITCODE) { throw 'Launch review failed' }
    Get-ChildItem .work/review/ui-*.png | Select-Object Name,Length
} finally { Pop-Location }
