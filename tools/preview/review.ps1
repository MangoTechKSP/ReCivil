param([string]$KspRoot='E:\SteamLibrary\steamapps\common\Kerbal Space Program',[switch]$UseBuiltAssembly)
$ErrorActionPreference='Stop'
$root=Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$work=Join-Path $root '.work\review'
$managed=Join-Path $KspRoot 'KSP_x64_Data\Managed'
New-Item -ItemType Directory -Path $work -Force | Out-Null
if(!$UseBuiltAssembly){
    & dotnet build "$root\ReCivil.csproj" -c Release --nologo "-p:KspRoot=$KspRoot"
    if($LASTEXITCODE){throw 'Compile failed'}
}
Copy-Item -LiteralPath "$root\bin\Release\net472\ReCivil.dll" -Destination $work -Force
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize+ /define:MODEL_AUDIT /main:ModelReview /r:System.Drawing.dll "/r:$work\ReCivil.dll" "/r:$managed\UnityEngine.CoreModule.dll" "/out:$work\ModelReview.exe" "$PSScriptRoot\GeometrySheet.cs" "$PSScriptRoot\ModelReview.cs"
if($LASTEXITCODE){throw 'Review compilation failed'}
Push-Location $work
try {
    & .\ModelReview.exe $managed
    if($LASTEXITCODE){throw 'Geometry review failed'}
} finally {Pop-Location}
