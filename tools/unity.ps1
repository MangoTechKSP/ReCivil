param([string]$Editor="E:\unity\editor\2019.4.18f1\Editor\Unity.exe",[switch]$ReleaseChecks,[switch]$Headless)
$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
$log=Join-Path $root '.work\unity.log'
New-Item -Path (Split-Path $log) -ItemType Directory -Force | Out-Null
$graphics=if($Headless){'-nographics'}else{'-force-d3d11'}
$expected=if($Headless){'ReCivil HEADLESS CHECKS PASSED'}else{'ReCivil CHECKS PASSED'}
$method=if($Headless){'CityBuild.Headless'}elseif($ReleaseChecks){'CityBuild.ReleaseChecks'}else{'CityBuild.Run'}
$task=Start-Process -FilePath $Editor -WindowStyle Hidden -ArgumentList @('-batchmode','-quit',$graphics,'-projectPath',('"{0}\Unity"' -f $root),'-executeMethod',$method,'-logFile',('"{0}"' -f $log)) -PassThru
$task.WaitForExit()
Get-Content $log | Select-String 'ReCivil |error CS|Shader error|Exception:|Aborting'
if ($task.ExitCode -ne 0 -or !(Select-String -Path $log -Pattern $expected -Quiet)) { throw "Check $log" }
