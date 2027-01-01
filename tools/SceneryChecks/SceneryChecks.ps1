param([string]$Root=(Resolve-Path (Join-Path $PSScriptRoot '../..')).Path,[string]$KspRoot='E:\SteamLibrary\steamapps\common\Kerbal Space Program')
$ErrorActionPreference='Stop'
$managed=Join-Path $KspRoot 'KSP_x64_Data\Managed'
$work=Join-Path $Root '.work/scenery-tests'
New-Item -ItemType Directory -Force -Path $work|Out-Null
$framework=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$compiler=Get-ChildItem "$env:ProgramFiles\dotnet\sdk\*\Roslyn\bincore\csc.dll" |
    Sort-Object -Descending LastWriteTime | Select-Object -First 1
$refs='mscorlib','System','System.Core','System.Xml','System.Drawing','System.IO.Compression','System.IO.Compression.FileSystem','System.Net.Http'|ForEach-Object {"/r:$framework\$_.dll"}
$assemblies=Get-ChildItem -Path "$managed\Assembly-CSharp.dll","$managed\UnityEngine.dll","$managed\UnityEngine.*Module.dll","$KspRoot\GameData\000_Harmony\0Harmony.dll" -File|ForEach-Object {"/r:$($_.FullName)"}
$units=Get-ChildItem "$Root\src\*.cs","$Root\src\Places\*.cs","$Root\Unity\Assets\City\*.cs" -File|Select-Object -ExpandProperty FullName
$extra='SceneryChecks','RoadChecks','LodContacts','ActorImpactChecks','ForestChecks','ArmorySceneryChecks'|ForEach-Object { Join-Path $PSScriptRoot "$_.cs" }
$rsp=Join-Path $work 'SceneryChecks.rsp'
@($units+$extra) | ForEach-Object {'"'+$_+'"'} | Set-Content -LiteralPath $rsp -Encoding UTF8
& dotnet exec $compiler.FullName /noconfig /nologo /optimize+ /langversion:7.3 /nostdlib /main:ReCivil.SceneryChecks @refs @assemblies "/out:$work\SceneryChecks.exe" "@$rsp"
if($LASTEXITCODE){throw "Scenery test compilation failed"}
& "$work\SceneryChecks.exe" $managed "$KspRoot\GameData\000_Harmony" "$Root\GameData\ReCivil\PluginData"
if($LASTEXITCODE){throw "Scenery tests failed"}
