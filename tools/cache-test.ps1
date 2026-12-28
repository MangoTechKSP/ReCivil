param([string]$KspRoot='E:\SteamLibrary\steamapps\common\Kerbal Space Program')
$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
$work=Join-Path $root '.work\cache-tests'
New-Item -Path $work -ItemType Directory -Force | Out-Null
$managed=Join-Path $KspRoot 'KSP_x64_Data\Managed'
$project=Join-Path $work 'CacheTest.csproj'
# The standalone test has no flight add-on to initialise the UI language.
$entry=Join-Path $work 'CacheTest.zh.cs'
$code=Get-Content -LiteralPath "$PSScriptRoot\CacheTest.cs" -Raw -Encoding utf8
$init='ReCivil.Texts.Load(Path.GetDirectoryName(Path.GetDirectoryName(args[1])),"zh-cn");'
$code.Replace('root=args[0];',$init+'root=args[0];') | Set-Content -LiteralPath $entry -Encoding utf8
@"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net472</TargetFramework>
    <LangVersion>7.3</LangVersion>
    <EnableDefaultCompileItems>false</EnableDefaultCompileItems>
    <NuGetAudit>false</NuGetAudit>
  </PropertyGroup>
  <ItemGroup>
    <Compile Include="$root\src\Source.cs;$root\src\Satellite.cs;$root\src\OrthoCodec.cs;$root\src\TileCache.cs;$root\src\Texts.cs;$root\Unity\Assets\City\*.cs;$entry" />
    <Reference Include="$managed\UnityEngine.*Module.dll;$managed\UnityEngine.dll" />
  </ItemGroup>
</Project>
"@ | Set-Content -LiteralPath $project -Encoding utf8
& dotnet build $project -c Release --nologo
if($LASTEXITCODE){throw 'Cache test compilation failed'}
$dir=Join-Path $work ([Guid]::NewGuid().ToString('N'))
& "$work\bin\Release\net472\CacheTest.exe" $dir "$root\GameData\ReCivil\PluginData\Atlas\4824-6157.rcz" | Tee-Object -FilePath "$work\results.txt"
if($LASTEXITCODE){throw 'Cache tests failed'}
