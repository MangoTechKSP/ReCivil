param([string]$Editor='E:\unity\editor\2019.4.18f1\Editor\Unity.exe')
$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
$work=Join-Path $root ('.work\distant-'+[Guid]::NewGuid().ToString('N'))
$source=Join-Path $work 'Assets\Editor'
foreach($folder in $source,"$work\Packages","$work\ProjectSettings"){
    New-Item -Path $folder -ItemType Directory -Force | Out-Null
}
Copy-Item -LiteralPath "$root\Unity\Packages\manifest.json" -Destination "$work\Packages"
Copy-Item -LiteralPath "$root\Unity\ProjectSettings\ProjectVersion.txt" -Destination "$work\ProjectSettings"
Get-ChildItem "$root\Unity\Assets\City" -Filter '*.cs' -File | Copy-Item -Destination $source
Copy-Item -LiteralPath "$root\src\BuildingRange.cs","$root\src\SurfaceExclusions.cs","$root\src\SiteUpload.cs" -Destination $source
Copy-Item -LiteralPath "$PSScriptRoot\DistantCheck.cs" -Destination $source
# The isolated editor test supplies a local coordinate frame in place of the game's planet.
$area=[IO.File]::ReadAllText("$root\src\Area.cs")
[IO.File]::WriteAllText("$source\Area.cs","using Vector3d=UnityEngine.Vector3;`n"+$area)
[IO.File]::WriteAllText("$work\data.txt","$root\GameData\ReCivil\PluginData")
$log=Join-Path $work 'distant.log'
Write-Output "Log $log"
$task=Start-Process -FilePath $Editor -ArgumentList @('-batchmode','-nographics','-quit','-projectPath',('"{0}"' -f $work),'-executeMethod','ReCivil.DistantCheck.Run','-logFile',('"{0}"' -f $log)) -WindowStyle Hidden -PassThru
$task.WaitForExit()
Get-Content -LiteralPath $log | Select-String '^DistantCheck |error CS|Exception:|Aborting'
if($task.ExitCode -ne 0 -or !(Select-String -LiteralPath $log -Pattern '^DistantCheck PASS' -Quiet)){
    throw "Check $log"
}
