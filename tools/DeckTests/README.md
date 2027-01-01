# Offline KSC clearance tests

From the repository root, run this in PowerShell on Windows with a .NET SDK, the .NET Framework 4.7.2 targeting pack and a KSP 1.12.5 installation containing Harmony.

```powershell
.\tools\DeckTests\Run.ps1 -KspRoot 'D:\Games\Kerbal Space Program'
```

The script also accepts KSP_ROOT as an environment variable. If BurstPQS is available in another installation, pass its full plugin path via `-BurstPqsDll`. This extra check reads assembly metadata only. No KSP process, Unity Editor, third-party binaries or running game scene is needed in the repository.

The script uses the guard files and the actual Grid.Clearance constructor. It reads the installed reference assemblies without copying or changing them. Its output goes in `.work/DeckTests` by default. The executable checks the 3 m lift at several scales, the original foundation bottom, the upper dirt surface, the stock spawn API and terrain clearance after the lift. It also simulates rigid and incomplete deck surfaces, tests 15,000 random points and validates a closed Harmony postfix against a mock job. The reported timings concern the pure CPU function only. Synthetic lengths and elevations are test inputs.

The default and selected Cape sites can use different geographic positions and offsets. [KSCSwitcher’s SetSite implementation](https://github.com/KSP-RO/KSCSwitcher/blob/5a7174f1073c5a2aab28cc5e681a264cade41852/Source/KSCSwitcher.cs#L286-L461) updates the city and decal separately. The guard reads the active city, confirms physical stock deck surfaces and invalidates measurements at changes. [BurstPQS height jobs](https://github.com/Phantomical/BurstPQS/blob/e8d3420b996d738f6efe543e79bb4f37e39cc126/src/BurstPQS/Jobs/BuildQuadJob.cs#L71-L90) complete before vertex generation. If the optional API cannot be bound the batch correction is inactive.

A separate in-game check should confirm the measurements in KSP.log and wheel contact at both ends of the runway after switching between a coastal and inland site. Existing meshes remain untouched until normal PQS streaming replaces them. Coarse terrain triangles can span a narrow deck between samples. [Sol's Earth shader settings](https://github.com/RSS-Reborn/Sol-Configs/blob/56ef7dcd1aafe7b1333b38f7df9159ebc4fb7bd1/Sol-Configs/Configs/03_Earth-System/03_Earth/Earth-Kopernicus.cfg#L474-L502) configure Mirage’s transition to independent GPU height from 1 to 1.5 km. A CPU correction cannot guarantee visual clearance at every camera distance.
