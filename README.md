# ReCivil 1.3.9

Real-world cities, airfields and wildlife for **Kerbal Space Program 1.12.5 on full-scale Sol Earth**. ReCivil continues [ReCity 1.2.3](https://github.com/MangoTechKSP/ReCity/tree/129a5f44475ca62fb675e8dec918310ab6ded50a).

[Download](https://github.com/MangoTechKSP/ReCivil/releases/latest) · [City packs](docs/city-packs.md) · [Landmark inventory](https://github.com/MangoTechKSP/ReCivil/blob/v1.3.9/Checks/landmarks.csv) · [Report an issue](https://github.com/MangoTechKSP/ReCivil/issues)

![Four landmark details and four airport roof designs](https://raw.githubusercontent.com/MangoTechKSP/ReCivil/v1.3.0/Checks/ReCivil-Geometry.png)

The full atlas covers 734 map tiles with 190 individually modeled landmarks, nine waterfalls and 2,031 searchable destinations. The flight panel also indexes 2,763 airports with 3,779 paved runways. Coverage is regional. The review sheets show CPU renders of the near meshes with vertex colors. In-game lighting, textures and terrain are omitted.

## Installation

1. Use Windows x64, Direct3D 11, a working full-scale [Sol Real](https://github.com/RSS-Reborn/Sol-Configs/wiki) installation, Kopernicus, Harmony 2 and [ReAtmo](https://github.com/MangoTechKSP/ReAtmo/releases). Follow ReAtmo’s compatibility instructions. Do not combine its renderer with EVE or Scatterer. Stock Kerbin, plain RSS and rescaled worlds are unsupported.
2. Close KSP. Back up any custom placements, then remove the old ReCity installation before installing ReCivil. Avoid overlapping static scenery or duplicate road providers. The two plugins should never be loaded together.
3. Extract **ReCivil-Sol-1.3.9.zip** into the game root, merging GameData. For a smaller installation, use **ReCivil-Core** and matching [regional packs](docs/city-packs.md) instead. GitHub source archives do not contain the compiled plugin.
4. In flight, open the skyline icon or press **Alt+Y**. English is the initial language. Use the language button for automatic KSP selection or one of ten languages. ReCam and BDArmory integrations are optional. Parallax Continued is optional for the local vegetation renderer. Other components of a Sol installation may still require it.

## Changes in 1.3.9

- At 2,660 airports you can enable [taxiway and apron contact](docs/airports.md). Each terminal has a parallel taxiway, two runway exits and an apron. Both contact switches start off.
- A new apron departure points a small aircraft toward the taxiway. Select it in flight or save it for the SPH. Ground clearance checks can prevent registration. Use a disposable save for experimental launches.
- The offline atlas includes apron headings, positions and ground layouts. These are simulated layouts based on the runway coordinates.

## Changes in 1.3.8

- Taipei 101 gains stepped facade bands and medallions. The Space Needle has curved legs and a ribbed observation deck. Marina Bay Sands has linked hotel towers, a cantilevered terrace and a rooftop pool.
- Four more [terminal designs](docs/airports.md) bring the collection to 19. Look for Madrid’s colored forks, Doha’s rolling roof, Bangkok’s membrane arches and the suspended canopy at Washington Dulles.
- [Woodland](docs/forest-notes.md) adds bark strips, palm ribs, willow leaves, paired maple seeds and branching mangrove roots. High-detail [collapses](docs/damage.md) now leave a layer of rubble that softens later impacts.
- Migrating herd members now travel together along the shortest safe route in their group. Nearby structural impacts can interrupt feeding and trigger flight across tile boundaries.

![Towers, airport architecture and trees](https://raw.githubusercontent.com/MangoTechKSP/ReCivil/v1.3.8/Checks/ReCivil-Canopies.png)

## Changes in 1.3.7

- The [airport catalog](docs/airports.md) now records 1,243 displaced landing thresholds on 904 runways. The markings, green lights, approach arrays and initial aircraft positions follow each end independently. Check London Heathrow 09L and New York JFK 31L.
- All 680 concrete runways have a lighter pavement color. Close views add panel joints and displacement arrows. The runway contact surface still spans the full pavement.

## Changes in 1.3.6

- The Starbase tower now offers [experimental rail support](docs/starbase.md). Arm the visual catch and explicitly enable rail forces at 1×. A successful approach can transfer weight to the closed arms. Use the one-metre controls to raise or lower the carriage under load.
- Rail support starts off and resets on release. It changes vessel motion and does not save with a craft. Restore thrust before release, switching vessels or time warp. Use a disposable save. The force model has passed numerical checks and still needs in-game testing.

## Changes in 1.3.5

- Near gates at eligible terminals now include a parked twin-engine jet with a boarding bridge. Four red and white lights at each equipped runway end give a visual approach cue. See [airfield details](docs/airports.md).
- High-detail [residential streets](docs/street-detail.md) add fire escapes, balcony rails, awnings and rooftop solar racks. Distant tiles omit all four.
- Explore the revised tracery, bell towers and chapels at Notre-Dame and the portico and side elevations of the Paris Pantheon.
- [Wildlife models](docs/ecology.md) have more distinct coats, horns and facial details. Zebra stripes follow the shape of the moving body.

![Paris landmarks, street details, parked aircraft and wildlife](https://raw.githubusercontent.com/MangoTechKSP/ReCivil/v1.3.5/Checks/ReCivil-Details.png)

## Changes in 1.3.4

- [Offline wilderness](docs/wilderness.md) fills gaps outside installed and cached maps with climate-based forests, open meadows, desert scrub and alpine stones. The switch is on by default and only operates when streaming is off.
- Choose from twelve **Wilderness viewpoints** in Position. Selecting a viewpoint sets a height of 180 m and leaves the transfer for you to confirm.
- Open feeding routes can extend up to 480 m on climate-based tiles. Returning to a district restores the migration phase from universal time. Performance mode limits routes to 180 m and reduces the tree candidate grid.

## Changes in 1.3.3

- Six new architectural studies bring the named [airport collection](docs/airports.md) to 15. Conflicting terminal sites now try the other side of the runway. Favorites can remember an individual SPH runway and direction.
- Starbase offers an experimental ground launch point 65 m east of the mount. The tower reports a two-second drift estimate and tracks a user-defined vertical offset to the catch pins. See [tower controls](docs/starbase.md).
- Bison, moose and gemsbok join the herd system. Group members can alert nearby companions. Five [regional tree forms](docs/forest-notes.md) add willows, eucalyptus, Japanese maples, western red cedars and mangroves.
- Wind affects falling debris, with stronger drift for glass. Ordinary wall panels and slabs settle against terrain as rigid pieces. Five more skyscrapers have a delayed internal core collapse. See [damage checks](docs/damage.md).

![Animal rigs, terminal roofs and a four-stage building collapse](https://raw.githubusercontent.com/MangoTechKSP/ReCivil/v1.3.3/Checks/ReCivil-Fieldwork.png)

## Changes in 1.3.2

- Airport search supports 2,748 IATA-coded airports and municipality names. Exact matches keep the longest runway first.
- Explore 18 new hand-authored exteriors in [London and Paris](docs/london-paris.md), [Manhattan and Sydney](docs/city-cores.md) and [Singapore and Tokyo](docs/asia-harbors.md). Search for the Walkie Talkie, Supertree Grove or Sony Tower. Six new destinations join twelve existing sites aligned with the models.
- The seven regional archives now carry 190 near-detail models. Distant tiles skip these files. Missing or damaged files fall back to the procedural mesh.
- Narrow landmark footprints protect nearby buildings and planting. Place names for the new models are available in all ten interface languages.

![Six city collections in the CPU renderer](https://raw.githubusercontent.com/MangoTechKSP/ReCivil/v1.3.2/Checks/ReCivil-Cities.png)

## Changes in 1.3.1

- Nine airport-specific roof designs now include New York JFK, Singapore Changi, Tokyo Haneda, Paris Charles de Gaulle and Sydney. Nearby gates have numbered stands, tractors, cargo dollies, service bays and floodlights. Runway, taxiway and apron clearances suppress conflicting generated buildings and planting.
- A geographic index narrows the runway search around the camera. Airport search now has pages, so all saved runways remain accessible.
- Fourteen [flyways](docs/ecology.md) carry geese across tile boundaries. The birds flap, glide, fly in formation and rise away from approaching craft. Ferns, alpine stones and clusters of flowering plants add near-ground detail.
- The [Starbase tower](docs/starbase.md) has cable runs, pulleys, paired landing rails and a retracting service arm. Use the offset and vertical-speed readouts for a visual approach. There is no docking joint.

## Flying from an airport

Open **Position → Airport departures** and search for an airport by identifier, IATA code, name or municipality. Try KJFK, PEK, LHR or Tokyo. Use the star to save an airport. The arrow buttons page through results in groups of eight. Clear the search to see favorites. Choose either runway end to fill in coordinates, heading and controlled descent. Review the destination, then confirm the move. Moving resets surface velocity. Check terrain and surrounding traffic first.

To offer favorites in the Space Plane Hangar, enable the experimental SPH switch and return to the Space Center. Use the **SPH departure end** buttons to choose the runway and direction independently of the transfer buttons. The default is the first end of the longest included runway. A stale selection missing from the current catalog is skipped until you choose a new end. Unstar an airport or disable the switch and return to the Space Center to remove it. Game settings and other launch-site mods can affect availability. Rough terrain can prevent registration. The optional runway collider is off by default. Back up saves before testing experimental launches.

The [airport catalog](docs/airports.md) uses reported pavement endpoints, threshold offsets and widths. Terminal placement, aprons, taxiways and towers are procedural interpretations. A level deck sampled from local terrain can float above slopes or intersect hills. The source includes domestic airports and does not identify all international services.

To start on the apron, open **Nature**, enable airport scenery and **Runway collisions**, then enable **Taxiway and apron collisions**. Use **Depart from apron** in Position or select **Apron** under the SPH controls for a favorite. Keep both collision settings on while using the deck. Turn them off only after moving clear of the surface.

## Scenery controls

- **Nature** controls airfields, vegetation, waterfalls and reflections. Near Starbase the tower can track the active vessel, park its arms or use manual height and opening controls. The carriage moves from 24 to 132 m and the arms open to 32°. Visual tracking is the default. Read the [rail support procedure](docs/starbase.md) before enabling forces.
- **City** sets the building range from 500 m to 25 km. Try the default 3 × 3 neighborhood or performance mode before increasing it. The latter reduces the airport budget from 12 to five strips and the animal budget from 24 to eight. Only one runway mesh is built or upgraded per frame.
- High detail adds storefronts, glazed entry canopies, rooftop ventilation and New York water tanks. Collapsing debris responds to drag, surface slope and friction. Impact damage lasts for the current flight. Use the repair control to reset it.
- [Wildlife and woodland](docs/ecology.md) use local land cover, regional tree forms with short herd routes and airborne migration corridors. Standalone vegetation works within loaded districts. It cannot replace global terrain shaders or global scatter coverage.
- Streaming starts enabled. Map and imagery providers receive approximate in-game coordinates. Disable streaming for offline play. The default cache is 8,192 MiB. Zero means unlimited. Only explicit online place searches send text to [Photon](https://photon.komoot.io/). Local photo recognition requires the optional helper, omitted from this distribution.

## Build and verification

Use Unity 2019.4.18f1, the .NET Framework 4.7.2 developer pack, a .NET SDK, Python 3.9+ and PowerShell 7. Supply a local KSP installation for its reference assemblies and Harmony. The build does not start KSP. Set the editor and installation paths for your machine.

```powershell
dotnet run --project tools/PlaceTests -c Release
./tools/cache-test.ps1
./tools/distant-check.ps1
./tools/unity.ps1 -Headless -Editor 'E:\unity\editor\2019.4.18f1\Editor\Unity.exe'
./tools/build.ps1 -Headless -UseCheckedBundle -KspRoot 'E:\SteamLibrary\steamapps\common\Kerbal Space Program'
python tools/city_packs.py .work/ReCivil-Sol-1.3.9.zip
python tools/verify_release.py 1.3.9
```

Headless checks cover geometry, local physics, data and bundle construction. The graphical path omits the Headless switch and needs a D3D11 GPU. Flight placement, SPH registration, runway contacts, GPU effects and frame rates require in-game validation. See the [flight checklist](docs/flight-checks.md).

To build the optional photo tool, use tools/photo.py and tools/photo_pack.py with PyInstaller, the tokenizer and quantized vision and text weights from the [CLIP model](https://huggingface.co/Xenova/clip-vit-base-patch32/tree/main/onnx). Put the tool and its model files in PhotoTool and pass -IncludePhoto to the packaging script. Keep licensed game assemblies, photo results and runtime caches out of source control.

## License

Copyright © MangoTechKSP. Original code and shaders are licensed under [GNU AGPL v3.0 only](LICENSE), without warranty. Third-party data, models and libraries retain their own licenses. NetKAN metadata alone is contributed under [CC0](https://creativecommons.org/publicdomain/zero/1.0/).

## Data and credits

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

After verification, save the English release notes as `.work/release139.md` and run the following commands to create a local release folder. The last check uses Node.js. The guide reads the packaged runway data and opens offline without KSP. Its diagrams are for simulation only.

```powershell
python tools/stage_release.py 1.3.9
python tools/airport_guide.py 1.3.9
node tools/airport_guide_test.js Releases/1.3.9/Start-here.html
```
