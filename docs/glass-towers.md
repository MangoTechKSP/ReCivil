# Glass towers at dusk

## What to look for

In **Position**, search for **Three ITC**, **China Zun**, **Bank of China Tower**, **Jin Mao Tower** or **One Manhattan West**. Fly along a facade after sunset. Window lights should stay in the same suites while the walls and furniture shift behind the mullions. At a grazing angle the reflected sky should dominate. Pull back until the lamps are small. Narrow slats and furniture fade first, leaving larger patches of occupied floors.

The [six ITC buildings](xujiahui-itc.md) use different shells for the two office towers, the hotel, retail complex and earlier development phases. The upper office grilles are visible even with window lighting turned down. The outer glass, backing wall and lit window surface have different jobs. Solid spandrels and mechanical screens should stay dark.

## How the effect works

A view ray intersects an analytic room in facade coordinates. The window's texture gradients establish which side of the room to show, including mirrored elevations. One foreground depth plane gives furniture a different apparent motion from the walls. A stable suite key selects the room layout. The shader uses the projected pixel footprint to filter the window frames and blinds, and skips the room intersection when the lights are off or the room is unresolved. There is no per-room mesh, render target or light source.

The opaque facade and clear glass sample one reflected direction. The offline sky repeats in longitude and clamps at the poles. Captured sky samples and a local city probe can replace parts of that panorama. The probe uses a coarse approximation of the windows. Its images have finite resolution and refresh over several frames. It cannot reproduce every street object, aircraft, terminal or water surface. Suppressing window light during collapse leaves the time of day unchanged.

## Torre Glòries in Barcelona

The model follows the [tower operator's description](https://www.miradortorreglories.com/en/the-experience/jean-nouvel/), the [architect's project photographs](https://www.jeannouvel.com/en/projects/tour-agbar/) and the [Urban Land Institute case study](https://casestudies.uli.org/wp-content/uploads/2016/06/Agbar-Tower.pdf). A 120-column module grid wraps a tapered elliptical tube. Coloured panels, 4,400 recessed openings and a separate sun screen surround the core. The upper steel and glass shell encloses the viewing floor. The court has a water ring and two entry bridges.

The close mesh contains 173,652 triangles, including 53,632 transparent triangles. The distant mesh uses 4,918 triangles. Adjacent louvres share strips of geometry. The 26 model colours, window positions, night display and entrance details approximate the references. The survey entry retains its 144.44 m height and original orientation.

## Three skyline studies

### CITIC Tower, Beijing

Search for **China Zun** or **CITIC Tower**. The [architect's outline](https://www.kpf.com/project/citic-tower-china-zun) measures 78 m across at the foot, 54 m at the waist and 69 m at the crown. The model fits the profile with tangent arcs and uses the rib hierarchy and suspended glass described in the [design paper](https://global.ctbuh.org/resources/papers/1825-1825-Whitlock_2014_ChinaZun.pdf). Both levels preserve 128 window columns around a storey, following the [Skyscraper Museum](https://www.skyscraper.org/supertall/citic-tower/).

The close model exposes the lit inner trumpet through a separate clear layer. Above it are the equipment well, radial walks and a raised landing deck. The painted H is scenery. The distant model represents the upper glazing with one opaque surface. The lobby, roof machinery, access routes and lighting are fitted interpretations.

### Taipei 101

The [architect's project description](https://www.onenessarchitects.com/project/Taipei-101?lang=en) and [construction report, page 168](https://ws.moi.gov.tw/Download.ashx?n=Y29tcGxldGUucGRm&u=LzAwMS9VcGxvYWQvT2xkRmlsZV9BYnJpX0dvdi9yZXNlYXJjaC82NDYvMTQ0NzkyOTgzMjEucGRm#page=168) inform the stepped profile and upper levels. Look for a terrace at 390.6 m, the top occupied level at 438 m and a 448 m roof below a five-stage mast. Both meshes end at 508 m. The sloped enclosure above the occupied floors reflects the sky without displaying furniture.

The [tower's lighting programme](https://www.taipei-101.com.tw/en/lighting) inspired a seven-colour cycle. Day zero of game time starts the cycle, with red on the first evening. The shader uses local darkness and switches the coloured circuit off at 23:00 in the simulated UTC+8 time zone. Special shows, real calendar dates and holiday overrides are outside the simulation.

### The Shard, London

Search for **The Shard**. The [Renzo Piano Foundation archive](https://www.fondazionerenzopiano.org/en/project/the-shard-london-bridge-tower.pdf), [building operator](https://www.the-shard.com/about/vision) and [structural engineer](https://www.wsp.com/en-gl/projects/the-shard/) informed the separate glass planes, terraces and open steel spire. At close range there are projecting wing walls, recessed entrances, winter gardens, double-skin panels and exposed upper frames. Both meshes retain the same 7,162 room cells and reach 309.6 m. The east extension is shortened to fit the registered site. Entrance fittings, room lighting and individual spire tips are approximate.

## What changes during an impact

Local damage carries window coordinates, suite identity and circuit strength onto the clipped triangles. Intact windows keep their pattern. Falling fragments lose power. A reduced debris shell can still simplify the silhouette. A separate material table stores data for the relevant faces only. Two triangles of an indexed quad can share one record. The full-resolution collision face remains 44 bytes.

Nearby terminals, moving facility sections and remains can contribute to the street reflection. The sky and the street cube share a local coordinate frame after terrain repositioning. The system requests a new capture when a damaged section is rebuilt or settles, including later strikes on the same structure. The low-resolution cubemap updates one face at a time. Reflection changes can lag the visible event.

## Review limits

The facade tests inspect mapped window area, facing directions and power circuits in the generated meshes. They do not establish visual fidelity. Software captures use the project material functions with a simplified light model and an offline sky. Live reflection probes, cloud feedback, platform shader behaviour, transitions in flight and frame times still need review on supported game installations.
