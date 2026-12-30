# ReCivil 1.4.0-beta.11

## Map view, launch controls and night windows

- With solid buildings enabled, map view checks nearby districts in geographic coordinates. Nearby districts share a cached shortlist. Moving beyond its bounds or replacing a district forces a fresh selection. Hidden airport and launch facilities also avoid creating idle callbacks each frame. Damage waits for local coordinates to be restored on the return to flight.
- Open **Launch sites** from Destinations even with an empty result list. Airports and rocket pads have separate controls. Going back restores the search. Narrow flight windows keep the dedicated launch tab.
- The ReCam 1.0.14 release gains a shortcut to the same browser when there is room beside the existing controls. The ReCivil sidebar remains available independently.
- Close views of generated apartment and masonry facades now show recessed windows. Reflections and room light follow the openings, including uneven rows and wide bays. The extra detail fades at distance.
- Fallen herd members follow updated terrain when a district reloads. A newly flooded or protected location hides the body without respawning the animal.

## Installation

Use **ReCivil-Sol-1.4.0-beta.11.zip** for the complete installation. Close KSP, back up custom placements and remove the previous ReCivil folder before extracting into the game root. The archive contains one GameData/ReCivil tree for Windows, Linux and macOS. Full-scale Sol Earth, its dependencies, Harmony and ReAtmo are required. Online imagery and the native file picker require Windows. ReAtmo conflicts with the Scatterer and Environmental Visual Enhancements runtimes.

Runway and rocket pad starts remain off by default. Enable airports and pads separately in **Launch sites**. With scenery damage active, airborne planes in Japan can trigger damage within 250 m of buildings, traffic, pedestrians and trees. Yasukuni Shrine has a separate 500 m trigger. The effect can start fires.

## Validation limits

A synthetic London test selected 9 of 4,096 districts for closer contact checks at one position. Across 600 small movements, one full scan supplied 25 nearby candidates for the exact filter. The filter also passed 350,000 near-contact cases and 100,000 moving-window comparisons. In a separate 100,000-frame harness, the parked airport loop reduced measured managed allocations from 4,000,000 bytes to zero. A software-rendered masonry sample showed no remaining illuminated wall pixels outside the window mask. These tests do not establish in-game frame rates. Check camera input, flight physics, graphics and terrain alignment on a disposable save.
