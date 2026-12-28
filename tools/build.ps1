param(
    [string]$KspRoot='E:\SteamLibrary\steamapps\common\Kerbal Space Program',
    [switch]$Deploy,
    [switch]$Headless,
    [switch]$IncludePhoto,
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
if($bundle.Length -lt 1000000){throw 'Missing shader or textures'}
$changed=Get-ChildItem -LiteralPath "$root\Unity\Assets" -Recurse -File |
    Where-Object { $_.Extension -in '.cs','.shader','.compute','.cginc','.png' -and $_.Name -ne 'FleetTest.cs' -and $_.LastWriteTimeUtc -gt $bundle.LastWriteTimeUtc }
if($changed){throw "Rebuild the Unity bundle for $($changed.Name)"}
$tiles=@(Get-ChildItem -LiteralPath "$mod\PluginData\Atlas" -Filter *.rcz -File)
if($tiles.Count -lt 734){throw 'Incomplete atlas'}
$models=@(Get-ChildItem -LiteralPath "$mod\PluginData\Models" -Filter *.rcm -File)
if($models.Count -ne 190){throw 'Rebuild the 190 landmark models with the Unity checks.'}
& dotnet build "$root\ReCivil.csproj" -c Release --nologo "-p:KspRoot=$KspRoot"
if($LASTEXITCODE){throw 'Compile failed'}
New-Item -ItemType Directory -Path "$mod\Plugins" -Force |Out-Null
Copy-Item -LiteralPath "$root\bin\Release\net472\ReCivil.dll" -Destination "$mod\Plugins\ReCivil.dll" -Force
Copy-Item -LiteralPath "$root\README.md" -Destination "$mod\README.md" -Force
Copy-Item -LiteralPath "$root\Checks\landmarks.csv" -Destination "$mod\PluginData\landmarks.csv" -Force
Copy-Item -LiteralPath "$root\LICENSE" -Destination "$mod\LICENSE" -Force
$photo=Join-Path $root 'PhotoTool'
$photoDest=Join-Path $KspRoot 'ReCivilPhoto'
if($IncludePhoto -and (!(Test-Path -LiteralPath "$photo\ReCivilPhoto.exe") -or !(Test-Path -LiteralPath "$photo\Models\sites.npz") -or !(Test-Path -LiteralPath "$photo\Models\vision.onnx"))){throw 'Missing offline photo tool or model'}
if((Import-Csv -LiteralPath "$root\Checks\landmarks.csv").Count -ne 190){throw 'Missing landmarks'}
Copy-Item -LiteralPath "$root\Checks\waterfalls.csv" -Destination "$mod\PluginData\waterfalls.csv" -Force
New-Item -ItemType Directory -Path "$mod\docs" -Force | Out-Null
Get-ChildItem -LiteralPath "$root\docs" -File |Copy-Item -Destination "$mod\docs" -Force
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo "/out:$work\Probe.exe" "$PSScriptRoot\Probe.cs"
if($LASTEXITCODE){throw 'Probe failed to compile'}
& "$work\Probe.exe" $KspRoot "$mod\Plugins" "$mod\PluginData" "$mod\docs\aprons.tsv"
if($LASTEXITCODE){throw 'Local assembly check failed'}
Add-Type -AssemblyName System.IO.Compression.FileSystem
$version=([xml](Get-Content -LiteralPath "$root\ReCivil.csproj" -Raw)).Project.PropertyGroup.Version | Where-Object { $_ }
if($version -notmatch '^\d+\.\d+\.\d+$'){throw 'Invalid project version'}
$archive=Join-Path $work "ReCivil-Sol-$version.zip"
if(Test-Path -LiteralPath $archive){Remove-Item -LiteralPath $archive -Force}
$files=Get-ChildItem -LiteralPath $mod -Recurse -File | Where-Object { $_.FullName -notlike "$mod\PluginData\Cache\*" -and $_.Name -ne 'PhotoResult.txt' -and $_.Extension -ne '.tmp' }
$photoFiles=@()
if($IncludePhoto){$photoFiles=Get-ChildItem -LiteralPath $photo -File -Recurse |Where-Object { $_.Name -ne 'PhotoResult.txt' -and $_.Extension -ne '.tmp' }}
$zip=[IO.Compression.ZipFile]::Open($archive,[IO.Compression.ZipArchiveMode]::Create)
try {
    foreach($item in $files){
        $relative=$item.FullName.Substring($root.Length+1).Replace('\','/')
        [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip,$item.FullName,$relative) | Out-Null
    }
    foreach($item in $photoFiles){
        $relative='ReCivilPhoto/'+$item.FullName.Substring($photo.Length+1).Replace('\','/')
        [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip,$item.FullName,$relative) |Out-Null
    }
} finally {$zip.Dispose()}
Write-Host "$archive ($($files.Count+$photoFiles.Count) files)"
Copy-Item -LiteralPath $archive -Destination "$root\ReCivil-Sol-$version.zip" -Force
if(!$Deploy){return}
if(Get-Process -Name KSP_x64,KSP -ErrorAction SilentlyContinue){throw 'KSP is running. GameData has not been updated.'}
if(Test-Path -LiteralPath $photoDest){
    if(!(Test-Path -LiteralPath "$photoDest\ReCivilPhoto.exe")){throw "Unrelated directory at $photoDest"}
    $previous=Join-Path $work ('before-photo-'+(Get-Date -Format 'yyyyMMdd-HHmmss')+'.zip')
    [IO.Compression.ZipFile]::CreateFromDirectory($photoDest,$previous)
    Write-Host "Previous photo tool $previous"
}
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
foreach($item in $photoFiles){
    $target=Join-Path $photoDest $item.FullName.Substring($photo.Length+1)
    New-Item -Path (Split-Path -Parent $target) -ItemType Directory -Force |Out-Null
    Copy-Item -LiteralPath $item.FullName -Destination $target -Force
    if((Get-FileHash -LiteralPath $item.FullName).Hash -ne (Get-FileHash -LiteralPath $target).Hash){throw "Mismatch $target"}
}
if($IncludePhoto){Write-Host "Verified photo deployment to $photoDest"}
