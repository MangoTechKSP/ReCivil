param([string]$Editor='E:\MangoTech\unity\2019.4.18f1\Editor\Unity.exe',[string]$KspRoot='E:\SteamLibrary\steamapps\common\Kerbal Space Program')
$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
$log=Join-Path $root '.work\fleet.log'
$task=Start-Process -FilePath $Editor -WindowStyle Hidden -ArgumentList @('-batchmode','-quit','-force-d3d11','-projectPath',('"{0}\Unity"' -f $root),'-executeMethod','FleetTest.Run','-recivilKsp',('"{0}"' -f $KspRoot),'-logFile',('"{0}"' -f $log)) -PassThru
$task.WaitForExit()
Get-Content $log | Select-String 'ReCivil |error CS|Shader error|Exception:|Aborting'
if ($task.ExitCode -ne 0 -or !(Select-String -Path $log -Pattern 'ReCivil INSTANCES PASSED' -Quiet) -or !(Select-String -Path $log -Pattern 'ReCivil snow boundary' -Quiet)) { throw "Check $log" }
