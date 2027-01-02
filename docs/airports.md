# Airport catalog

See [Taxiways and vehicle exclusions](taxiways.md) for lane coverage, guidance lights and field checks.

## Launch sites

Use the skyline button in flight, the Space Center, the Tracking Station or the SPH/VAB editor. In flight, open **Launch sites**. The ReCam position shortcut also reaches this page via **Position**. The two columns have independent filters. The left column manages airports and the right column manages individual rocket pads.

- Every airport and pad starts off on the first upgrade to Beta 2. Previous favorites remain bookmarks. Old single-end choices never opt you into the new whole-airport setting.
- Search in any supported language by site, city, airport codes or pad alias. Selecting a name inspects it. Use the on/off button to register or remove that airport or pad. Each airport requests both ends of every runway in SPH. Terrain validation can reject individual starts. The rocket pad list controls VAB separately.
- In flight, the **Position** search also accepts these codes and keywords. Choose the SPH or VAB button alongside a result to open the matching column without enabling it or moving the craft.
- To inspect runway headings in flight, select an airport name. Choose an end and use **Preview in Position**. This choice only sets the preview. Reopen the stock launch selector if it was already open while the active sites changed.

### Finding a departure

The first twelve airport pages feature the 48 terminal studies. A search still gives exact codes priority. Each airport row includes a two-letter country code to distinguish names such as London in Britain and London in Canada. Try **London GB**, **CYXU** or **YXU**. Selecting a star only saves a bookmark. Each column has its own saved stars, enabled filter, query and page.

- **All** clears that column’s query and filters. **×** beside a query clears its text. Neither changes any starts.
- **Enter** inspects the first visible result of a non-empty search. **Escape** leaves the search field. Input method composition takes precedence.
- Use the outer arrows for the first and last pages. With the pointer over a list, use **Page Up**, **Page Down**, **Home**, **End** or **Shift + mouse wheel**. The unmodified wheel scrolls the window, including the runway details.

See [aircraft integration](aircraft-integration.md) for the optional cabin camera check and live surface identification.

When high on-rails time warp is active, ReCivil waits for normal terrain sampling before fitting newly requested runway, apron and launch pad starts. This also applies if warp begins halfway through registering an airport. Existing starts remain available and removal requests still take effect.

## Apron departures

The in-flight apron button shows the runway pair and outbound true heading. At Shanghai Pudong, for example, look for **17L/35R · 252.03°**. With no active aircraft dimension provider, the selection shows **Clearance unverified.** The saved editor start and the preview choice are independent controls. If the supporting side changes during a click, wait for the refreshed heading before trying again.

The apron placement check accepts 2,655 airfields, including 131 that use the opposite side of the primary runway. The other 111 airports retain their runway choices. At KHHR, MYCA, PHHN, RJKI, RPUY and VTCH the simulated start falls inside a mapped terminal footprint or within 12 m of a ground-level wall. This check does not guarantee clearance for a specific aircraft or its taxi path. The simulated layout does not indicate real taxiways, assigned stands or a traffic clearance.

The apron collision surface uses the same side as the departure position from the moment it is created. Previously, first loading an airfield in map view could put the collider opposite the aircraft until the visible model was built. With airport scenery hidden, selecting an airport still reserves the runway corridors against ordinary buildings and routes. Disabling that airport releases those reservations. The ground check can still reject an individual departure. Selections are shared across saves.

Offline tests covered the 131 reversed aprons before and after model creation. A separate flat-terrain test checked the 7,564 listed runway ends. It did not exercise a live terrain survey or the stock launch picker.

1. In **Nature**, enable airport scenery, **Runway collisions** and **Taxiway and apron collisions**. Runway collisions are on by default starting in Beta 32, including upgrades. Taxiway and apron collisions retain their separate, off-by-default setting.
2. Open **Launch sites → Airports** and select an airport. Choose **Apron** and use **Preview in Position** to fill the in-flight transfer form. Review it before confirming. The starting heading points away from the terminal, toward the parallel taxiway.
3. Enable the airport and select **Add apron start** in flight to request an additional SPH entry. All runway directions remain selected. The extra apron start requires both collision options. Select a runway to resume runway departures.
4. Use a small test craft in a disposable save. Keep the collision switches on while taxiing. Moving out of range or disabling the scenery can remove the deck. The damage system can respond to an impact with a hall or bridge. Decorative steps, aircraft and loading platforms have no dedicated wheel surfaces.

