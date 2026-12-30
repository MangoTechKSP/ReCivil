# ReCivil 1.4.0-beta.17

## Seattle approaches, tower beacons and apron clearance

- Try Seattle–Tacoma from the north and south at dusk. The three parallel runways have different approach and touchdown lights. The model checks the local terrain before choosing a grade and adjusts the PAPI angles with it.
- The flight picker can show the wingspan of an active ReVehicles aircraft when you select an apron. A warning highlights potential conflicts with the surveyed terminal. Seventeen apron starts and their lead-in lines moved to give aircraft more room to taxi out.
- Night beacons on generated towers can move along the same roof edge when a neighbouring building covers them. Their timing still follows the building through detail changes.
- Forests with measured canopy cover retain a mix of warm and cool leaves as the most distant trees fade.

## Installation

Use **ReCivil-Sol-1.4.0-beta.17.zip**. With KSP closed, back up custom placements, remove the old ReCivil folder and extract the archive into the game root. The archive contains one GameData/ReCivil tree for Windows, Linux and macOS. Full-scale Sol Earth, its dependencies, Harmony and ReAtmo are required. Online imagery and the native file picker require Windows. ReAtmo conflicts with the Scatterer and Environmental Visual Enhancements runtimes.

Airport and rocket pad starts remain off by default. Enable them separately in **Launch sites**. ReVehicles is optional. With scenery damage active, airborne planes in Japan can trigger damage within 250 m of buildings, traffic, pedestrians and trees. Yasukuni Shrine has a separate 500 m trigger. The effect can start fires.

## Limits

Apron advice uses a static model and a centred aircraft outline. Check local terrain, wheel alignment, traffic and obstacles before moving. No gate reservations or automatic docking are included. On the Seattle test heightfield, 34R and both western starts still exceed the permitted terrain gap. Tall approach supports and exposed fill can be visible. Some roof lights remain obscured by nearby towers. Flight, terrain, graphics and performance still need in-game checks.
