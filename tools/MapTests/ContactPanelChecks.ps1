param([string]$Root=(Resolve-Path (Join-Path $PSScriptRoot '../..')).Path,[string]$Report)
$ErrorActionPreference="Stop"
$work=Join-Path $Root ".work/contact-tests"
New-Item -ItemType Directory -Force -Path $work|Out-Null
$compiler=Get-ChildItem "$env:ProgramFiles\dotnet\sdk\*\Roslyn\bincore\csc.dll" |
    Sort-Object -Descending LastWriteTime |Select-Object -First 1
$framework=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$refs='mscorlib','System','System.Core'|ForEach-Object {"/r:$framework\$_.dll"}
$files="Texts","ContactOptions","ContactPanel" |ForEach-Object {Join-Path $Root "src/$_.cs"}
& dotnet exec $compiler.FullName /noconfig /nologo /optimize+ /langversion:7.3 /nostdlib /define:CONTACT_PANEL_TEST @refs "/out:$work\ControlTest.exe" @files "$PSScriptRoot\ContactPanelChecks.cs"
if($LASTEXITCODE){throw "Panel test compilation failed"}
$labels=Join-Path $Root "GameData/ReCivil/PluginData"
if($Report){
    New-Item -ItemType Directory -Force -Path $Report|Out-Null
    & "$work\ControlTest.exe" $labels $Report
}else{
    & "$work\ControlTest.exe" $labels
}
if($LASTEXITCODE){throw "Panel tests failed"}