A standard terminal strip has separate surfaces for the 24 m wide taxiway, two 26 m wide exits and the usable part of the apron. These share the runway plane. The contact area stops before the terminal wall. Local mesh orientation includes the terminal side reversal. A standard apron start lies 137 m from the runway centerline, 32 m from the taxiway centerline. At 17 surveyed airports the origin and lead-in line move along the apron to avoid terminal geometry. Wide wings or long aircraft can still intersect scenery. Check the [aircraft advisory](aircraft-integration.md#in-flight-clearance-estimates) when selecting a start. Registration checks terrain both at this point and on a 12 m ring and skips terrain that protrudes above the plane or lies more than 3 m below it.

At KTTS the start uses the [Shuttle Landing Facility](shuttle-landing.md) apron. In the runway frame it lies 358 m left and 2,166 m forward of the midpoint and faces 90° clockwise from the runway heading.

The build generates the apron table in the installed docs folder from the same placement logic used in flight. The five tab-separated columns are airport code, terminal side, latitude, longitude and true heading. The offline atlas displays all simulated stands even when local KSP terrain would prevent a launch.

## Coverage

The snapshot covers 2,763 scheduled airports and three spaceflight support airfields, with a total of 3,782 open paved runways across 228 country and territory codes. It includes 1,059 of 1,151 large airports and 1,704 of 2,119 medium airports with scheduled service in this snapshot. The source does not label international routes. Domestic airports are included. Names are ASCII renderings of source names.

[OurAirports](https://ourairports.com/data/) releases its data into the public domain without a guarantee of accuracy. See the [field definitions](https://ourairports.com/help/data-dictionary.html). This scenery is for simulation only.

## Multilingual names

The offline search table has one row per airport. KTTS, KVBG and KXMR have custom labels in ten languages. TTS and XMR are local identifiers. It matches Wikidata airport records for 2,745 airports, including Chinese airport labels for 2,360, and includes labels for served cities at 2,548 airports. English catalog names are used when a translation is unavailable. Geographic coverage and languages depend on the source records. The table retains the stable OurAirports identifier even where it differs from the ICAO identifier.

The sources are [OurAirports](https://ourairports.com/data/), the existing ReCivil city index and [Wikidata structured data under CC0](https://www.wikidata.org/wiki/Wikidata:Licensing), retrieved via [QLever](https://qlever.dev/wikidata) and [OpenLink](https://wikidata.demo.openlinksw.com/sparql). The importer checks airport coordinates within 12 km and rejects conflicting IATA codes. City records follow the [place served by transport hub](https://www.wikidata.org/wiki/Property:P931) property. Chinese script variants use OpenCC. The data file records Wikidata IDs with an A prefix for airports and C for cities.

To refresh the table, install `opencc-python-reimplemented==0.1.7` in a build environment. Run `python tools/airport_names.py --download /path/to/airports.csv` with the same source snapshot used for runways. Omit `--download` to regenerate from the cached SPARQL batches. Online sources change over time. The game reads the packaged table without network requests.

## Rebuild offline

Save [airports.csv and runways.csv from the December 28, 2026 snapshot](https://github.com/davidmegginson/ourairports-data/tree/7cf29349e536fcd4dc270ae90e8472df23cbf703) in a local directory. From the repository root, run the following command with Python 3.9 or newer.

```sh
python tools/airports.py /path/to/csv-directory GameData/ReCivil/PluginData/airports.tsv
```

The generator selects recognized paved surfaces, widths of 15–100 m and lengths of 800–6,500 m. Both named endpoints must be within 12 km of the airport reference point. The great-circle distance must agree with the reported length to within 20%. Missing geometry is skipped. Source coordinates are retained to seven decimal places, which does not imply survey accuracy.

Each line contains 19 tab-separated fields without a header. Airports sort by OurAirports identifier, then runways by decreasing endpoint distance. The fields are identifier, airport name, country code, reference latitude and longitude, elevation in metres, low-end designator and its latitude and longitude, high-end designator and its latitude and longitude, width in metres, lighting flag (0 or 1), IATA code, municipality, low and high displaced threshold distances in metres, and pavement group (CON for concrete or PAV for other accepted surfaces). A dash denotes a missing IATA code or municipality. Search checks both codes, the airport name and the municipality. Exact codes appear first with the longest runway first. Angles are decimal degrees, positive north and east.

The reference output has SHA-256 `a009c601eba35436724a4583a7ee01407fb6b727510d9fb540735fc790af547b` with LF line endings.

## Displaced thresholds and surfaces

Of the 3,782 paved strips, 905 have at least one reported displaced threshold. There are 641 offsets at the low end and 604 at the high end. The importer converts source feet to metres. A missing displacement defaults to zero. Earlier 14-field and 16-field catalogs use zero offsets and the default paved surface.

Threshold stripes, number panels, rubber deposits, aiming points and visual slope cues move with the landing threshold. The end lights, edge lights and wheel collider follow the full pavement. Near models add a transverse bar for offsets of at least 6 m and arrows at 19 m or more. Concrete strips use lighter slabs and narrow saw-cut seams in the near mesh. The 682 concrete strips include source descriptions starting with CON.

Both SPH selections and in-flight departures use a point 105 m beyond the selected landing threshold in this catalog. This conservative simulation choice leaves the displaced portion behind the starting point. The search result shows total paved length. No declared takeoff or landing distance is calculated.

## Terminal geometry

The [offline terminal index](TERMINALS.md) covers 2,605 of the 2,766 fields. It contains 5,382 building outlines with 483 holes and 12,466 boarding-bridge paths. ReCivil loads each nearby survey independently and keeps the terminal fixed when the player changes runway direction. At airports without a matching outline, a representative gate building can appear beside the simulated apron when enough runway clearance is available.

A mapped outline establishes the horizontal plan. Heights may come from a reported height, a floor count or an estimate. A hand-built concourse takes the place of specific survey rows and their associated bridge paths. Neighboring halls, open courts, taxi lines and independent buildings remain in the scene. Apron availability and terminal coverage are separate checks. A passenger building does not automatically provide a start.

### Architectural studies

The [48-airport review list](targets.md) tracks geographic coverage. The following pages describe the parts with individual roof profiles, structure and boarding arrangements. Each page records the evidence used and what is still approximate.

| Region | Current studies |
|---|---|
| East Asia | [Shanghai Pudong T1](#shanghai-and-hong-kong-terminal-1) and [T2, S1 and S2](pudong.md), [Hong Kong](hongkong.md), [Beijing Capital](beijing-capital.md), [Beijing Daxing](daxing.md), [Haneda](haneda.md), [Narita](narita.md), [Incheon](incheon.md), [Taoyuan](taoyuan.md) |
| South and Southeast Asia and the Gulf | [Mumbai](mumbai.md), [Delhi](delhi.md), [Changi](changi.md), [Suvarnabhumi](suvarnabhumi.md), [Dubai](dubai.md), [Doha](hamad.md) |
| North America | [San Francisco](san-francisco.md), [Los Angeles](los-angeles.md), [Denver](denver.md), [Chicago](chicago.md), [JFK](kennedy-airport.md), [Atlanta](atlanta.md), [Dallas–Fort Worth](dallas.md), [Seattle](seattle.md), [Vancouver](vancouver.md), [Toronto Pearson](toronto.md), [Miami](miami.md), [Mexico City](mexico-city.md) |
| Europe | [Heathrow](heathrow.md), [Schiphol](schiphol.md), [Paris Charles de Gaulle](roissy.md), [Frankfurt](frankfurt.md), [Madrid](madrid.md), [Munich](munich.md), [Zürich](zurich.md), [Istanbul](istanbul.md), [Rome Fiumicino](rome.md), [Milan Malpensa](malpensa.md), [Barcelona El Prat](barcelona.md), [Copenhagen](copenhagen.md) |
| South America | [São Paulo Guarulhos](guarulhos.md), [Rio de Janeiro Galeão](galeao.md), [Buenos Aires Ezeiza](ezeiza.md), [Santiago](santiago.md) |
| Africa | [Johannesburg O. R. Tambo](tambo.md), [Cairo](cairo.md), [Cape Town](cape-town.md) |
| Oceania | [Sydney](sydney.md), [Melbourne](melbourne.md), [Auckland](auckland.md) |

See the [Shuttle Landing Facility](shuttle-landing.md) and [Vandenberg](vandenberg.md) for the spaceflight facilities. They are outside the commercial airport review set.

### Approach and contact

* Approaching a large custom terminal first brings in its distant mesh. Close geometry is prepared on a worker. Large meshes transfer in pages of up to 32,768 vertices or 393,216 indices. Each native buffer holds up to four vertex pages. The worker places cuts between complete faces and adjusts the indices in the next buffer. There is no limit on the number of buffers. ReCivil keeps the previous level of detail and its contact data until the entire replacement is ready. Each renderer shares the damage mask. Cancelling an arrival releases all staged meshes.
* This spreads allocation over more updates at the cost of additional renderers. In a Unity 2019.4 headless CPU test, Pudong T2 and the satellites transferred 982,201 vertices and 465,529 triangles in eight parts. Two runs measured peak steps of 3.04 and 2.61 ms including allocation. Allocating a single buffer took 14.99 ms in the earlier test. After reducing repeated copies, a further run recorded 142.92 ms on the worker and 25.47 ms for 54 transfer steps, with a peak step of 3.16 ms. These are local CPU timings, with no GPU or in-flight frame rate measurement.
* The damage pass assigns each triangle to a section before reserving storage. This avoids growing and copying triangle lists as the buildings load. In a local cold allocation check on the same models, the Doha pass fell from 65.7 to 22.4 MB and Miami's main terminal fell from 31.9 to 11.3 MB. These figures exclude the source mesh, Unity buffers and textures.
* The ground sampler uses independent offsets for widely separated halls, groups connected bridges with their owners and accounts for planetary curvature. Some detached buildings, including the Vancouver South Terminal and Seattle tower, have their own terrain anchor. Elevated road connections use the same deck reference on both sides of a tile boundary. On steep terrain an 8 cm minimum road clearance can leave a step between the approach road and the terminal deck.
* Terminal glass uses local ceiling strips behind the outer frame. At oblique angles or great distance the shader filters the pattern toward its average area. Power changes affect the interior lighting independently of the sky reflection.
* The damage system groups structural faces by location and retains separate sections for a hall and a distant satellite. Swept impacts can break a section. Pavement damage follows the local deck section. Markings and approach lights can lose power or disappear with their owner. Runways and enabled taxiways are the intended surfaces for rolling an aircraft.

## Precision approach path indicators

Use a view near the cockpit. At a four-box PAPI, two red lights nearest the runway and two white lights farther out mark the central band. More red means a lower viewing angle. More white means a higher one. A two-box system has one of each in the central band. On a paired installation the two banks mirror one another. The shader measures the direction to the camera, so an external camera can show a different aspect from the pilot's eye.

ReCivil uses an optical centre 0.72 m above its simulated flat deck. It places the first box 15.24 m beyond the pavement edge, then spaces the remaining boxes 9 m apart. Each row faces its own approach. The vertex shader reconstructs one viewing ray per aperture. Subpixel lights expand to a bounded screen footprint in the distance. Housings and hoods are near geometry. There is no per-lamp Unity light or CPU animation. The red and white transition angles follow the standard settings in [FAA AC 150/5340-30J, tables 7-2 and 7-3](https://www.faa.gov/documentLibrary/media/Advisory_Circular/150-5340-30J.pdf#page=108). From the nearest unit out, the offsets are +30, +10, −10 and −30 arcminutes for four boxes and +15 and −15 for two.

### Coverage and estimated geometry

- Four [Madrid](madrid-runways.md) entries, ten [Toronto Pearson](toronto-runways.md) entries, six [Sydney](sydney-runways.md) entries, six [Beijing Capital](capital-runways.md) entries and eight [Shanghai Pudong](pudong-runways.md) profiles bring the offline total to 1,547. They follow eight at [Incheon](incheon-runways.md) and ten at [Schiphol](schiphol-runways.md). Earlier additions include six at [Frankfurt](frankfurt-runways.md) and eight at Paris Charles de Gaulle. The Paris models use the published side and 3° angle. Their optical stations reflect the minimum eye heights at the thresholds. See the [runway lighting review](runway-lighting.md) for individual stations, omitted aids and the difference between paint and landing guidance.

- The [FAA visual glide slope indicator](https://www.faa.gov/air_traffic/flight_info/aeronav/Aero_Data/vgsi/) [26 November 2026 snapshot](https://aeronav.faa.gov/Upload_313-d/VGSI/vgsi_20261126.csv) supplies 1,451 matching PAPI runway ends. Matching uses identifiers and checks the position relative to the displaced threshold. The mod uses the published type, side, commissioned angle and station. For example, San Francisco 28L uses 2.85° and 19R uses 3.15°. A further 161 matches describe other light systems. Their PAPI fallback is suppressed. Those other systems have no dedicated optical simulation.
- [Singapore AIP, WSSS AD 2.14](https://aim-sg.caas.gov.sg/aim-content/uploads/aip/2025-07-24/final/2023-02-23-Non-AIRAC/html/eAIP/AD-2.WSSS-en-GB.html) gives the side, angle and threshold distances for six Changi approaches. The model uses both sides except on 20C.
- [Hong Kong AIP, VHHH AD 2.13–2.14](https://www.ais.gov.hk/eaip_20261126/2026-11-26-000000/html/eAIP/VH-AD-2-VHHH-en-US.html) gives displaced thresholds, angles, sides and minimum eye heights over the threshold. The model derives the six stations from those heights and the lower on-slope boundary. The 25R slope is 3.1°. Only 07C uses a single left bank.
- Other lighted ends get an illustrative left-hand four-box array at 3°, set back by 21% of usable pavement up to 328 m. Unlighted ends receive no default array. A known installation can be independent of the runway edge lighting flag.

The [import script](https://github.com/MangoTechKSP/ReCivil/blob/v1.4.0-beta.31/tools/approach_lights.py) pins the FAA input hash. The runtime file is offline. Lateral station spacing, mounting height, beam width, angular blending, eye position and ground profiles are approximations. This is game scenery. It is unsuitable for real navigation or validating obstacle clearance.

## Shanghai and Hong Kong Terminal 1

At Shanghai Pudong (ZSPD), Terminal 1 uses the dimensions in [Wang Dasui and colleagues’ first-phase structural study](https://ptmc.tongji.edu.cn/yyljs/article/pdf/200403006). The 402 × 128 m main building and 1,374 × 37 m gallery are linked by two glazed bridges, each 54 m **wide**. The model spans the 44.5 m gap between the two podiums. Paired columns repeat every 18 m. The four roof spans measure 49.3, 82.6, 44.4 and 54.3 m between supports. The [architects’ account and photographs](https://www.archdaily.com/403804/shanghai-pudong-international-airport-paul-andreu) show the 28 contact positions and the projecting entrance canopy.

The gallery centre lies at approximately 31.151272° N, 121.797389° E. From the midpoint of the packaged 17L/35R runway, face 17L and move 609.75 m forward and 686.6 m right. The model uses [the mapped T1 outline](https://www.openstreetmap.org/way/41128791) and [gate and stand coordinates](https://www.openstreetmap.org/#map=16/31.15127/121.79739) from 28 December 2026. Map data © [OpenStreetMap contributors](https://www.openstreetmap.org/copyright), available under the [Open Database License](https://opendatacommons.org/licenses/odbl/1-0/). Gate positions are rounded to 0.1 m in this local frame. Map precision and terrain alignment vary.

Roof curvature, link placement, window detail and bridge articulation are approximations. See the separate [T2 and satellite study](pudong.md) for the east terminal and the pair to the south. The 28 stands have no wheel contacts. The existing simulated apron departure and taxi deck remain next to the runway. At low detail the gallery, bridges, main roof spans and open court remain visible.

At Hong Kong (VHHH) the model includes the terminal and concourse sections listed in the [Hong Kong survey](hongkong.md). The shared departure apron remains available independently of those structures. Open courts and covered kerbs provide visual landmarks. Use only the simulated taxi decks for wheel contact.

## Offline checks

From the repository root, build and run the .NET Framework 4.7.2 test executables. Set `Managed` to your game's managed assembly directory if it differs from the local default. Neither test opens the game or the Unity editor.

```powershell
dotnet build tools/LaunchTests -c Release
& tools/LaunchTests/bin/Release/net472/LaunchTests.exe
dotnet build tools/AirfieldTests -c Release -p:Managed="D:\KSP\KSP_x64_Data\Managed"
& tools/AirfieldTests/bin/Release/net472/AirfieldTests.exe
```

The directory tests exercise multilingual queries, runway directions, saved choices and rocket pad lookup. The mesh tests check 4.5 km reference strips and every runway in the installed catalog at both detail levels, including finite bounds, apron clearance, reduced distant geometry and triangle counts.
