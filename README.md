# ReCivil 1.4.0-beta.2

**Beta for Kerbal Space Program 1.12.5 and full-scale Sol Earth**

[Download the beta](https://github.com/MangoTechKSP/ReCivil/releases/tag/v1.4.0-beta.2) · [Landmark inventory](https://github.com/MangoTechKSP/ReCivil/blob/v1.4.0-beta.2/Checks/landmarks.csv) · [Model review](docs/model-review.md) · [Report an issue](https://github.com/MangoTechKSP/ReCivil/issues)

Explore real city streets and skylines, select an airport or rocket launch site and fly over terrain fitted to the local landscape. One archive contains the plugin, platform-specific asset bundles, all 734 offline vector tiles and their matching satellite-derived land-cover maps.

## Installation

1. Install [Sol Real](https://github.com/RSS-Reborn/Sol-Configs/wiki), its dependencies including Kopernicus and ModuleManager, Harmony 2 and [ReAtmo](https://github.com/MangoTechKSP/ReAtmo/releases). Follow the renderer compatibility instructions for your installation. Stock Kerbin, plain RSS and rescaled worlds are unsupported.
2. Close KSP. Back up custom placements and remove the previous ReCivil installation. Avoid duplicate scenery and road providers.
3. Download **ReCivil-Sol-1.4.0-beta.2.zip** from the beta release. Extract it into the game root and merge GameData. The plugin should be at `GameData/ReCivil/Plugins/ReCivil.dll`. GitHub source archives omit compiled files.
4. Open the skyline icon in flight or press **Alt+Y**. English is the initial language. Choose automatic language selection or one of ten translations. ReCam and BDArmory integrations are optional.

Windows, Linux and macOS use separate Unity bundles. Online imagery downloads and the native file picker require Windows. On Linux and macOS, type or paste a model path in the site editor. This beta has no in-game graphics or performance validation. Check the availability of the rest of your Sol installation on your platform and use a disposable save for experimental departures.

## What to explore

- **City** offers a detail slider that starts at 100% and a building range of 500 m to 25 km. Lower detail shortens the distance at which the renderer draws fine geometry. Performance mode also limits traffic, animals and airfields.
- **Launch sites** lists 2,763 airports with 3,779 paved runways and [18 rocket sites](docs/spaceports.md). Search across languages by name, ICAO, IATA or pad alias. Airports and rocket pads have separate search columns. Starts are off by default. An airport switch requests both ends of every runway in SPH. A pad switch controls one VAB entry. Stars only bookmark airports. Open the skyline icon in flight, the editor, the Space Center or the Tracking Station. Terrain checks can reject a site. See [departures and apron contact](docs/airports.md).
- **Nature** controls vegetation, bees and butterflies, volcanic ash, geothermal features, airfields, waterfalls and reflections. Near Starbase the tower can track a craft, park its arms or move manually. Read the [rail support procedure](docs/starbase.md) before enabling forces.
- **Position** finds named meshes, cities, airports and launch pads across languages. Use the SPH or VAB shortcut to inspect a site. Selecting a result lets you review coordinates before moving the active vessel. Confirm terrain clearance and nearby traffic first. Moving resets surface velocity.
- Streaming starts enabled. Imagery and map providers receive approximate in-game coordinates. Only explicit online place searches send text to [Photon](https://photon.komoot.io/). Disable streaming for offline play. The default cache holds 8,192 MiB. Zero means unlimited.

## Models and coverage

The catalog contains 1,334 named models. Of these, 1,128 use surveyed outlines across 47 cities, with 24 per city. Some heights and floor counts are estimated. Many buildings share facade rules. Only a subset has individually reconstructed crowns, podiums and structural details. The airport library includes 19 special terminal designs. Other terminals and most apron layouts are approximations. Coverage outside the offline atlas varies.

- Review the models for [Shanghai and Beijing](docs/china-cities.md), the [Pearl River Delta](docs/pearl-river-delta.md), [London and Paris](docs/channel-model-review.md), [US cities](docs/us-model-review.md) and [Rio de Janeiro](docs/rio-model-review.md). The [district facades](docs/district-facades.md) use projecting window bays, exterior services and layered glass. Original reference photographs stay private.
- Visit the [Great Wall](docs/great-wall.md), El Capitan and selected [Yellowstone sites](docs/geology.md). A local relief check limits the added height where the terrain already resolves a cliff. The eruption simulation schedules 13 to 18 events per Earth year with airborne ash and settling particles.
- [Impact response](docs/impact-response.md) uses contact position, energy and angle to select a damage outcome. Use the repair control to reset damage for the current flight.
- [Wildlife](docs/ecology.md) follows regional habitat and migration rules. The [wilderness system](docs/wilderness.md) fills suitable unmapped areas. ReCivil removes Parallax Continued scatter on Sol Earth at configuration load, retaining terrain and materials. Disabling vegetation in flight hides ReCivil plants. Restoring Parallax scatter requires removing the override and restarting the game.

## Build and verification

Use Unity 2019.4.18f1 with Windows, Linux and macOS build support, the .NET Framework 4.7.2 developer pack, a .NET SDK, Python 3.9+ and PowerShell 7. Supply a local KSP installation for its reference assemblies and Harmony. The build does not start KSP. Set the editor and installation paths for your machine.

```powershell
dotnet run --project tools/PlaceTests -c Release
./tools/cache-test.ps1
./tools/distant-check.ps1
./tools/unity.ps1 -Headless -Editor 'E:\unity\editor\2019.4.18f1\Editor\Unity.exe'
./tools/build.ps1 -Headless -UseCheckedBundle -KspRoot 'E:\SteamLibrary\steamapps\common\Kerbal Space Program'
python tools/verify_release.py 1.4.0-beta.2
```

Headless checks cover geometry, local physics, data and bundle construction. The graphical path omits the Headless switch and needs a D3D11 GPU. Flight placement, SPH registration, runway contacts, GPU effects and frame rates require in-game validation. See the [flight checklist](docs/flight-checks.md).

## License

Copyright © MangoTechKSP. Original code and shaders are licensed under [GNU AGPL v3.0 only](LICENSE), without warranty. Third-party data, models and libraries retain their own licenses. NetKAN metadata alone is contributed under [CC0](https://creativecommons.org/publicdomain/zero/1.0/).

## Data and credits

- The [survey inventory](https://github.com/MangoTechKSP/ReCivil/blob/v1.4.0-beta.2/Checks/buildings.csv) links each named outline to its OpenStreetMap way and records the source of the height and floor count. The extracted database, including the outline coordinates in [SurveyData.cs](https://github.com/MangoTechKSP/ReCivil/blob/v1.4.0-beta.2/Unity/Assets/City/SurveyData.cs), is available under [ODbL 1.0](https://opendatacommons.org/licenses/odbl/1-0/), © OpenStreetMap contributors. The [geology](docs/geology.md) and [Great Wall](docs/great-wall.md) notes describe the elevation sources, measurements and approximations.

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
- The optional search helper uses [CLIP](https://github.com/openai/CLIP), a [quantized model](https://huggingface.co/Xenova/clip-vit-base-patch32) and [ONNX Runtime](https://github.com/microsoft/onnxruntime). See the bundled licenses when installing that helper.

## Local release review

After verification, save the English release notes as `.work/release140.md` and run the following commands to create a local release folder. The last check uses Node.js. The guide reads the packaged runway data and opens offline without KSP. Its diagrams are for simulation only.

```powershell
python tools/stage_release.py 1.4.0-beta.2
python tools/airport_guide.py 1.4.0-beta.2
node tools/airport_guide_test.js Releases/1.4.0-beta.2/Start-here.html
```
