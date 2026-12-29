# ReCivil 1.4.0-beta.10

## Map performance, destinations and wildlife

- Map view now hides districts once and pauses visual updates for buildings, traffic, debris and dust. Physical user platforms and enabled runway and building contacts continue to follow the surface. Visual airports wait until the flight view returns before scanning again.
- Returning to unchanged scenery can reuse the Mirage night-light mask. The plugin rechecks location, building settings and damage before restoring coverage.
- Open **Destinations** to browse all 5,997 entries or search one category at a time. The list includes 2,328 building entries, 854 cities, 2,766 airports, 18 rocket pads, 17 migration routes and 14 natural landmarks. Use a name, alias, ICAO or IATA code. Opening a result leaves launch permissions unchanged.
- Elephant families, lions, lionesses, hippos and sheep use regional habitat checks. Hippos stay on dry banks. Seasonal herds can cross a loaded tile boundary.

## Installation

Use **ReCivil-Sol-1.4.0-beta.10.zip** for the complete installation. Close KSP, back up custom placements and remove the previous ReCivil folder before extracting into the game root. The archive contains one GameData/ReCivil tree for Windows, Linux and macOS. Full-scale Sol Earth, its dependencies, Harmony and ReAtmo are required. Online imagery and the native file picker require Windows. ReAtmo conflicts with the Scatterer and Environmental Visual Enhancements runtimes.

Runway and rocket pad starts remain off by default. Enable airports and pads separately in **Launch sites**. With scenery damage active, airborne planes in Japan can trigger damage within 250 m of buildings, traffic, pedestrians and trees. Yasukuni Shrine has a separate 500 m trigger. The effect can start fires.

## Validation limits

Offline tests used the production map logic with simulated Unity objects. In the visual-only test with 4,096 districts, 600 map frames produced zero district transform updates. A 4,096-pixel square Mirage mask survived 100 unchanged transitions without another raster pass or texture upload. These measurements count operations. In-game frame rates, terrain fit, real weather, graphics and controller input still need testing. Use a disposable save.
