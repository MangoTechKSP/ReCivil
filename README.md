# ReCivil 1.4.0-beta.33

**Beta for Kerbal Space Program 1.12.5 and full-scale Sol Earth**

[Download the beta](https://github.com/MangoTechKSP/ReCivil/releases/tag/v1.4.0-beta.33) · [Landmark inventory](https://github.com/MangoTechKSP/ReCivil/blob/v1.4.0-beta.33/Checks/landmarks.csv) · [Architecture review](docs/architecture.md) · [Model review](docs/model-review.md) · [Development targets](docs/targets.md) · [Report an issue](https://github.com/MangoTechKSP/ReCivil/issues)

Explore real city streets and skylines, select an airport or rocket launch site and fly over terrain fitted to the local landscape. One archive contains the plugin, platform-specific asset bundles, all 776 offline vector tiles and their matching satellite-derived land-cover maps.

## New in Beta 33

Visible distant districts can begin loading alongside the near scenery. The default building range is 12 km. Custom values between 500 m and 25 km are retained. Satellite-derived cover guides the distant forest layer, mapped water edges get dry-side plants, and mapped parking lots get parked vehicles.

The optional **MirageFix** attachment for Windows updates the existing Mirage 0.5.1 installation. It can stream finer terrain worldwide when suitable online elevation is available. Its own source archive, credits and installation instructions are attached to the release. [Terrain and compatibility notes](docs/mirage.md#miragefix-terrain-streaming)

## Beta 32 runway contact

Runways support aircraft wheels by default when airport scenery is enabled. This also applies when upgrading from Beta 31 or earlier. To opt out, turn off **Runway collisions** in **Nature**. Taxiway and apron collisions retain their separate setting.

## Beta 31 scenery damage

BDArmory Plus nuclear explosions can damage loaded buildings, including handmade landmarks, with solid collisions off. In flight, enable **Impact damage** and **BDArmory building damage**. Large events prioritize landmark collapses and clear ground cover without scanning the whole grass grid. See [damage settings and compatibility](docs/collisions.md#bdarmory-plus).

## Beta 30 scenery and runways

The [stock KSC runway](docs/stock-ground.md) on Sol Earth is 3 m higher at every upgrade level. ReCivil airport runways check their edges, starts and extensions for terrain that loads late.

Look up from street level to see curved lamp arms and the new [seasonal tree silhouettes](docs/forest-notes.md). In gaps in aerial imagery, [forest placement](docs/forest-and-grass.md) uses mapped cover and local conditions.

In [Shanghai](docs/model-review.md#shanghai-crown-profiles), both Grand Gateway 66 towers have open, tilted rims. The observation gallery sits on the lower edge of the World Financial Center opening.

## Beta 28 flight options

[Collisions and durability](docs/collisions.md) adds six options to the flight window. They start off. Enable building or trunk collisions to make nearby objects solid, or raise impact resistance for selected groups. **Restore easy damage** resets all six choices. Runway and platform support remain separate.

[Airport ground movement](docs/taxiways.md) adds parallel taxiways and exits on 401 more runways. Lit lanes have blue edge lights and green centreline lights. Roads stay visible through airports and launch yards while local road traffic stays outside the protected areas.

## Beta 27 scenery

[Visit Helsinki](docs/helsinki.md) with 50 individual landmarks, public places and parks. Search for Helsinki or Helsingfors. Follow the illuminated porticos of Senate Square, the arched concourse at Central Station and the timber facade of Oodi. The waterfront route passes the market, pool and observation wheel on its way to the islands.

## Beta 26 scenery

Fly past [Three ITC in Shanghai](docs/xujiahui-itc.md) at dusk. Four pale curves follow each tower from the lobby to the crown. The glass between them reflects the skyline continuously. Office suites and apartments retain more of their individual lamp colours as you move away.

At ground level, [meadows](docs/forest-and-grass.md) now carry a denser layer of shorter leaves beneath taller stems. Reduce detail to trim the area of grass around the camera.

## Beta 25 scenery

Watch the [tower lighting](docs/obstruction-lights.md) at dusk in Beijing, Shanghai, Hong Kong and London. Look for the glass skin of Tokyo's Mode Gakuen Cocoon Tower, the galleries of the Kuwait Towers and the roof of Nairobi's Kenyatta International Convention Centre.

Compare the approach lights, displaced thresholds and pavement markings at [Madrid](docs/madrid-runways.md), [Taoyuan](docs/taoyuan-runways.md) and [Atlanta](docs/atlanta-runways.md). Sydney 07/25 now checks the starting wheel area when runway contact is enabled.

[Meadow wind](docs/forest-and-grass.md#wind-moving-across-a-meadow) moves across neighbouring tufts. Map view skips work on inactive runways and reuses lighting checks with Mirage. Other plugins can [preview an apron pose](docs/aircraft-integration.md#aprons-gates-and-revehicles) without changing the player's departure settings.

## Beta 24 scenery

Compare [Toronto Pearson's five runway pairs](docs/toronto-runways.md) and the [tower lights](docs/obstruction-lights.md#roof-visibility) in Hong Kong, Shanghai and Kuala Lumpur. White strobes retain short pulses at low frame rates. Orbital map views skip unnecessary airport queries with runway contact enabled, and reduced-detail forests enter view more gradually.

## Beta 23 scenery

Inspect the [roof lights](docs/obstruction-lights.md#close-views-of-generated-roofs) between flashes, look for the two sail-tip lights at Grand Gateway 66 and compare [Sydney's three runways](docs/sydney-runways.md). The [departure picker](docs/airports.md#apron-departures) now identifies the apron heading before a preview.

## Beta 22 scenery

Compare the [three Beijing Capital runways](docs/capital-runways.md) and the [Emirates Towers](docs/obstruction-lights.md#emirates-towers) on a low pass. Open and close the map at Starbase to check [scene retention](docs/flight-checks.md#map-view).

## Beta 21 scenery

Compare the four [Shanghai Pudong approaches](docs/pudong-runways.md) at dusk. Look for the red flash on Jin Mao Tower and the faster [white strobe in Manhattan](docs/obstruction-lights.md#one-world-trade-center). Airport code prefixes now keep ambiguous results unselected. Selecting a result leaves launch permissions unchanged.

## Beta 20 scenery

Pan across a skyline at dusk to check the [distant tower lights](docs/obstruction-lights.md#distant-lights). At [Schiphol](docs/schiphol-runways.md#kaagbaan), the 06 and 24 starts now align with the new threshold positions. Compare the [tree colours](docs/forest-density.md#colour-at-the-draw-limit) at the edge of the visible forest near Shanghai and Cape Canaveral.

## Beta 19 scenery

Compare the four [Incheon runways](docs/incheon-runways.md) and six [Schiphol runways](docs/schiphol-runways.md) at dusk. Try 16R at ICN for the concrete transitions and 04 at AMS for the short approach array. Revisit a damaged tower after switching detail levels to check that the [roof lights stay out](docs/obstruction-lights.md#damage-and-distance).

## Beta 16 scenery

Compare the [Singapore Changi and Paris Charles de Gaulle approaches](docs/runway-lighting.md) at dusk. The [meadow update](docs/forest-and-grass.md) spreads the grass over more ground and fits the blades more closely across slopes. The beacon on the Al Faisaliah Centre in Riyadh now sits above the mast cap.

## Beta 15 scenery

The flight window now skips automatic layout in map view and when closed. Watch the [red tower beacons](docs/obstruction-lights.md) pulse after dusk. Compare the [New York JFK and Hong Kong approaches](docs/runway-lighting.md) and the corrected wheel surface at 07C/25C. Six unsafe apron positions have been removed from the selector. The [woodland and grass update](docs/forest-and-grass.md) keeps dense growth around small clearings and trims hidden grass.

## Beta 14 scenery

Approach [Tokyo Haneda and Los Angeles](docs/runway-lighting.md) from both directions. The eight strips have individual paint, overrun areas and approach lighting. At Heathrow, a short terrain survey raises obstructed light rows beyond the runway. The [aircraft integration guide](docs/aircraft-integration.md) explains which apron and gate controls are available.

## Beta 13 scenery

[Compare the approaches](docs/runway-lighting.md) at London Heathrow, Beijing Daxing and San Francisco. The three airports have individual runway markings, directional lights and different pavement finishes. Nearby grass has more varied blade shapes and seed colours.

## Beta 12 scenery

Compare the four [San Francisco runway ends](docs/san-francisco-runways.md), inspect the [Xichang LC-2 service galleries](docs/launch-relief.md) and explore [mountain forests and grassland](docs/forest-and-grass.md). Maximum detail adds extra tufts within 10 m of the view focus. Reduce model detail or use performance mode to lower vegetation cost.

## Installation

1. Install [Sol Real](https://github.com/RSS-Reborn/Sol-Configs/wiki), its dependencies including Kopernicus and ModuleManager, Harmony 2 and [ReAtmo](https://github.com/MangoTechKSP/ReAtmo/releases). ReAtmo conflicts with the Scatterer and Environmental Visual Enhancements runtimes. Stock Kerbin, plain RSS and rescaled worlds are unsupported.
2. Close KSP. Back up custom placements and remove the previous ReCivil installation. Avoid duplicate scenery and road providers.
3. Download **ReCivil-Sol-1.4.0-beta.33.zip** from the beta release. Extract it into the game root and merge GameData. The plugin should be at `GameData/ReCivil/Plugins/ReCivil.dll`. GitHub source archives omit compiled files.
4. Open the skyline icon in flight or press **Alt+Y**. English is the initial language. Choose automatic language selection or one of ten interface languages including English. ReCam and BDArmory integrations are optional.

Windows, Linux and macOS use separate Unity bundles. Online imagery downloads and the native file picker require Windows. On Linux and macOS, type or paste a model path in the site editor. This beta has no in-game graphics or performance validation. Check the availability of the rest of your Sol installation on your platform and use a disposable save for experimental departures.

## Map view

ReCivil hides nearby scenery on entry and pauses visual district updates, dust and debris animation. A custom landing platform still follows the planet. Runway decks, optional building contacts and Starbase support retain their physics updates when enabled. In map view, contact checks reject distant districts by latitude and longitude before accessing Unity transforms. Only districts supporting live contacts or a platform need regular terrain updates. A compatible Mirage installation can reuse unchanged city-light coverage when you return. See [map checks](docs/flight-checks.md#map-view) for the test procedure and limitations.

## What to explore

Use **Launch sites** in the destination browser to open the separate airport and rocket pad lists, even when a search returns no results. On narrow flight windows, use the dedicated launch tab. The optional ReCam 1.0.14 shortcut opens the same browser when the toolbar has space. ReCivil recognizes the release build and leaves unfamiliar builds untouched.

Inspect [recessed apartment and masonry windows](docs/window-reveals.md) from an angle after dark. The new near view follows the original window openings, including wide bays and rows of uneven height.

Start with [Kennedy, Cape Canaveral, Vandenberg and Xichang](docs/launch-relief.md) or inspect the [original Starbase mount](docs/starbase.md). The launch desk shows registration warnings next to each affected selection. An enabled request can still be blocked by local terrain. The rocket and airport lists remain independent.

Compare a [light strike on clear glass](docs/glass-damage.md) with a direct hit on a stone pier or a metal frame. The cut edge, missing glass and flying shards can be inspected in daylight and after dark.

- **City** offers a detail slider that starts at 100% and a building range of 500 m to 25 km. Lower detail shortens the distance at which the renderer draws fine geometry. Performance mode also limits traffic, animals and airfields.
- **Launch sites** lists 2,766 airports with 3,782 paved runways and [18 rocket sites](docs/spaceports.md). Search across languages by name, ICAO, IATA or pad alias. Airports and rocket pads have separate search columns. Starts are off by default. An airport switch requests both ends of every runway in SPH. A pad switch controls one VAB entry. Each column has its own bookmarks. **All** clears that column’s filters. Press Enter on a search to inspect its first visible result. Open the skyline icon in flight, the editor, the Space Center or the Tracking Station. Terrain checks can reject a site. See [departures and apron contact](docs/airports.md) and [stock runway protection](docs/stock-ground.md) for KSCSwitcher and terrain limitations.
- **Approach lighting** uses the viewing angle to show red and white PAPI signals. There are individual [light profiles](docs/airports.md#precision-approach-path-indicators) for 1,547 runway ends, including paired arrays at Changi and Hong Kong. Other lighted approaches may use estimated positions.
- **Airport scenery** includes 5,382 [mapped building outlines](docs/TERMINALS.md) at 2,605 airports. At 731 of these, the atlas also contains 12,466 boarding bridge paths. Each passenger bridge may span several map segments. Individual reconstructions include [Beijing Daxing](docs/daxing.md), [Beijing Capital T3](docs/beijing-capital.md), [Changi T1 and Jewel](docs/changi.md), [Denver Jeppesen](docs/denver.md), [Heathrow T5](docs/heathrow.md), [Hong Kong T1](docs/hongkong.md) and the [San Francisco International Terminal](docs/san-francisco.md). The remaining buildings use mapped outlines where available. Missing heights, fittings and some gate positions are estimates.
- **Nature** controls vegetation, bees and butterflies, volcanic ash, geothermal features, airfields, waterfalls and reflections. Near Starbase the tower can track a craft, park its arms or move manually. Read the [rail support procedure](docs/starbase.md) before enabling forces.
- **Destinations** lists 6,047 places across buildings, cities, airports, rocket pads, migration areas and natural landmarks. Browse the full list with an empty query, or select a category to search within it. Each category remembers its page, selection and query while the window is open. To move a vessel in flight, review and confirm the coordinates. Moving resets surface velocity. Searching or selecting a location leaves launch permissions unchanged.
- Streaming starts enabled. Imagery and map providers receive approximate in-game coordinates. Only explicit online place searches send text to [Photon](https://photon.komoot.io/). Disable streaming for offline play. The default cache holds 8,192 MiB. Zero means unlimited.

## Models and coverage

Visit [Apple Park and the Steve Jobs Theater](docs/apple-park.md), the [Fifth Avenue glass cube and GM Building](docs/apple-fifth-avenue.md), [Apple Jing’an](docs/apple-jingan.md) or the [Marina Bay glass dome](docs/marina-bay.md). Compare the [Columbus Circle lobby](docs/columbus-circle.md), [ION Orchard](docs/ion-orchard.md), [Ski Dubai](docs/mall-of-the-emirates.md) and [retail landmarks in Hong Kong, Tokyo and London](docs/retail-streets.md). Use the [glass damage notes](docs/glass-damage.md) to test a local strike and the [aircraft integration guide](docs/aircraft-integration.md) to identify a live runway surface.

The catalog contains 1,420 named models. Of these, 1,128 use surveyed outlines across 47 cities, with 24 per city. Some heights and floor counts are estimated. Many buildings share facade rules. Only a subset has individually reconstructed crowns, podiums and structural details. The airport library includes individual architectural studies at [48 airports](docs/airports.md#architectural-studies). Each study describes which halls or structures it covers. Other terminals and most apron layouts are approximations. Coverage outside the offline atlas varies.

- Review the models for [Shanghai and Beijing](docs/china-cities.md), the [Pearl River Delta](docs/pearl-river-delta.md), [Tokyo, Singapore and Taipei](docs/asia-model-review.md), [London and Paris](docs/channel-model-review.md), [US cities](docs/us-model-review.md) and [Rio de Janeiro](docs/rio-model-review.md). The [district facades](docs/district-facades.md) use projecting window bays, exterior services and layered glass. Original reference photographs stay private.
- Explore [One and Two Manhattan West](docs/manhattan-west.md), [Marina Bay](docs/marina-bay.md), [Dubai](docs/dubai-towers.md) and Hong Kong’s [Bank of China Tower](docs/hong-kong.md), [Jardine House](docs/jardine-house.md), [One IFC](docs/one-ifc.md) and [Central Plaza](docs/central-plaza.md). The four bands on Central Plaza follow a six-hour light cycle.
- The site editor accepts detailed OBJ files without a fixed triangle budget. The 2 km size check applies to scaled physical dimensions. Available memory and platform index ranges still matter. Previews and saves check faces and visible bounds in the background without building a throwaway mesh. Cancel, close the panel or switch tabs to discard a pending preview or save. A cancelled file check may finish reading before another one can start.
- Visit the [Great Wall](docs/great-wall.md), El Capitan and selected [Yellowstone sites](docs/geology.md). A local relief check limits the added height where the terrain already resolves a cliff. The eruption simulation schedules 13 to 18 events per Earth year with airborne ash and settling particles.
- [Impact response](docs/impact-response.md) uses contact position, energy and angle to select a damage outcome. Use the repair control to reset damage for the current flight. With scenery damage enabled, airborne planes in Japan can also trigger damage without contact within 250 m. Yasukuni Shrine has a separate 500 m trigger.
- [Wildlife](docs/ecology.md) follows regional habitat and migration rules. The [wilderness system](docs/wilderness.md) fills suitable unmapped areas. ReCivil removes Parallax Continued scatter on Sol Earth at configuration load, retaining terrain and materials. Disabling vegetation in flight hides ReCivil plants. Restoring Parallax scatter requires removing the override and restarting the game.

## Build and verification

Use Unity 2019.4.18f1 with Windows, Linux and macOS build support, the .NET Framework 4.7.2 developer pack, a .NET SDK, Python 3.9+ and PowerShell 7. Supply a local KSP installation for its reference assemblies and Harmony. The build does not start KSP. Set the editor and installation paths for your machine.

```powershell
dotnet run --project tools/PlaceTests -c Release
./tools/cache-test.ps1
./tools/distant-check.ps1
./tools/unity.ps1 -Headless -Editor 'E:\unity\editor\2019.4.18f1\Editor\Unity.exe'
./tools/build.ps1 -Headless -UseCheckedBundle -KspRoot 'E:\SteamLibrary\steamapps\common\Kerbal Space Program'
python tools/verify_release.py 1.4.0-beta.33
```

Headless checks cover geometry, local physics, data and bundle construction. The graphical path omits the Headless switch and needs a D3D11 GPU. Flight placement, SPH registration, runway contacts, GPU effects and frame rates require in-game validation. See the [flight checklist](docs/flight-checks.md).

## License

Copyright © MangoTechKSP. Original code and shaders are licensed under [GNU AGPL v3.0 only](LICENSE), without warranty. Third-party data, models and libraries retain their own licenses. NetKAN metadata alone is contributed under [CC0](https://creativecommons.org/publicdomain/zero/1.0/).

## Data and credits

- The [survey inventory](https://github.com/MangoTechKSP/ReCivil/blob/v1.4.0-beta.33/Checks/buildings.csv) links each named outline to its OpenStreetMap way and records the source of the height and floor count. The extracted database, including the outline coordinates in [SurveyData.cs](https://github.com/MangoTechKSP/ReCivil/blob/v1.4.0-beta.33/Unity/Assets/City/SurveyData.cs), is available under [ODbL 1.0](https://opendatacommons.org/licenses/odbl/1-0/), © OpenStreetMap contributors. The [independent landmarks](docs/world-sanctuaries.md), [Neuschwanstein](docs/neuschwanstein.md) and [Kennedy VAB](docs/kennedy-vab.md) and [launch site](docs/launch-architecture.md) guides separate measured features from estimates. The [Everest](docs/everest.md), [geology](docs/geology.md) and [Great Wall](docs/great-wall.md) notes describe the elevation sources, measurements and approximations.

- Global fallback canopy percentages are averaged and quantized from [GSI Global Map PTC v1](https://www.gsi.go.jp/kankyochiri/gm_global_e.html). © Geospatial Information Authority of Japan, Chiba University and collaborating organizations. [Source and modifications](docs/Canopy-sources.txt).
- Climate classes use Beck et al. (2023), [High-resolution Köppen-Geiger maps](https://doi.org/10.1038/s41597-023-02549-6), under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). The [wilderness notes](docs/wilderness.md) describe the projected source, conversion and limitations.

- Streets, buildings, water and land use come from [OpenFreeMap](https://openfreemap.org/), [© OpenMapTiles](https://openmaptiles.org/docs/schema/) and [© OpenStreetMap contributors](https://www.openstreetmap.org/copyright). Extracted, clipped and recoded map data in the atlas is provided under [ODbL 1.0](https://opendatacommons.org/licenses/odbl/1-0/). The .rcz files contain gzip-compressed vector tiles.
- NYC Open Data provides [Building Footprints](https://data.cityofnewyork.us/City-Government/BUILDING/5zhs-2jue) and the [2015 Street Tree Census](https://data.cityofnewyork.us/Environment/2015-Street-Tree-Census-Tree-Data/uvpi-gqnh). Roof heights were converted from feet to metres. Paris uses the City of Paris [Arbres](https://opendata.paris.fr/explore/assets/les-arbres/) inventory under ODbL. Washington uses District of Columbia / DDOT [Urban Forestry Street Trees](https://catalog.data.gov/dataset/urban-forestry-street-trees) under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). Tree locations are filtered, grouped by genus, deduplicated and quantized in separate archives.
- Canopy and grass masks are clipped and resampled from Zanaga et al., [ESA WorldCover 10 m 2021 v200](https://doi.org/10.5281/zenodo.7254221), licensed under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). Seasonal imagery uses [ESA WorldCover annual composites](https://registry.opendata.aws/esa-worldcover-vito-composites/) and [Terrascope](https://terrascope.be/en/terms-use). © ESA WorldCover project 2021. Contains modified Copernicus Sentinel data (2021) processed by the ESA WorldCover consortium.
- London heights use the UK Environment Agency’s 2022 two-metre [National LIDAR Programme](https://environment.data.gov.uk/survey) data. The [DTM](https://environment.data.gov.uk/tiles/collections/survey/lidar_composite_dtm/2022/2/TQ3080) was subtracted from the [Last Return DSM](https://environment.data.gov.uk/tiles/collections/survey/lidar_composite_last_return_dsm/2022/2/TQ3080) and reprojected into local height grids. Environment Agency copyright and/or database right 2022. All rights reserved. Contains public sector information licensed under the [Open Government Licence v3.0](https://www.nationalarchives.gov.uk/doc/open-government-licence/version/3/).
- US aerial images come from [USGS](https://www.usgs.gov/faqs/what-are-terms-uselicensing-map-services-and-data-national-map). Map services and data available from U.S. Geological Survey, National Geospatial Program. European imagery uses [IGN BD ORTHO](https://www.data.gouv.fr/datasets/bd-ortho-r) under Licence Ouverte Etalab 2.0, work derived from [PNOA](https://www.ign.es/web/ign/portal/politica-datos) Máxima Actualidad under CC BY 4.0, scne.es, and © [swisstopo](https://www.swisstopo.admin.ch/en/terms-of-use-free-geodata-and-geoservices).
- Beijing infill uses Yecheng Zhang, Huimin Zhao and Ying Long’s [CMAB v2](https://doi.org/10.6084/m9.figshare.27992417.v2) from the [CMAB mirror](https://huggingface.co/datasets/DannHiroaki/China-Building-Footprints-CMAB-Mirror) under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). Coordinates were adjusted, footprints filtered and simplified, low-rise height estimates capped and data compressed.
- [Microsoft Global ML Building Footprints](https://github.com/microsoft/GlobalMLBuildingFootprints) from the November 12, 2026 index is clipped, deduplicated and stored in separate .vision layers under [CDLA Permissive 2.0](docs/CDLA-Permissive-2.0.txt). US orthophoto classifications derive from [USDA NAIP](https://planetarycomputer.microsoft.com/dataset/naip). The [Blackshark.ai interview](https://techcrunch.com/2020/08/17/meet-the-startup-that-helped-microsoft-build-the-world-of-flight-simulator/) informed footprint reconstruction. Models and textures from Microsoft Flight Simulator are not included.
- See the [airport catalog](docs/airports.md) for the public-domain OurAirports snapshot, selection rules and precision limits. The Starbase reference position is approximate. See [Liftoff Watch](https://liftoffwatch.com/rockets/starship?fleetStage=stacked).
- Geometry references include [Apple Park](https://www.apple.com/newsroom/2017/02/apple-park-opens-to-employees-in-april/), [Eiffel Tower](https://www.toureiffel.paris/en/the-monument/key-figures), the [White House](https://www.whitehousehistory.org/press-room/press-backgrounders/white-house-dimensions), the [Shanghai Tower facade](https://www.gensler.com/uploads/document/242/file/Shanghai_Tower_Facade_Design_Process_11_10_2011.pdf), [Jin Mao Tower](https://www.som.com/projects/jin-mao-tower/), the [Shanghai World Financial Center](https://www.swfc-shanghai.com/about_intro.php?l=en), [Krucku’s oak photograph](https://commons.wikimedia.org/wiki/File:Quercus_robur_-_alone_tree.jpg) and the [9/11 Memorial](https://www.911memorial.org/sites/default/files/inline-files/2023%20Backgrounder.pdf). Trees, airport structures and landmark details use authored geometry.

## Local release review

After verification, run the following commands to stage a local release with the English release notes from the Distribution folder. The last check uses Node.js. The guide reads the packaged runway data and opens offline without KSP. Its diagrams are for simulation only.

```powershell
python tools/stage_release.py 1.4.0-beta.33
python tools/airport_guide.py 1.4.0-beta.33
node tools/airport_guide_test.js Releases/Beta-12/Start-here.html
```
