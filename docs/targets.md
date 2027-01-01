# ReCivil 1.4 development targets

The visual ambition is to exceed the reference flight simulator in comparable low-altitude scenes. This is a target. Compare matched locations, focal lengths, sun angles, distances and weather before reporting a result. Keep CPU model previews, Unity batch validation and in-game evidence distinct.

## Current scenery priorities

- Verify the separate BDArmory Plus nuclear explosion hook during a live flight. Check delayed events, landmark collapse, the mesh queue and repair in a dense district with solid obstacles off. Follow the [flight checklist](flight-checks.md#optional-bdarmory-plus-integration).
- Check the KSC runway at all three levels after a site switch. Recheck both spawn points, the base skirt and terrain changes after a flight reload.
- Compare the curved avenue light and the smaller lane fixture against the street references. Check the collar, arm transition, lens brightness, local power loss and repair at low altitude.
- Inspect evergreen leaf clusters and bare branches together in winter. Check canopy gaps against mapped forest edges when aerial imagery is absent.
- Compare both open Grand Gateway 66 crowns from above and from the plaza. Check the Shanghai World Financial Center from below to confirm the lower gallery rests on the sill during detail changes.

- Compare the denser meadow layer in low flight, at standing height and over rising terrain. Check overhead striping, frame cost and root contact.
- Compare both halves of the Three ITC skyline after dusk. Check the four curves, windows and local power loss on each tower. Inspect the same window materials on distant residential blocks and office buildings in other cities.
- Check the [50 Helsinki sites](helsinki.md) over real terrain. Compare Senate Square at dusk with the clock tower at Central Station, and check the landings at Seurasaari and the water level at Allas.

## Airports and launch sites

- Check taxiways and runway exits against published airport layouts. Verify hold lines, centre lights, gate connections and clearances from both directions.
- Check traffic exclusion boundaries in flight, including airports spanning several tiles, changes of launch location and the return from map view.

## Current development sequence

1. Check [map frame times and transitions](flight-checks.md#map-view) on a graphics-capable installation. Offline tests cover hidden districts, contact selection at high latitudes and across the date line, live collider owners and Mirage mask reuse. Compare low flight, orbit, a vessel switch and a long-range city view.
2. Check the new [resident animals](ecology.md) against live terrain. Verify bank elevations, herd spacing, culling, the three [seasonal routes](migration.md) and impact response.
3. Review destination browsing in ten languages. Confirm editor shortcuts, positioning and keyboard focus in the game. Test each supported ReCam version without displacing existing buttons.
4. Improve automatically generated buildings, including their behaviour at distance, at night and after an impact. Compare [window reveals and light spill](window-reveals.md) on identical map tiles. Measure the cost of the close view on a graphics-capable machine.
5. Inspect [runway markings and displaced thresholds at San Francisco](san-francisco-runways.md) and [the Xichang LC-2 galleries](launch-relief.md). Check the [Heathrow, Daxing and San Francisco lights](runway-lighting.md) from the reciprocal approach, with particular attention to terrain beyond the deck. Compare Haneda and Los Angeles with the published layouts. Check the PAPI sectors at New York JFK, both centre runway extensions in Hong Kong and the [tower beacon cycle](obstruction-lights.md) at dusk. Check Changi's stepped screens and the dark inner approaches in Paris. Compare the [Seattle approaches](seattle-runways.md) and their western retaining wall with installed terrain. Test [Frankfurt](frankfurt-runways.md) at the 07C and 07R crossings of runway 18. Inspect [Incheon](incheon-runways.md) stopway heights and the [Schiphol](schiphol-runways.md) 18L intersection. Compare the 06/24 thresholds and road continuity below the 27 approach with local terrain. Check the [Pudong](pudong-runways.md) inner and outer light rows from both directions. Check Jin Mao from below and the [One World Trade Center strobe](obstruction-lights.md#one-world-trade-center) in sunlight and at night. Inspect [Atlanta’s eastern deck edges](atlanta-runways.md#terrain-checks) and verify the 27R threshold from both directions. Check the [Taoyuan wheel deck](taoyuan-runways.md#terrain-checks) for local terrain spikes. Compare the [Beijing and London lanterns](obstruction-lights.md#beijing-and-london) at the detail transition. On a tall roof with an elevated section, compare a partial strike with a primary collapse, then reload the district and check power. Check the [Madrid arrestor beds](madrid-runways.md#visual-protection-at-14l-and-14r) against the installed terrain. Compare the [Toronto crossings](toronto-runways.md#crossings-and-terrain) and the last 20 m of a forest group's viewing range at 46% and 100% detail. At reduced detail, ordinary forest trees use staggered range limits. Manually placed trees, groups near the space centre and tiles with clearance data retain the previous limits. Check the [Sydney intersection](sydney-runways.md#terrain-and-limits) and compare normal speed against a return from on-rails warp. Test the [Beijing Capital profile](capital-runways.md#terrain-and-cost) on installed Sol terrain, especially 18L/36R. Before offering [gate departures](aircraft-integration.md), verify stand coordinates, aircraft clearance, wheel support and a safe exit past the mapped terminal. Check each direction separately for lights, surface wear, displaced thresholds and permitted use.
6. Review [mountain cover, forest colour and meadow density](forest-and-grass.md) at walking height and on approach. Profile grass overdraw and forest worker time. Test runway and launch clearances after switching KSC.
7. Continue the launch and airfield reviews below. Keep airport activation independent of rocket pads. Inspect the six flagship cities, historic architecture, the [tallest-building inventory](https://github.com/MangoTechKSP/ReCivil/blob/v1.4.0-beta.31/Checks/tallest.tsv), bridge connections, traffic, vegetation and terrain in subsequent batches.

Each batch needs a tested single archive and a numbered prerelease. Keep items open until there is evidence for both their model and their behaviour. A release date does not count as acceptance.

### Destination browser

- One window covers All, Buildings, Cities, Airports, Rocket pads, Migration areas and Natural landmarks. The default All view works with an empty query. Every category has its own complete browsable list, pagination, query, selection and reset. Preserve favourites, enabled-only filters, aliases, ICAO and IATA codes, coordinates and localised names.
- Preserve the two separate launch controls in flight, both editors, the space centre and tracking station. Airports and pads start disabled. Selecting a result cannot change an opt-in or move a vessel. A flight move requires confirmation.
- Test both camera assembly orders, alternate shortcut owners, compact displays, long labels, input locks, focus changes, tab transitions and closing or reopening during index loading. Verify the controls with and without optional integrations.

### Automatic buildings

Follow surveyed footprint rings and inner courtyards. Preserve wings and annexes. Add setbacks, varied roof profiles, recessed openings, entrance canopies, parapets, balconies and mechanical rooms where the measurements support them. Keep the silhouette, power state and collision response coherent across detail levels. Report generation time, memory, screen-space aliasing and triangle counts on matched urban and suburban samples. Keep generated buildings separate from individually studied landmarks in coverage totals.

### Chinese launch facilities

Review each location against dated public photographs and map evidence. A searchable start is only the first step. Keep site-specific models, functional checks and remaining limitations separate in the review record.

| Order | Facility | Next review |
| --- | --- | --- |
| 1 | Xichang LC-2 | Verify the fixed tower, mobile enclosure and rail corridor. Check the retaining walls and drainage on both sides of the hillside. |
| 2 | Wenchang 101 and 201 | Distinguish the two towers, integration buildings and transfer routes. Check the coastal approaches, service arms and landscaping. |
| 3 | Hainan Commercial Space Launch Site | Survey this site independently from Wenchang. Document each modelled pad and add separate opt-in entries with multilingual aliases after checking placement. |
| 4 | Jiuquan 921 | Review the crew access structure, assembly hall, transfer corridor, desert ground cover and night lighting. |
| 5 | Taiyuan LC-7 | Check the inclined approaches, pad grading, service equipment, retaining walls and hillside transitions. |

For each pad, inspect the approach, close views, distant silhouette, night lighting and loss of power. Exercise the tower travel, support contacts, damage and repair wherever applicable. Keep trees and traffic clear of the start. Recheck the default-off VAB entry, place search, local terrain and KSC relocation before closing a site.

### Historic architecture

Revisit Barcelona’s [Sagrada Família](sagrada-familia.md) and [Milan Cathedral](milan-cathedral.md). Compare the two bell-tower groups, central lanterns, star, cross, portal silhouettes, stained glass and the unfinished Glory side against dated sources. Review existing Florence, Cologne and Paris cathedral models separately. Expand the inventory with additional major landmarks outside the flagship cities. Distinguish map search entries from built, collision-tested geometry.

### Tracking the towers

The inventory follows the completed-building ranking by architectural height from [The Skyscraper Center](https://www.skyscrapercenter.com/buildings), checked on 29 December 2026. Ranks include ties. The model column links each building to its baked identifier. A dash is an open assignment. A component identifies one tower in a shared model. Run `python tools/tallest.py` to audit the current links and `python tools/tallest.py --require-all` to detect outstanding work. Existing automatic shells still need individual design review. Occupied buildings qualify for this list. Antennas and freestanding communications structures have separate records.

## Acceptance checks

1. **Flight and editor reliability.** Exercise the scenery page, close button, language changes, input locks, per-site selection and search in all four scenes. New starts stay opt-in. Test moved space centres, high relief, runway and launch deck clearance. Preserve light levels through impacts. Include all hand-built structures in damage tests. Test a 500 m aircraft trigger at Yasukuni and a separate 250 m Japanese scenery event for other buildings, vegetation, vehicles and pedestrians. Check cross-border isolation. Limit collateral damage to one generation and bound smoke, debris and rebuild work.
2. **Space centres and airports.** Review the Xichang service tower, adjacent structures and hillside support. Check Cape Canaveral, Kennedy, Vandenberg, the Shuttle Landing Facility and the Skid Strip against mapped footprints, runway ends, PAPI, taxi routes, vegetation and separate airport and launch controls. Compare terminal profiles at the 48 airports below with reference photographs. Check material response, junctions, stand clearance, roofs, boarding bridges and distant silhouettes.
3. **Language and discovery.** Audit all ten languages for complete controls, clipping, fallback behaviour and local search terms. Test airport and pad names, ICAO, IATA, alternative spellings and building aliases. Include Xujiahui ITC and China Zun. Preserve English documentation.
4. **Flagship cities.** The six flagship cities are Shanghai, New York, Hong Kong, Singapore, Dubai and Beijing. Each needs at least 150 individually modelled buildings. Every other major city needs at least 100, starting with Tokyo, London, Paris and Rio de Janeiro. Start with the Xujiahui ITC complex in Shanghai. Use distinct identifiers and evidence under the [review standard](architecture.md). Document the author, source, redistribution licence, attribution and mesh statistics of any reused asset. Build missing architecture in the project. Exclude procedural infill, repeated components, alternate detail levels and generic districts from the count. Check local road markings, intersections, lamp clusters, barriers, verges, elevated structures, sidewalks, handedness, vehicles and observable damage.
5. **Landscapes and dense woodland.** Retain offline coverage. Compare canopy closure, understorey, crown spacing and species distribution to land-cover data. Tune leaf colour against local imagery and available cloud feedback. Preserve vegetation clearances at runways, pads, roads, landmarks and shorelines. Keep user controls for insects and detail. Test the Sol terrain and Mirage interfaces on ridges, including Everest, Yellowstone and El Capitan. Avoid doubling existing relief.
6. **Cost and delivery.** Track baked size, final compressed size, streamed mesh counts, triangle counts, per-frame work and memory. Default to maximum detail with lower-cost settings. Record triangle counts for comparisons without enforcing a per-model or per-tile triangle ceiling. Keep a single cross-platform install with no companion installer or city downloads. Validate the contents of the actual archive. Keep outstanding review and runtime checks visible until the stable release. Reserve the final release and CKAN submission for the end of the current development pass. Compare dependency and conflict entries with the previous published metadata and validate the exact download, version and install paths. Record publication and CKAN acceptance separately.

## Priority architecture and road connections

- Compare the 50 tallest completed buildings by architectural height against the [Skyscraper Center](https://www.skyscrapercenter.com/buildings). Recheck completion status and ties whenever the list changes. Count each occupied tower in a pair separately, even for a shared base. Keep spires and antennas distinct. A map name, an automatic mass or a search entry does not qualify as a dedicated model.
- Refine Apple Park in Cupertino and flagship retail architecture in New York, Shanghai and Singapore. Include curtain joints, roof structure, daylight, visible interiors and lighting failure. Use the actual pedestrian approaches and compare plans with neighboring streets.
- Review the Golden Gate Bridge and the Wuhan and Nanjing Yangtze River bridges. Model approaches, spans, towers, rail tracks where applicable, median barriers, grade separation and lane connections. Keep vehicles on their own deck and verify local traffic direction, merges, pavement markings, collisions and damage.

## Terminal review set

| Region | Airport identifiers |
| --- | --- |
| Asia | ZSPD ZBAD ZBAA VHHH WSSS RJTT RJAA RKSI RCTP VTBS VABB VIDP OMDB OTHH |
| North America | KSFO KDEN KLAX KJFK KATL KORD KDFW KSEA KMIA CYYZ CYVR MMMX |
| Europe | EGLL EHAM LFPG EDDF LEMD EDDM LSZH LIMC LTFM LIRF LEBL EKCH |
| South America | SBGR SBGL SAEZ SCEL |
| Africa | FAOR HECA FACT |
| Oceania | YSSY NZAA YMML |

The terminal review set is a priority list. Catalogue coverage alone does not qualify a terminal as reviewed. Spaceport support strips are tracked separately.

## Wildlife and canopy follow-up

### Migration and small animals

- The [first seasonal corridors](migration.md) supplement the local trails. Treat the regional bird circuits and nearby herd movement separately from long-distance migration. Extend seasonal routes with repeatable positions, outward and return legs, pauses and herd spacing. Check time warp, the two hemispheres and tile transitions. Do not advance the entire population every frame.
- Add small animals near suitable habitat. Use distinct proportions and motion for resting, foraging, startling and fleeing. Keep wildlife off water, built footprints, traffic lanes, active runways and launch pads. Keep insects independently switchable.
- Preserve the loaded-vessel impact test for ground animals. A confirmed hit can kill an animal and nearby survivors can flee. Record the result for the current flight and exercise streaming, scene changes, repair, duplicate impacts, very fast crossings and harmless EVA proximity. Audit flying animals separately.
- Measure active instance counts, frame work and memory with normal and reduced detail. Verify a wildlife-free scene when disabled. Offline tests and model renders do not confirm in-flight behaviour.

### Satellite-guided forest density

- Review the [closed-stand measurements](forest-density.md) and use the offline land-cover maps to distinguish continuous canopy, sparse woodland, edges and open ground. Increase the density of dense stands first. Preserve clearings, riparian edges and field boundaries. Vary crown spacing, height, colour and species by region.
- Compare identical map windows with their image-derived coverage, including high-latitude, tropical, mountain and suburban samples. Report canopy closure, crown overlap, bare patches and changes at tile seams. Check disagreements against dated imagery where available.
- Keep every road, bridge, waterway, airport, launch pad and relocated KSC clear at all detail levels. Continue suppressing duplicate third-party vegetation. Compare generation time, memory, draw calls and visible instance counts before adjusting the default.

## Evidence

Use [the model register](architecture.md), [flight checks](flight-checks.md) and [airfield checks](airports.md) alongside the reproducible tests. A successful build establishes compilation. A model silhouette check cannot certify runtime colour, reflections, smooth frame delivery or terrain placement on a specific installation.
