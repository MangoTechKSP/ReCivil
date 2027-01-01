param(
    [string]$KspRoot='E:\SteamLibrary\steamapps\common\Kerbal Space Program',
    [switch]$Deploy,
    [switch]$Headless,
    [switch]$UseCheckedBundle
)
$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
$mod=Join-Path $root 'GameData\ReCivil'
$work=Join-Path $root '.work'
$gamedata=Join-Path $KspRoot 'GameData'
$dest=Join-Path $gamedata 'ReCivil'
if(!(Test-Path -LiteralPath "$KspRoot\KSP_x64_Data\Managed\Assembly-CSharp.dll")){throw "KSP assembly missing in $KspRoot"}
if(!$UseCheckedBundle){ & "$PSScriptRoot\unity.ps1" -Headless:$Headless }
if(!(Select-String -LiteralPath "$work\unity.log" -Pattern $(if($Headless){'ReCivil HEADLESS CHECKS PASSED'}else{'ReCivil CHECKS PASSED'}) -Quiet)){throw 'Run tools\unity.ps1 first.'}
$bundle=Get-Item -LiteralPath "$mod\PluginData\recivil.bundle"
foreach($filename in 'recivil.bundle','recivil-linux.bundle','recivil-macos.bundle'){
    $asset=Get-Item -LiteralPath "$mod\PluginData\$filename"
    if($asset.Length -lt 1000000){throw "Missing shader or textures in $filename"}
    if($asset.LastWriteTimeUtc -lt $bundle.LastWriteTimeUtc){$bundle=$asset}
}
$changed=Get-ChildItem -LiteralPath "$root\Unity\Assets" -Recurse -File |
    Where-Object { $_.Extension -in '.cs','.shader','.compute','.cginc','.png' -and $_.Name -ne 'FleetTest.cs' -and $_.LastWriteTimeUtc -gt $bundle.LastWriteTimeUtc }
if($changed){throw "Rebuild the Unity bundle for $($changed.Name)"}
$tiles=@(Get-ChildItem -LiteralPath "$mod\PluginData\Atlas" -Filter *.rcz -File)
if($tiles.Count -lt 776){throw 'Incomplete atlas'}
$models=@(Get-ChildItem -LiteralPath "$mod\PluginData\Models" -Filter *.rcm -File)
$landmarks=Import-Csv -LiteralPath "$root\Checks\landmarks.csv"
if($models.Count -ne $landmarks.Count -or $models.Count -lt 1420){throw 'Rebuild the complete landmark inventory with the Unity checks.'}
& dotnet build "$root\ReCivil.csproj" -c Release --nologo "-p:KspRoot=$KspRoot"
if($LASTEXITCODE){throw 'Compile failed'}
New-Item -ItemType Directory -Path "$mod\Plugins" -Force |Out-Null
Copy-Item -LiteralPath "$root\bin\Release\net472\ReCivil.dll" -Destination "$mod\Plugins\ReCivil.dll" -Force
Copy-Item -LiteralPath "$root\README.md" -Destination "$mod\README.md" -Force
Copy-Item -LiteralPath "$root\Checks\landmarks.csv" -Destination "$mod\PluginData\landmarks.csv" -Force
Copy-Item -LiteralPath "$root\LICENSE" -Destination "$mod\LICENSE" -Force
Copy-Item -LiteralPath "$root\Checks\waterfalls.csv" -Destination "$mod\PluginData\waterfalls.csv" -Force
New-Item -ItemType Directory -Path "$mod\docs" -Force | Out-Null
Get-ChildItem -LiteralPath "$root\docs" -File |Copy-Item -Destination "$mod\docs" -Force
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo "/out:$work\Probe.exe" "$PSScriptRoot\Probe.cs"
if($LASTEXITCODE){throw 'Probe failed to compile'}
& "$work\Probe.exe" $KspRoot "$mod\Plugins" "$mod\PluginData" "$mod\docs\aprons.tsv"
if($LASTEXITCODE){throw 'Local assembly check failed'}
$managed=Join-Path $KspRoot 'KSP_x64_Data\Managed'
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize+ "/r:$mod\Plugins\ReCivil.dll" "/r:$managed\UnityEngine.CoreModule.dll" "/out:$work\StockGroundCheck.exe" "$PSScriptRoot\StockGroundCheck.cs"
if($LASTEXITCODE){throw 'Ground check failed to compile'}
& "$work\StockGroundCheck.exe" "$mod\Plugins" $managed "$gamedata\000_Harmony" "$mod\PluginData"
if($LASTEXITCODE){throw 'Ground clearance check failed'}
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize+ /codepage:65001 "/out:$work\PositionCheck.exe" "$PSScriptRoot\PositionCheck.cs"
if($LASTEXITCODE){throw 'Position check failed to compile'}
& "$work\PositionCheck.exe" $managed "$mod\Plugins\ReCivil.dll" "$mod\PluginData"
if($LASTEXITCODE){throw 'Position search check failed'}
& "$PSScriptRoot\DeckTests\Run.ps1" -KspRoot $KspRoot
Push-Location -LiteralPath $root
try {
    & dotnet run --project "$PSScriptRoot\AirfieldTests" -c Release "-p:Managed=$managed"
    if($LASTEXITCODE){throw 'Airport geometry checks failed'}
} finally { Pop-Location }
Add-Type -AssemblyName System.IO.Compression.FileSystem
$version=([xml](Get-Content -LiteralPath "$root\ReCivil.csproj" -Raw)).Project.PropertyGroup.Version | Where-Object { $_ }
if($version -notmatch '^\d+\.\d+\.\d+(?:-beta\.[1-9]\d*)?$'){throw 'Invalid project version'}
$archive=Join-Path $work "ReCivil-Sol-$version.zip"
$files=Get-ChildItem -LiteralPath $mod -Recurse -File | Where-Object { ($_.DirectoryName -ne "$mod\docs" -or (Test-Path -LiteralPath (Join-Path "$root\docs" $_.Name))) -and $_.FullName -notlike "$mod\PluginData\Cache\*" -and $_.Extension -ne '.tmp' }
# Validate the actual ZIP paths before replacing a previous local build.
$payload='^GameData/ReCivil/(LICENSE|README\.md|ZZ_SolScatters\.cfg|Plugins/ReCivil\.dll|' +
    'docs/[^/]+\.(md|tsv|txt)|PluginData/((Atlas|Cover|LiDAR|Models|Ortho|Trees|Vision)/)?' +
    '[^/]+\.(agl|bundle|csv|ort|pts|rcc|rcm|rct|rcz|rtm|tsv|vision|wc))$'
