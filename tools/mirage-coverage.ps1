<#
.SYNOPSIS
    Build a local Windows Mirage shader bundle with ReCivil night-light coverage.
.DESCRIPTION
    Supply a Mirage source tree containing Unity/Assets, Unity/Packages and
    Unity/ProjectSettings. Tested against Mirage-eox-tls, Unity 2019.4.18f1.
    Copies only those directories into a new scratch project, patches shared
    terrain and scaled emissions, and runs Mirage's BuildWindows entry point.
    Graphics APIs are inherited from the supplied Unity project. The local
    Mirage-eox-tls checkout specifies D3D11 only for Windows. The original
    installed bundle also supports Vulkan, which this checkout will omit.
    Verify that KSP uses Direct3D 11 before using a D3D11-only bundle.
    No KSP installation, upstream file or published asset is changed.
    The scratch copy and build outputs contain upstream material. Keep these
    local. This script does not download or package Mirage for redistribution.
.PARAMETER UpstreamRoot
    Local Mirage source directory containing the Unity subdirectory.
.PARAMETER WorkDir
    New project path, defaulting to a unique folder below ReCivil/.work.
.PARAMETER Unity
    Unity 2019.4.18f1 Windows editor executable. Defaults to UNITY_PATH or
    the standard Unity Hub installation path.
.PARAMETER PatchOnly
    Prepare the patched project without starting the editor.
.EXAMPLE
    ./tools/mirage-coverage.ps1 -UpstreamRoot ../Mirage-eox-tls -Unity 'D:\Unity\2019.4.18f1\Editor\Unity.exe'
