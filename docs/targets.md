# ReCivil 1.4 development targets

The visual ambition is to exceed the reference flight simulator in comparable low-altitude scenes. This is a target. Compare matched locations, focal lengths, sun angles, distances and weather before reporting a result. Keep CPU model previews, Unity batch validation and in-game evidence distinct.

## Current development sequence

1. Continue the visual review of the shopping districts, Apple Park and flagship stores. Verify the [glass damage response](glass-damage.md) on local impacts, heavier strikes, repairs and reloads. Confirm night lighting on both detail levels.
2. Improve the in-game controls. Keep airport groups and launch pads separate. Make enabled sites easy to find and disable. Review every page transition, the close action, narrow windows and language changes. Repeat offline landmark, airport and launch searches in multiple languages.
3. Review and refine launch infrastructure, beginning with Xichang, Kennedy, Cape Canaveral, Vandenberg and Starbase. Check grading, service structures, working tower arms, PAPI and exclusion zones around relocated space centres.
4. Expand the [tallest-building inventory](https://github.com/MangoTechKSP/ReCivil/blob/v1.4.0-beta.8/Checks/tallest.tsv) and six flagship cities. Check both members of a twin-tower complex. Continue the 48 terminal studies below.
5. Add landmark bridges, connect elevated road levels to driveable lanes, then revisit vegetation, terrain, wildlife and damage under the performance tests below.

Each batch needs a tested single archive and a numbered prerelease. Keep items open until there is evidence for both their model and their behaviour. A release date does not count as acceptance.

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

## Evidence

Use [the model register](architecture.md), [flight checks](flight-checks.md) and [airfield checks](airports.md) alongside the reproducible tests. A successful build establishes compilation. A model silhouette check cannot certify runtime colour, reflections, smooth frame delivery or terrain placement on a specific installation.
