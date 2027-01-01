# Stock runway and launch pad clearance

ReCivil surveys the active Space Center on full-scale Sol Earth. It clears generated roads and traffic, trees, ground cover and planted beds from the stock runway and pad. This protection also applies when optional airport scenery is hidden.

## When the Space Center moves

ReCivil uses the live PQSCity position, including sites set by KSCSwitcher. When the position or measured extents change, the scene rebuilds its local tiles. Each line of a route is clipped against the two oriented deck rectangles with an allowance for road width and vehicle overhang. Independent tests also reject nearby tree crowns, including those rooted in adjacent tiles. A conservative 2,550 m radius applies until both rectangles can be identified. This can remove normal scenery inside the circle.

The measurements are invalidated after a site change, a scene transition, an upgrade, damage or a repair. Look for `[ReCivil] Measured KSC` in the log. A zero dimension indicates an unresolved deck. A validated individual deck can still protect its own terrain while the horizontal exclusion uses the fallback.

The height guard operates only on new terrain samples. It does not move a facility, edit a craft, change a spawn point or write into the terrain files. It uses the ordinary height callback or the optional BurstPQS batch path. Both paths use the same immutable measurement snapshot. ReCivil discards stale batch results after a location change.

## Implementation and evidence

### Site selection and datum

[KSCSwitcher loader](https://github.com/KSP-RO/KSCSwitcher/blob/5a7174f1073c5a2aab28cc5e681a264cade41852/Source/KSCLoader.cs#L25-L74) can apply a saved site or default during initialisation. [The live city lookup](https://github.com/KSP-RO/KSCSwitcher/blob/5a7174f1073c5a2aab28cc5e681a264cade41852/Source/KSCSwitcher.cs#L245-L269) prefers the KSC child of the home PQS. [SetSite](https://github.com/KSP-RO/KSCSwitcher/blob/5a7174f1073c5a2aab28cc5e681a264cade41852/Source/KSCSwitcher.cs#L286-L461) can change radial position, surface-relative flags, radius offset and heading. It sets up the city, moves the SpaceCenter transform, calls SpaceCenter.Start, applies a separate decal if one exists, calls SpaceCenter.Start again, then writes the last site. The tracking station calls this overload directly. [SetSiteAndResetCamera](https://github.com/KSP-RO/KSCSwitcher/blob/5a7174f1073c5a2aab28cc5e681a264cade41852/Source/KSCSwitcher.cs#L272-L284) wraps the same method for other paths. Reinvoking SetSite for a refresh would also multiply LOD ranges. The method does not rebuild the PQS.

[Sol's base Earth definition](https://github.com/RSS-Reborn/Sol-Configs/blob/56ef7dcd1aafe7b1333b38f7df9159ebc4fb7bd1/Sol-Configs/Configs/03_Earth-System/03_Earth/Earth-Kopernicus.cfg#L721-L736) places the centre at 28.5233993, -80.6531998 with a radius offset of +53 m. Its separate decal longitude is +90°. [The Cape selection](https://github.com/RSS-Reborn/Sol-Configs/blob/56ef7dcd1aafe7b1333b38f7df9159ebc4fb7bd1/Sol-Configs/Configs/03_Earth-System/03_Earth/Earth-Launchsites.cfg#L736-L759) places the city at 28.5320733, -80.66050991 with a -12 m radius offset, while the decal latitude is +90° and its radius is specified twice. Other cities also use offsets unrelated to the physical deck top. The source data is sufficient to explain why using a fixed Cape altitude or a MapDecal centre can damage unrelated terrain.

Stock KSP 1.12.5 API checks were made against the local Assembly-CSharp. The methods PSystemSetup.GetSpaceCenterFacility, SpaceCenterFacility.facilityTransform and SpawnPoint.spawnTransformURL identify the stock hierarchy. The code resolves a fresh transform from the path. The cached spawn latitude and altitude can outlive a site change. PQSCity.Orientate can set a radius offset directly or call the internal GetSurfaceHeight overload with overrideQuadBuildCheck enabled. The guard excludes those layout queries.

### Measured height and footprint

The KSC must be active and close to the floating origin. Body, live PQSCity and SpaceCenter position must agree. Only enabled, non-trigger, non-rigidbody mesh or box colliders in the matching stock runway or launch pad hierarchy participate. Probes call each candidate collider's own Raycast. Terrain hiding the deck cannot win a global first-hit test. Nearby vehicles, unrelated facilities and PQS terrain are outside the probe set.

The runway probe finds the long axis by testing both horizontal spawn axes. It walks to the two ends, bisects each last confirmed edge and checks five cross sections for a consistent width, centre and elevation. The pad uses an eight-point ring, paired shoulder measurements and four supported corners. An open centre trench is permitted. A chamfer can lead to a smaller inscribed rectangle. No game was run here. Widths and lengths printed by tests are synthetic fixture values and must never be treated as surveyed KSC dimensions.

For a radial terrain direction d and deck normal u, the deck intersection radius is the measured tangent-plane height divided by dot(d,u). A flat Earth-height constant would miss about 0.49 m of tangent correction at 2.5 km. The candidate leaves a nominal 0.72 m gap, fades the correction within the last 2 m inside the measured edge, never raises terrain and rejects cuts reaching 6 m. These conservative limits are policy choices for this candidate. Samples outside both rectangles retain their original values. The measurements assume nearly level hard standing.

### Why no ordinary extra PQSMod

[BurstPQS adapter discovery](https://github.com/Phantomical/BurstPQS/blob/e8d3420b996d738f6efe543e79bb4f37e39cc126/src/BurstPQS/BatchPQS.cs#L1538-L1600) falls back to the ordinary PQS path for an unsupported mod, which could disable the accelerated path for the entire planet. The candidate uses the existing final height stage instead. [BuildQuadJob](https://github.com/Phantomical/BurstPQS/blob/e8d3420b996d738f6efe543e79bb4f37e39cc126/src/BurstPQS/Jobs/BuildQuadJob.cs#L71-L90) runs [BuildHeights](https://github.com/Phantomical/BurstPQS/blob/e8d3420b996d738f6efe543e79bb4f37e39cc126/src/BurstPQS/BatchPQSJobSet.cs#L79-L83) before preparing the vertex data. The [public direction and height spans](https://github.com/Phantomical/BurstPQS/blob/e8d3420b996d738f6efe543e79bb4f37e39cc126/src/BurstPQS/BatchPQSData.cs#L22-L109) allow typed by-reference access. If the API is absent or changes, the optional path remains inactive. A scalar Harmony postfix on PQS.Mod_OnVertexBuildHeight covers ordinary stock builds and scalar surface queries. The code skips map generation and layout queries.

### Mirage caveats

These limits refer to the inspected Mirage build. `PQSMod_MirageTerrain.cs` adds offset and scaled archive heights to scalar samples. `BatchPQSMod_MirageTerrain.cs` supplies a separate batch job. [Sol Earth's height settings](https://github.com/RSS-Reborn/Sol-Configs/blob/56ef7dcd1aafe7b1333b38f7df9159ebc4fb7bd1/Sol-Configs/Configs/03_Earth-System/03_Earth/Earth-Kopernicus.cfg#L474-L502) configure a 21,000 m range with a -12,000 m offset. [Terrain mod order](https://github.com/RSS-Reborn/Sol-Configs/blob/56ef7dcd1aafe7b1333b38f7df9159ebc4fb7bd1/Sol-Configs/Configs/03_Earth-System/03_Earth/Earth-Kopernicus.cfg#L534-L588) puts MirageTerrain at 20 and coast smoothing at 105.

`MirageVT.cginc` blends the CPU position toward an absolute virtual-texture radius between 1,000 m and 1,500 m from the camera with those Sol settings. `MiragePQSPass.cginc` then adds tiled material displacement, including in the near field. The CPU guard cannot guarantee visual clearance at all camera distances. A separate renderer integration would have to apply the same local deck mask after both displacements in normal and shadow passes. Changing global displacement or near-field distances would affect terrain elsewhere. This candidate makes no such changes.

`SubdivisionQuad.cs` describes the subdivision mesh snapshot and why accessing the original mesh outside the build phase is unsafe. The inspected Sol configuration comments out MirageSubdivision, but the guard works independently of that option.

## Limitations and verification

The stock PQ.Build and PQS.BuildQuad methods both skip an already-built quad. QueueForNormalUpdate does not regenerate terrain height. RebuildSphere resets an entire sphere. Existing geometry, including a queued job already past the height stage, can therefore persist until normal streaming or scene recreation. This avoids a launch-time global rebuild. A first survey can also occur after the visible quads have already been generated. Scalar height queries may temporarily differ from that old mesh. Very coarse triangles can span a narrow deck without any vertex inside it, in which case the guard deliberately leaves them alone. Sparse or unfamiliar colliders, large datum conflicts and unsupported batch versions can also leave burial unresolved.

Run the [offline deck tests](https://github.com/MangoTechKSP/ReCivil/tree/v1.4.0-beta.28/tools/DeckTests) to reproduce the synthetic collider and height checks. The distribution build also runs the horizontal clearance and planting harness. These checks do not measure gameplay frame times, inspect rendered terrain or load a saved game.

For in-game verification, compare newly streamed terrain at the default Cape, at a high inland site and after switching back. Check the measured dimensions, runway wheel contact, clearance at both thresholds and the 1,000–1,500 m camera blend. Repeat after upgrades and repairs. Inspect the former site for stale exclusions.
