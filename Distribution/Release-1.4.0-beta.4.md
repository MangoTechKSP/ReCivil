# ReCivil 1.4.0-beta.4

Fly past Three ITC in Shanghai at sunset. Look over the crown from above, then pass a bank of occupied offices. The ceiling lights, furniture and rear wall move at different rates behind the window frames. Search for **ITC**, **Torre Glòries** or **KSFO** in **Position** to find the main changes in this beta.

## Glass, light and architecture

- All six Xujiahui ITC models have revised close and distant geometry. The two taller offices have open petal crowns, recessed plant decks, grilles, fans and lit suites. Revised street entrances, canopies and the hotel screen give the lower levels a separate identity.
- The shared office shader now shows blinds, meeting rooms, desks, cabinets and partitions through nearby windows. The detail fades with projected window size. Lighting follows the building's power circuit. Glazing uses the same sky direction as the main facade, with stronger reflections at grazing angles and less opacity head-on after dark.
- Barcelona's Torre Glòries has 4,400 recessed openings, coloured cladding, grouped glass louvres, a separate dome and an observation level. The opening pattern, paint distribution and light display are visual approximations.
- San Francisco International has revised approach ramps and portal supports, sheltered shuttle stops, crossings, a new terrace treatment and more detailed shading panels, gate hoods and skylights. The exported ramps have at least 4.87 m of vertical clearance at the portals. Terrain, third-party scenery and bridge heights still need an in-game check.
- Importing a translated or rotated polygon now preserves small changes along its outline. The importer recovers normals when 32-bit arithmetic loses precision. Validation keeps additional indices in memory until it finishes. There is no fixed application triangle limit.

## Installation

Use **ReCivil-Sol-1.4.0-beta.4.zip** for the complete installation. Close KSP, back up custom placements and remove the previous ReCivil folder before extracting into the game root. The archive contains one GameData/ReCivil tree for Windows, Linux and macOS. Full-scale Sol Earth, its dependencies, Harmony and ReAtmo are required. Online imagery and the native file picker require Windows. ReAtmo conflicts with the Scatterer and Environmental Visual Enhancements runtimes.

Runway and rocket pad starts remain off by default. Enable airports and pads separately in **Launch sites**. With scenery damage active, airborne planes in Japan can trigger damage within 250 m of buildings, traffic, pedestrians and trees. Yasukuni Shrine has a separate 500 m trigger. The effect can start fires.

## Validation limits

The editor and geometry tests run without a graphics device. The separate CPU shader previews use simplified lighting and the offline sky. No KSP flight, live weather, frame timing, terrain fit or on-device graphics test has been performed for this release. Interior layouts are illustrative. Individual building review continues. Use a disposable save.
