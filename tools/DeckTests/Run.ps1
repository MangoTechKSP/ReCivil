param(
    [string]$KspRoot=$env:KSP_ROOT,
    [string]$ProjectRoot=(Join-Path $PSScriptRoot '..\..'),
    [string]$GuardRoot=(Join-Path $PSScriptRoot '..\..\src'),
    [string]$BurstPqsDll,
    [string]$OutputDirectory=(Join-Path $PSScriptRoot '..\..\.work\DeckTests')
)
$ErrorActionPreference='Stop'
if(!$KspRoot){throw 'Set KSP_ROOT or supply -KspRoot for a KSP 1.12.5 install with Harmony.'}
$installed=& dotnet --list-sdks
$sdk=$installed | Where-Object {$_ -match '^[0-9]+\.[0-9]+\.[0-9]+ \[.*\]$'} | Select-Object -Last 1
if(!$sdk -or $sdk -notmatch '^(\S+) \[(.*)\]$'){throw 'Install the .NET SDK to provide Roslyn.'}
$compiler=Join-Path (Join-Path $Matches[2] $Matches[1]) 'Roslyn\bincore\csc.dll'
$ksp=$KspRoot
$managed=Join-Path $ksp 'KSP_x64_Data\Managed'
$fw=Join-Path ([Environment]::GetFolderPath('ProgramFilesX86')) 'Reference Assemblies\Microsoft\Framework\.NETFramework\v4.7.2'
New-Item -ItemType Directory -Path $OutputDirectory -Force | Out-Null
$grid=Join-Path $OutputDirectory 'Grid.cs'
$exe=Join-Path $OutputDirectory 'Verify.exe'
$refs=@("$fw\mscorlib.dll","$fw\System.dll","$fw\System.Core.dll","$fw\Facades\netstandard.dll","$managed\Assembly-CSharp.dll","$managed\Assembly-CSharp-firstpass.dll","$managed\UnityEngine.dll","$ksp\GameData\000_Harmony\0Harmony.dll")
$refs+=(Get-ChildItem -Path "$managed\UnityEngine.*Module.dll").FullName
$arguments=$refs|ForEach-Object{"/reference:$_"}
$src='KscDeckMath.cs','KscDeckGuard.cs','KscDeckBurst.cs','KscDeckLift.cs' | ForEach-Object {Join-Path $GuardRoot $_}
$map=Get-Content -Raw -LiteralPath (Join-Path $ProjectRoot 'Unity\Assets\City\Map.cs')
# Exercise the complete production struct, including optional constructor fields.
$start=$map.IndexOf('public struct Clearance', [StringComparison]::Ordinal)
if($start -lt 0){throw 'Grid.Clearance declaration not found in Map.cs'}
$end=$map.IndexOf('public List<Clearance> Clearances;', $start, [StringComparison]::Ordinal)
if($end -le $start){throw 'Grid.Clearance boundary not found in Map.cs'}
"using System.Collections.Generic;using UnityEngine;namespace ReCivil{public class Grid{public const double R=6371010;"+$map.Substring($start,$end-$start)+"}}" | Set-Content -LiteralPath $grid -Encoding utf8
& dotnet $compiler /nologo /optimize+ /langversion:7.3 /nostdlib+ /target:exe "/out:$exe" $arguments $src $grid (Join-Path $PSScriptRoot 'Check.cs')
if($LASTEXITCODE -ne 0){throw 'Isolated guard compile failed'}
if(!$BurstPqsDll){$BurstPqsDll=Join-Path $ksp 'GameData\BurstPQS\Plugins\BurstPQS.dll'}
$harmony=Join-Path $ksp 'GameData\000_Harmony'
& $exe (Resolve-Path $managed).Path (Resolve-Path $harmony).Path $BurstPqsDll | Tee-Object -FilePath (Join-Path $OutputDirectory 'verify.txt')
if($LASTEXITCODE -ne 0){throw 'Guard tests failed'}
