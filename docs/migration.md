# Wildlife and seasonal travel

Ground wildlife uses the local tile frame. A seasonal route moves a band of small groups across many tiles. The nearby foraging trails of resident animals and the regional bird circuits have separate clocks.

## Illustrative routes

| Population | Outward movement | Return | Reference |
| --- | --- | --- | --- |
| Western Arctic caribou | North through Alaska in spring | South in late summer and autumn | [National Park Service](https://www.nps.gov/articles/aps-17-1-7.htm) |
| Chobe to Nxai Pan zebras | South into Botswana across the year boundary | North after the summer stay | [Naidoo and colleagues, Oryx](https://the-eis.com/elibrary/sites/default/files/downloads/literature/Naidoo%20et%20al%20%20Oryx%202014.pdf#page=4) |
| Sublette pronghorn | North in western Wyoming | South in autumn | [USGS migration atlas](https://pubs.usgs.gov/sir/2022/5008/sir20225008.pdf#page=113) |

These routes illustrate regional movements. Waypoints, group spacing and departure dates are authored for the simulation. They cannot be used to locate real animals. The cycle repeats every 365.2422 Earth days from the universal time origin. It does not depend on the computer clock. The outward and return journeys have two daily walking periods with pauses. At either destination the groups rest until the next leg.

The runtime examines only nearby rows and lanes. Each group has four to seven potential members. The roster has 151,252 possible identities in 27,515 groups. Most never become visible. One nearby tile can admit up to 16 travellers. All ground animals share the existing limit of 24 visible animals, or eight at reduced detail. Habitat, slope, tree, water, structure, lane and space-centre exclusions can reduce the number to zero.

### Damage and persistence

A loaded vessel must pass the speed and part-collider checks. EVA and slow approaches can startle animals. A confirmed impact leaves a fallen animal where it was hit for this flight. Stable route IDs prevent it from reappearing farther down the route when the tile reloads or the year repeats. A flight reset clears the record. This does not implement impacts on flying flocks.

### Brown hare

A solitary [European brown hare](https://www.wildlifetrusts.org/wildlife-explorer/mammals/brown-hare) can appear on lowland grassland in Britain and parts of continental Europe. The dark ear tips, pale underparts, short tail, raised haunches and paired hind feet use a separate ten-part rig. The animal pauses, scans, then bounds along a checked 24–40 m path. Visibility is limited to 95 m or 55 m with reduced detail. Its habitat check uses its own random stream. Hares do not displace a resident herd’s initial locations.

### Verification

The launch regression suite checks both hemispheres, the year boundary, movement continuity, group lookup and ID uniqueness. Separate offline tests exercised slope and habitat gates, culling, startle, overhead misses, inactive and trigger colliders, EVA, fast crossings, death, tile re-entry and reset. Those tests use a synthetic terrain and engine stand-ins. They do not establish flight performance or guarantee a sighting at a specific waypoint.
