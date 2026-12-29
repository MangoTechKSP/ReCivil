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

## Review limits

The facade tests inspect mapped window area, facing directions and power circuits in the generated meshes. They do not establish visual fidelity. Software captures use the project material functions with a simplified light model and an offline sky. Live reflection probes, cloud feedback, platform shader behaviour, transitions in flight and frame times still need review on supported game installations.
