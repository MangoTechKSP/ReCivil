param([string]$Editor="E:\MangoTech\unity\2019.4.18f1\Editor\Unity.exe")
$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
$data=Join-Path $root 'GameData\ReCivil\PluginData'
$log=Join-Path $root '.work\canopy.log'
$validation=Join-Path $root '.work\unity.log'
if(!(Select-String -Path $validation -Pattern 'ReCivil CHECKS PASSED' -Quiet)){throw 'Run the complete tools\unity.ps1 verification first.'}
$bundle=Get-Item -LiteralPath "$data\recivil.bundle"
$changed=Get-ChildItem -LiteralPath "$root\Unity\Assets" -Recurse -File |
    Where-Object { $_.Extension -in '.cs','.shader','.compute','.cginc','.png' -and $_.LastWriteTimeUtc -gt $bundle.LastWriteTimeUtc -and
        $_.Name -notin 'LeafBaker.cs','Foliage.cs','Foliage.shader','Twigs.png','CityBuild.cs','PreviewGround.shader','SkyCheck.cs' }
$map=Get-ChildItem -LiteralPath $data -Recurse -File |
    Where-Object { $_.Extension -in '.wc','.vision','.ort','.rcz','.pts','.lanes','.agl' -and $_.LastWriteTimeUtc -gt $bundle.LastWriteTimeUtc }
if($changed -or $map){throw 'Non-foliage updates require tools\unity.ps1'}
$task=Start-Process -FilePath $Editor -WindowStyle Hidden -ArgumentList @('-batchmode','-quit','-force-d3d11','-projectPath',('"{0}\Unity"' -f $root),'-executeMethod','CityBuild.RecheckCanopy','-logFile',('"{0}"' -f $log)) -PassThru
$task.WaitForExit()
Get-Content $log |Select-String 'ReCivil |error CS|Shader error|Exception:|Aborting'
if ($task.ExitCode -ne 0 -or !(Select-String -Path $log -Pattern 'ReCivil CANOPY PASSED' -Quiet)){throw "Check $log"}
