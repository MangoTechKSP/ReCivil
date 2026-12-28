# Airport catalog

## Launch sites

Open the ReCivil panel in flight and select **Launch sites**. The Airports and Rocket pads lists have separate filters. Search by airport or city name, ICAO, IATA or pad alias. Search includes other languages regardless of the interface setting. Try Beijing, ZBAA, PEK, Heathrow, KSC or Wenchang. The localized airport names work in the same field. Each airport appears once. Select its name to see the available runway ends, headings and pavement dimensions.

- Check **SPH** beside each airport you want in the Spaceplane Hangar. Select one runway end for each airport. Unchecking an airport preserves that choice.
- Check **VAB** beside individual rocket pads. These start on nearby terrain, separately from the decorative launch structure. Unsafe terrain or an existing launch site with the same name can prevent registration.
- Return to the Space Center to apply editor selections. The checkboxes record requests. If registration fails, the detail panel reports the failure on the next flight.
- **Enabled only** lists the selected entries. Stars bookmark airports independently of editor registration. Old starred airports remain bookmarked. The previous global SPH setting determines which are initially enabled.
- **Preview in Position** fills the in-flight positioning form. Review and confirm the transfer there. Opening a site or enabling a checkbox never moves the craft.

## Apron departures

The terminal placement check accepts 2,660 airfields, including 131 that use the opposite side of the primary runway. The other 103 airports retain their runway choices. The simulated layout does not indicate real taxiways, assigned stands or a traffic clearance.

1. In **Nature**, enable airport scenery, **Runway collisions** and **Taxiway and apron collisions**. Both collision options are experimental and default to off.
2. Open **Launch sites → Airports** and select an airport. Choose **Apron** and use **Preview in Position** to fill the in-flight transfer form. Review it before confirming. The starting heading points away from the terminal, toward the parallel taxiway.
3. To use the hangar, check SPH next to the airport and select **Apron** instead of one of the runway buttons. Return to the Space Center. A saved apron choice stays unavailable when either collision option is off. Select a runway to resume runway departures.
4. Use a small test craft in a disposable save. Keep the collision switches on while taxiing. Moving out of range or disabling the scenery can remove the deck. Parked aircraft, bridges and buildings have no dedicated airport contact meshes.

A terminal strip has separate surfaces for the 24 m wide taxiway, two 26 m wide exits and the usable part of the apron. These share the runway plane. The contact area stops before the terminal wall. Local mesh orientation includes the terminal side reversal. A starting point lies 137 m from the runway centerline, 32 m from the taxiway centerline. Wide wings or long aircraft can intersect scenery. Registration checks terrain both at this point and on a 12 m ring and skips terrain that protrudes above the plane or lies more than 3 m below it.

The build generates the apron table in the installed docs folder from the same placement logic used in flight. The five tab-separated columns are airport code, terminal side, latitude, longitude and true heading. The offline atlas displays all simulated stands even when local KSP terrain would prevent a launch.

## Coverage

The snapshot covers 2,763 scheduled airports and 3,779 open paved runways across 228 country and territory codes. It includes 1,059 of 1,151 large airports and 1,704 of 2,119 medium airports with scheduled service in this snapshot. The source does not label international routes. Domestic airports are included. Names are ASCII renderings of source names.

