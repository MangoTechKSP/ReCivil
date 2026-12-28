$work=Join-Path $PSScriptRoot "..\..\.work\preview"
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize+ /r:System.Drawing.dll "/out:$work\GeometrySheet.exe" "$PSScriptRoot\GeometrySheet.cs"
if($LASTEXITCODE){throw 'Could not compile the geometry rasterizer'}
Push-Location $work
try { & .\GeometrySheet.exe; if($LASTEXITCODE){throw 'Rasterization failed'} } finally {Pop-Location}
