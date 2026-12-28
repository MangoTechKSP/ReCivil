# Offline wilderness

1. Disable **Allow streaming**. Keep vegetation and **Fill unmapped areas with wilderness** enabled in Nature. Enable **Local wildlife** in City to see herds.
2. Open **Position → Wilderness viewpoints**. A selection fills in coordinates and a height of 180 m, with automatic descent off. Check terrain, orientation and clearance before confirming any move. A transfer resets surface velocity.
3. Watch the climate-based tile count in Nature. Zero is normal inside the mapped atlas or offshore.

| Viewing area | Look for |
| --- | --- |
| Yellowstone meadows, Colorado plains | Bison and pronghorn in clearings |
| Interior Alaska, Swedish woodland | Caribou and moose in open areas |
| Amazon rainforest, Borneo rainforest | Dense tropical stands with scattered palms |
| Mara grassland, Nara Park | Mapped habitat in the bundled atlas |
| Kalahari, Central Sahara | Sparse dry tussocks, thorn scrub and stones |
| New South Wales, Olympic Peninsula | Eucalyptus and mixed evergreen crowns |

These points are viewing suggestions. They do not guarantee nearby wildlife or safe landing ground.

## Flowering shrubs and insects

Choose **Nature → Bees and butterflies near flowering shrubs** to turn pollinators on or off. The switch starts on. Daylight, full vegetation and normal performance mode are required. Up to ten insects visit individual flower heads within 15 m at full detail. Their bodies and hinged wings share the vegetation renderer. Disabling them leaves the shrubs in place.

## Sol Earth and Parallax Continued

The bundled ModuleManager patch removes the Earth body from the scatter configuration before [Parallax Continued loads ordinary and shared scatter](https://github.com/Gameslinx/Parallax-Continued/blob/master/Mod%20Source/Parallax/ConfigLoader.cs). Terrain, materials and other planets remain intact. No compute-buffer filtering is required. Check the final ModuleManager configuration if another patch adds Earth scatter during the same pass. The in-flight vegetation switch controls ReCivil alone. Removing ReCivil and restarting restores the underlying configuration.

The loaded rock face, escarpment, hot spring and geyser have local exclusion areas. The renderer and tree contact checks share their boundaries. Hand-placed trees keep their editor placement.

## Offline canopy density

Unmapped rural districts use a 5.47 MiB tree-cover index from [Global Map PTC v1](https://www.gsi.go.jp/common/000184510.met). The observations date to 2003. Each cell summarizes nine source pixels over 90 arcseconds, about 2.8 km north to south. A percentage determines the share of clustered forest before terrain and land-use exclusions. Individual trees and woodland boundaries are procedural. The 734 local WorldCover masks have priority.

The first eligible tile loads the compressed index on a worker. Up to eight expanded 7,200-byte pages are cached. Each tile samples a three-by-three neighborhood across the date line if necessary. Water, bare land and missing observations are separate values. Missing or damaged data fall back to climate alone. See [credits and modifications](Canopy-sources.txt).

To reproduce the index, pass the original palette TIFF and an output path to [the converter](https://github.com/MangoTechKSP/ReCivil/blob/main/tools/build_canopy.py). Keep the converter's JSON diagnostics outside the game folder. The source TIFF SHA-256 is `0ba87163888562effc24fac7bc11b079f537823a8ddd4031fda69db9d491783f`.

## Coverage and cost

The atlas and local cache take priority. The climate layer can fill an unmapped rural tile when a network request fails or returns no features. Switching streaming back on reloads districts. The climate grid has 4,096 × 4,096 Web Mercator cells, each spanning four by four scenery tiles. Climate describes a broad area. It cannot identify individual trees, surveyed forest boundaries, roads, inland water or urban limits.

The terrain sampler rejects steep slopes for tree placement, sea level, ice and elevations above an estimated tree line. The catalog's settlement centers and independent sights have an approximate 12 km buffer. Airfield and tower exclusions still apply. Unmapped structures and inland lakes above sea level can conflict with vegetation.

Deterministic world-coordinate noise produces patches. Each tile considers up to 164 × 164 tree candidates, or 92 × 92 in performance mode. Mapped tiles retain their own rules. This renderer works on nearby terrain below the existing flight and latitude limits. It does not supply a planetary terrain shader or distant forest layer.

## Climate data

Beck, H. E., McVicar, T. R., Vergopolan, N., Berg, A., Lutsko, N. J., Dufour, A., Zeng, Z., Jiang, X., van Dijk, A. I. J. M., and Miralles, D. G. (2023). [High-resolution (1 km) Köppen-Geiger maps for 1901–2099 based on constrained CMIP6 projections](https://doi.org/10.1038/s41597-023-02549-6). Scientific Data 10, 724. [GloH2O V3](https://www.gloh2o.org/koppen/), [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/).

ReCivil repacks the 1991–2020 historical classification from the [dropbop/koppen Web Mercator conversion](https://github.com/dropbop/koppen) of the 0.1° raster. It encodes the projected classes as row runs. The resulting table remains under CC BY 4.0. The vegetation rules are original artistic interpretations.

Save the [source GeoTIFF](https://raw.githubusercontent.com/dropbop/koppen/main/public/data/cogs/1991-2020.tif) locally. Run the following command with Python and Pillow. The converter checks the source SHA-256. The release verifier checks the 773,068-byte output. The game never contacts a climate server.

~~~sh
python tools/climate.py /path/to/1991-2020.tif
~~~
