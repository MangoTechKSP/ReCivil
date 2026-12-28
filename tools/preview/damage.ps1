param([string]$KspRoot='E:\SteamLibrary\steamapps\common\Kerbal Space Program',[switch]$UseBuiltAssembly,[string[]]$Sites)
$ErrorActionPreference='Stop'
$root=Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$work=Join-Path $root '.work\damage'
$managed=Join-Path $KspRoot 'KSP_x64_Data\Managed'
New-Item -ItemType Directory -Path $work -Force | Out-Null
if(!$UseBuiltAssembly){
    & dotnet build "$root\ReCivil.csproj" -c Release --nologo "-p:KspRoot=$KspRoot"
    if($LASTEXITCODE){throw 'Compile failed'}
}
Copy-Item -LiteralPath "$root\bin\Release\net472\ReCivil.dll" -Destination $work -Force
$framework=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$compiler=Get-ChildItem "$env:ProgramFiles\dotnet\sdk\*\Roslyn\bincore\csc.dll" |
    Sort-Object -Descending LastWriteTime | Select-Object -First 1
$refs='mscorlib','System','System.Core' | ForEach-Object { "/r:$framework\$_.dll" }
& dotnet exec $compiler.FullName /noconfig /nologo /optimize+ /langversion:7.3 /nostdlib @refs "/r:$work\ReCivil.dll" "/r:$managed\UnityEngine.CoreModule.dll" "/out:$work\DamageReview.exe" "$PSScriptRoot\DamageReview.cs" "$PSScriptRoot\DenseModelReview.cs" "$PSScriptRoot\FacilityReview.cs" "$root\Unity\Assets\Editor\DamageChecks.cs"
if($LASTEXITCODE){throw 'Damage review compilation failed'}
& "$work\DamageReview.exe" $managed "$root\GameData\ReCivil\PluginData" @Sites
if($LASTEXITCODE){throw 'Damage review failed'}
