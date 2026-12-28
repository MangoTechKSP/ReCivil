# Verify the shader hook and ReCivil's actual worker on two offline regions.
# This project needs no KSP flight scene, credentials, or online map requests.
param(
    [Parameter(Mandatory=$true)][string]$PatchedProject,
    [string]$Unity='E:\MangoTech\unity\2019.4.18f1\Editor\Unity.exe',
    [switch]$SourceOnly
)
$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
$project=(Resolve-Path -LiteralPath $PatchedProject).Path
$source=Get-Content -Raw -LiteralPath "$project/Assets/Shaders/Utils/MirageVT.cginc"
$begin=$source.IndexOf('Texture2D _ReCivilCoverage;')
$end=$source.IndexOf('float3 MirageEmissiveShaped(')
if($begin -lt 0 -or $end -le $begin){throw 'Pass the patched Unity project, including its MirageVT.cginc source.'}
$scratch=Join-Path $root ('.work/coverage-'+[guid]::NewGuid().ToString('N'))
$assets=Join-Path $scratch 'Assets'
New-Item -ItemType Directory -Path "$assets/Editor" -Force |Out-Null
foreach($folder in @('Packages','ProjectSettings','Assets/City')){
    Copy-Item -LiteralPath "$root/Unity/$folder" -Destination "$scratch/$folder" -Recurse
}
Copy-Item -LiteralPath "$root/src/MirageLights.cs","$root/Unity/Assets/Editor/LightFootprintCheck.cs","$PSScriptRoot/MirageAudit.cs" -Destination "$assets/Editor"
Copy-Item -LiteralPath "$PSScriptRoot/MirageAudit.shader" -Destination $assets
[IO.File]::WriteAllText("$assets/NightTransmission.cginc",$source.Substring($begin,$end-$begin))
if(!$SourceOnly){
    Copy-Item -LiteralPath "$project/AssetBundles/StandaloneWindows/MirageTerrain-windows.unity3d" -Destination "$scratch/candidate.unity3d"
}
$log=Join-Path $scratch 'audit.log'
$arguments=@('-batchmode','-quit','-force-d3d11','-projectPath',('"{0}"' -f $scratch),'-executeMethod','ReCivil.Audit.Run','-logFile',('"{0}"' -f $log))
$p=Start-Process -FilePath $Unity -ArgumentList $arguments -WindowStyle Hidden -PassThru
$p.WaitForExit()
Get-Content -LiteralPath $log |Select-String 'NightAudit |Bryant park centre|error CS|Shader error|Exception:'
if($p.ExitCode -ne 0 -or !(Select-String -LiteralPath $log -Pattern '^NightAudit PASS' -Quiet)){throw "Check $log"}
Write-Output "Coverage maps (white retains Mirage, black removes emission) in $scratch"