.NOTES
    Body-local axes are +Y north, +X at 0 degrees and +Z at 90 degrees east.
    Supply a linear R8 texture with south at v=0. R=1 removes night emission.
    _ReCivilCentre.xyz holds the unit direction and w=0 disables the mask.
    _ReCivilEast.xyz and _ReCivilNorth.xyz are tangent unit vectors multiplied
    by body radius / texture width in metres. Neither vector has a translation.
    PQS forward, deferred MRT, Parallax and scaled rendering all use the same
    attenuation after emissive shaping. Daytime and always-on layers bypass it.
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][string]$UpstreamRoot,
    [string]$WorkDir=(Join-Path $PSScriptRoot ("../.work/mirage-" + [Guid]::NewGuid().ToString("N"))),
    [string]$Unity=$(if ($env:UNITY_PATH) { $env:UNITY_PATH } else { 'C:\Program Files\Unity\Hub\Editor\2019.4.18f1\Editor\Unity.exe' }),
    [switch]$PatchOnly
)
$ErrorActionPreference='Stop'
$source=(Resolve-Path -LiteralPath (Join-Path $UpstreamRoot 'Unity')).ProviderPath
if(-not $PatchOnly -and -not (Test-Path -LiteralPath $Unity -PathType Leaf)){
    throw "Unity 2019.4.18f1 not found at $Unity. Pass -Unity with the editor executable."
}
if(-not (Select-String -LiteralPath "$source/ProjectSettings/ProjectVersion.txt" -Pattern '^m_EditorVersion: 2019\.4\.18f1$' -Quiet)){
    throw "Expected Unity 2019.4.18f1 project at $source."
}
if(Test-Path -LiteralPath $WorkDir){throw "Choose a fresh -WorkDir. Already exists: $WorkDir"}
$target=$ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($WorkDir)
if($target.StartsWith($source+'\',[StringComparison]::OrdinalIgnoreCase)){
    throw 'Choose a scratch path outside the upstream Unity project.'
}
$base=(New-Item -ItemType Directory -Path $target).FullName
foreach($part in @('Assets','Packages','ProjectSettings')){
    Copy-Item -LiteralPath "$source/$part" -Destination $base -Recurse
}

$vt="$base/Assets/Shaders/Utils/MirageVT.cginc"
$fragment="$base/Assets/Shaders/Terrain/MiragePQSPass.cginc"
$scaled="$base/Assets/Shaders/Scaled/MirageScaledVT.cginc"
$ed="$base/Assets/Editor/MirageBuildBundles.cs"
$shader=@'
// ReCivil local coverage. Shared sampler keeps the existing DX11 sampler count.
// Masking after emissive detail shaping prevents its nonlinear cap from restoring city light.
Texture2D _ReCivilCoverage;
float4 _ReCivilCentre;
float4 _ReCivilEast;
float4 _ReCivilNorth;
float ReCivilNightTransmission(float3 dir)
{
    [branch]
    if (_ReCivilCentre.w > 0.5 && _EmissiveLightMode < -0.5 && dot(dir, _ReCivilCentre.xyz) > 0.99)
    {
        float3 diff = dir - _ReCivilCentre.xyz;
        float2 uv = 0.5 + float2(dot(diff, _ReCivilEast.xyz), dot(diff, _ReCivilNorth.xyz));
        [branch]
        if (all(uv >= 0.0) && all(uv <= 1.0))
            return 1.0 - saturate(_ReCivilCoverage.SampleLevel(sampler_linear_clamp, uv, 0).r);
    }
    return 1.0;
}

'@
function Edit-MirageCopy([string]$file,[string]$before,[string]$after){
    $s=[IO.File]::ReadAllText($file)
    if($s.IndexOf($before)-lt 0 -or $s.IndexOf($before)-ne $s.LastIndexOf($before)){throw "Unexpected source in $file for $before"}
    [IO.File]::WriteAllText($file,$s.Replace($before,$after))
}
Edit-MirageCopy $ed '"../AssetBundles"' '"AssetBundles"'
Edit-MirageCopy $vt 'float3 MirageEmissiveShaped(float2 faceUV' ($shader+"`nfloat3 MirageEmissiveShaped(float3 bodyDir, float2 faceUV")
Edit-MirageCopy $vt 'float3 MirageEmissiveVT(float2 faceUV' 'float3 MirageEmissiveVT(float3 bodyDir, float2 faceUV'
Edit-MirageCopy $vt 'MirageEmissiveShaped(faceUV,' 'MirageEmissiveShaped(bodyDir, faceUV,'
$s=[IO.File]::ReadAllText($vt)
$idx=$s.IndexOf('return emissive;',$s.IndexOf('float3 MirageEmissiveShaped('))
if($idx -lt 0 -or $idx -gt $s.IndexOf("float3 MirageEmissiveVT(")){throw "Missing emissive return"}
[IO.File]::WriteAllText($vt,$s.Insert($idx+'return emissive'.Length,' * ReCivilNightTransmission(bodyDir)'))
Edit-MirageCopy $fragment 'MirageEmissiveVT(faceUV,' 'MirageEmissiveVT(bodyDir, faceUV,'
Edit-MirageCopy $scaled 'MirageEmissiveShaped(cuv,' 'MirageEmissiveShaped(dir, cuv,'

Write-Output "Prepared patched project: $base"
if($PatchOnly){return}

$log="$base/mirage-recivil.log"
$arguments=@('-batchmode','-quit','-nographics','-projectPath',"`"$base`"",'-buildTarget','Win','-executeMethod','Mirage.Editor.MirageBuildBundles.BuildWindows','-logFile',"`"$log`"")
$p=Start-Process -FilePath $unity -ArgumentList $arguments -WindowStyle Hidden -PassThru
Write-Output "Building PID $($p.Id) at $(Get-Date -Format T)"
$p.WaitForExit()
$bundle="$base/AssetBundles/StandaloneWindows/MirageTerrain-windows.unity3d"
if($p.ExitCode -ne 0 -or -not (Test-Path -LiteralPath $log) -or
   -not (Test-Path -LiteralPath $bundle -PathType Leaf) -or
   (Select-String -LiteralPath $log -Pattern '^Shader error in|Bundle build failed|error CS\d+' -Quiet) -or
   -not (Select-String -LiteralPath $log -Pattern '^Built Mirage shader bundles' -Quiet)){
    throw "Mirage shader build failed. Inspect $log"
}
Write-Output "Built Windows bundle: $bundle"
