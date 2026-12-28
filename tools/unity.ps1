param([string]$Editor="E:\MangoTech\unity\2019.4.18f1\Editor\Unity.exe",[switch]$ReleaseChecks)
$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
$log=Join-Path $root '.work\unity.log'
New-Item -Path (Split-Path $log) -ItemType Directory -Force | Out-Null
$method=if($ReleaseChecks){'CityBuild.ReleaseChecks'}else{'CityBuild.Run'}
$task=Start-Process -FilePath $Editor -WindowStyle Hidden -ArgumentList @('-batchmode','-quit','-force-d3d11','-projectPath',('"{0}\Unity"' -f $root),'-executeMethod',$method,'-logFile',('"{0}"' -f $log)) -PassThru
$task.WaitForExit()
Get-Content $log | Select-String 'ReCity |error CS|Shader error|Exception:|Aborting'
if ($task.ExitCode -ne 0 -or !(Select-String -Path $log -Pattern 'ReCity CHECKS PASSED' -Quiet)) { throw "Check $log" }