$entries=@{}
foreach($item in $files){
    $relative=$item.FullName.Substring($root.Length+1).Replace('\','/')
    if($relative -cnotmatch $payload -or
       $entries.ContainsKey($relative) -or ($item.Attributes -band [IO.FileAttributes]::ReparsePoint)){
        throw "Unexpected or duplicate distribution entry: $relative"
    }
    $entries[$relative]=$item
}
if(!$entries['GameData/ReCivil/LICENSE'].Length -or !$entries['GameData/ReCivil/Plugins/ReCivil.dll'].Length){throw 'Missing distribution license or plugin'}
if(Test-Path -LiteralPath $archive){Remove-Item -LiteralPath $archive -Force}
$zip=[IO.Compression.ZipFile]::Open($archive,[IO.Compression.ZipArchiveMode]::Create)
try {
    foreach($item in $files){
        $relative=$item.FullName.Substring($root.Length+1).Replace('\','/')
        [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip,$item.FullName,$relative) | Out-Null
    }
} finally {$zip.Dispose()}
Write-Host "$archive ($($files.Count) files)"
$localVersion=$version
if($version -match '^([0-9.]+)-beta\.([0-9]+)$'){
    $localVersion='{0}-Beta-{1:D2}' -f $Matches[1],[int]$Matches[2]
}
Copy-Item -LiteralPath $archive -Destination "$root\ReCivil-Sol-$localVersion.zip" -Force
if(!$Deploy){return}
if(Get-Process -Name KSP_x64,KSP -ErrorAction SilentlyContinue){throw 'KSP is running. GameData has not been updated.'}
if(Test-Path -LiteralPath $dest){
    if(!(Test-Path -LiteralPath "$dest\Plugins\ReCivil.dll")){throw "Existing unrelated directory at $dest"}
    $backup=Join-Path $work ('before-deploy-'+(Get-Date -Format 'yyyyMMdd-HHmmss')+'.zip')
    [IO.Compression.ZipFile]::CreateFromDirectory($dest,$backup)
    Write-Host "Previous installation $backup"
}
foreach($item in $files){
    $relative=$item.FullName.Substring($mod.Length+1)
    $target=Join-Path $dest $relative
    if($relative -eq 'PluginData\zones.csv' -and (Test-Path -LiteralPath $target)){continue}
    New-Item -Path (Split-Path -Parent $target) -ItemType Directory -Force | Out-Null
    Copy-Item -LiteralPath $item.FullName -Destination $target -Force
    if((Get-FileHash -LiteralPath $item.FullName).Hash -ne (Get-FileHash -LiteralPath $target).Hash){throw "Mismatch $target"}
}
Write-Host "Verified deployment to $dest"