[OurAirports](https://ourairports.com/data/) releases its data into the public domain without a guarantee of accuracy. See the [field definitions](https://ourairports.com/help/data-dictionary.html). This scenery is for simulation only.

## Multilingual names

The offline search table has one row per airport. It matches Wikidata airport records for 2,745 airports, including Chinese airport labels for 2,360, and includes labels for served cities at 2,548 airports. English catalog names are used when a translation is unavailable. Geographic coverage and languages depend on the source records. The table retains the stable OurAirports identifier even where it differs from the ICAO identifier.

The sources are [OurAirports](https://ourairports.com/data/), the existing ReCivil city index and [Wikidata structured data under CC0](https://www.wikidata.org/wiki/Wikidata:Licensing), retrieved via [QLever](https://qlever.dev/wikidata) and [OpenLink](https://wikidata.demo.openlinksw.com/sparql). The importer checks airport coordinates within 12 km and rejects conflicting IATA codes. City records follow the [place served by transport hub](https://www.wikidata.org/wiki/Property:P931) property. Chinese script variants use OpenCC. The data file records Wikidata IDs with an A prefix for airports and C for cities.

To refresh the table, install `opencc-python-reimplemented==0.1.7` in a build environment. Run `python tools/airport_names.py --download /path/to/airports.csv` with the same source snapshot used for runways. Omit `--download` to regenerate from the cached SPARQL batches. Online sources change over time. The game reads the packaged table without network requests.

## Rebuild offline

Save [airports.csv and runways.csv from the December 28, 2026 snapshot](https://github.com/davidmegginson/ourairports-data/tree/7cf29349e536fcd4dc270ae90e8472df23cbf703) in a local directory. From the repository root, run the following command with Python 3.9 or newer.

```sh
python tools/airports.py /path/to/csv-directory GameData/ReCivil/PluginData/airports.tsv
```

The generator selects recognized paved surfaces, widths of 15–100 m and lengths of 800–6,500 m. Both named endpoints must be within 12 km of the airport reference point. The great-circle distance must agree with the reported length to within 20%. Missing geometry is skipped. Source coordinates are retained to seven decimal places, which does not imply survey accuracy.

Each line contains 19 tab-separated fields without a header. Airports sort by OurAirports identifier, then runways by decreasing endpoint distance. The fields are identifier, airport name, country code, reference latitude and longitude, elevation in metres, low-end designator and its latitude and longitude, high-end designator and its latitude and longitude, width in metres, lighting flag (0 or 1), IATA code, municipality, low and high displaced threshold distances in metres, and pavement group (CON for concrete or PAV for other accepted surfaces). A dash denotes a missing IATA code or municipality. Search checks both codes, the airport name and the municipality. Exact codes appear first with the longest runway first. Angles are decimal degrees, positive north and east.

The reference output has SHA-256 `037c17d805c8ed47fa545e2e20ae50158263dee72173f35c0ef97ead854d2bc1` with LF line endings.

## Displaced thresholds and surfaces

Of the 3,779 paved strips, 904 have at least one reported displaced threshold. There are 640 offsets at the low end and 603 at the high end. The importer converts source feet to metres. A missing displacement defaults to zero. Earlier 14-field and 16-field catalogs use zero offsets and the default paved surface.

Threshold stripes, number panels, rubber deposits, aiming points and visual slope cues move with the landing threshold. The end lights, edge lights and optional wheel collider follow the full pavement. Near models add a transverse bar for offsets of at least 6 m and arrows at 19 m or more. Concrete strips use lighter slabs and narrow saw-cut seams in the near mesh. The 680 concrete strips include source descriptions starting with CON.

Both SPH selections and in-flight departures use a point 105 m beyond the selected landing threshold in this catalog. This conservative simulation choice leaves the displaced portion behind the starting point. The search result shows total paved length. No declared takeoff or landing distance is calculated.

## Terminal geometry

These silhouettes are artist interpretations adapted to a common gate footprint. Denver (KDEN) has membrane peaks. Beijing Daxing (ZBAD) has a radial copper roof. London Heathrow (EGLL) has a vaulted hall. Dubai (OMDB) has a lenticular roof and skylight. New York JFK (KJFK) uses a gull-wing form, Singapore Changi (WSSS) a ring, Tokyo Haneda (RJTT) an undulating canopy, Paris Charles de Gaulle (LFPG) an elliptical vault and Sydney (YSSY) sawtooth skylights. They are not surveyed terminal layouts.

Each airport uses the longest accepted runway as a placement reference. Other active strips provide a clearance check for the representative terminal. If the first side conflicts with another runway, the renderer tries the opposite side and swaps threshold labels. It omits the terminal if neither side clears the runway envelope. Generated parcel and planting exclusions follow the simulated runway axis. Mapped roads and other plugins can still intersect a field. In performance mode only the closest five strips are active. In normal mode the limit is twelve. Enabling runway contacts keeps the active craft as the streaming focus when a remote camera moves away.

## Additional airport silhouettes

These six original studies adapt recognizable architectural motifs to the common gate footprint. The abbreviated structures are artistic approximations. They do not recreate the complete terminal plans or specify surveyed building positions.

| Airport | Silhouette |
| --- | --- |
| VHHH, Hong Kong | Repeating silver vaults, transverse roof lights and forked supports |
| ZBAA, Beijing Capital | Tapered gold roof with red eaves and diagonal strips of glazing |
| KLAX, Los Angeles | Crossed arches and a saucer recalling the Theme Building, flanked by wave roofs |
| EDDF, Frankfurt | Long rounded railway complex with horizontal glazing bands and rooftop lights |
| RKSI, Incheon | Swept wings around a glazed transport hall |
| LTFM, Istanbul | Pairs of shallow domical bays with blue roof lanterns |

Only the primary strip requests the concourse. Distant models omit fine ribs and trim and retain the major roof profile. These additions use the shared geometry batch without texture downloads or per-frame animation.

## Gate detail and visual approach cues

A near terminal can have one or two static twin-engine aircraft. A tapered fuselage, angled wings, nacelles, cockpit windows, undercarriage and a boarding bridge share the airport mesh. The aircraft are scenery with no traffic logic or contact physics. They are omitted from distant terminals.

At equipped runway ends, four lamps model a nominal three-degree visual glide path. Below all four thresholds the array is red. Climbing through 2.55, 2.85, 3.15 and 3.45 degrees changes successive lamps to white. Two white and two red lamps indicate the central band. The shader uses the camera position, so a detached camera can disagree with the craft. These illustrative lights do not reproduce surveyed equipment or guarantee terrain clearance.

## Four more terminal studies

| Airport | Distinguishing details |
| --- | --- |
| LEMD, Madrid Barajas | Scalloped bays and colored fork supports inspired by Terminal 4 |
| OTHH, Doha Hamad | Rolling silver shell and curved glazing |
| VTBS, Bangkok Suvarnabhumi | Alternating membrane and glazed bays with exposed arches |
| KIAD, Washington Dulles | Hanging canopy, asymmetric roof edges and leaning pylons |

These bring the number of airport-specific studies to 19. The concourse and stands retain the common simulated footprint. Engine clearances and real taxi routes require separate flight checks.

## Roof and gate details

Four terminals have additional architectural studies. These original models fit a shared concourse envelope and simplify the real buildings.

- At [Denver](https://www.flydenver.com/about-DEN/), 34 masts support paired peaks, with saddle valleys and stays visible nearby.
- [Beijing Daxing](https://www.arup.com/en-us/projects/beijing-daxing-international-airport/) has six lobes, curved supports and tapered skylights.
- At [Beijing Capital](https://www.fosterandpartners.com/news/ground-breaking-in-beijing-the-largest-in-the-world-is-also-the-fastest/), angled glazed hoods catch light across the warm roof.
- Singapore's [Jewel](https://www.safdiearchitects.com/news/article-a-jungle-in-the-greenhouse-jewel-at-changi-airport-in-singapore) has a gridded shell, planted terraces and a static rain column.

Occupied stands add articulated boarding bridges, buses and cones in the near mesh. All are decorative. The distant mesh retains the roof silhouette and omits ground equipment.

## Offline checks

From the repository root, build and run the .NET Framework 4.7.2 test executables. Set `Managed` to your game's managed assembly directory if it differs from the local default. Neither test opens the game or the Unity editor.

```powershell
dotnet build tools/LaunchTests -c Release
& tools/LaunchTests/bin/Release/net472/LaunchTests.exe
dotnet build tools/AirfieldTests -c Release -p:Managed="D:\KSP\KSP_x64_Data\Managed"
& tools/AirfieldTests/bin/Release/net472/AirfieldTests.exe
```

The directory tests exercise multilingual queries, runway directions, saved choices and rocket pad lookup. The mesh tests check 4.5 km reference strips and every runway in the installed catalog at both detail levels, including finite bounds, apron clearance and triangle budgets.
