param([string]$Editor='E:\unity\editor\2019.4.18f1\Editor\Unity.exe')
$ErrorActionPreference='Stop'
$root=Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$work=Join-Path $root '.work\preview'
$project=Join-Path $work ('unity-'+[guid]::NewGuid().ToString('N'))
$source=Join-Path $project 'Assets\Editor'
foreach($folder in $source,"$project\Packages","$project\ProjectSettings"){
    New-Item -Path $folder -ItemType Directory -Force | Out-Null
}
Copy-Item -LiteralPath "$root\Unity\Packages\manifest.json" -Destination "$project\Packages"
Copy-Item -LiteralPath "$root\Unity\ProjectSettings\ProjectVersion.txt" -Destination "$project\ProjectSettings"
Get-ChildItem "$root\Unity\Assets\City" -Filter '*.cs' -File | Copy-Item -Destination $source
Copy-Item -LiteralPath "$PSScriptRoot\GeometryExport.cs" -Destination $source
$log=Join-Path $work 'preview.log'
$task=Start-Process -FilePath $Editor -ArgumentList @('-batchmode','-nographics','-quit','-projectPath',('"{0}"' -f $project),'-executeMethod','ReCivil.GeometryExport.Run','-logFile',('"{0}"' -f $log)) -WindowStyle Hidden -PassThru
$task.WaitForExit()
Get-Content -LiteralPath $log | Select-String '^GeometryExport |error CS|Exception:|Aborting'
if($task.ExitCode -ne 0 -or !(Select-String -LiteralPath $log -Pattern '^GeometryExport PASS' -Quiet)){
    throw "Check $log"
}
& "$PSScriptRoot\sheet.ps1"
