# ReCivil 1.4.0-beta.20

## A steadier night skyline

- Fly past Bangkok or Dubai at dusk. A high-rise split across two map tiles could appear to flash twice. The lamps now share a two-second clock across a matching boundary.
- Watch a distant red beacon as the camera pans. Very small lights now spread their energy over neighbouring pixels instead of blinking out between samples.
- Approach Schiphol 06 or 24. The thresholds, lights and optional start positions now follow the published ends projected onto the model's contact surface.
- Compare the colour of distant trees with those nearby in Pudong and on the Florida Space Coast. Both ends of the palette remain visible farther away. A local slope check also removes misplaced trees along steep ridges in Yosemite and the Olympic Peninsula.

## Installation

Use **ReCivil-Sol-1.4.0-beta.20.zip**. With KSP closed, back up custom placements, remove the old ReCivil folder and extract the archive into the game root. The archive contains one GameData/ReCivil tree for Windows, Linux and macOS. Full-scale Sol Earth, its dependencies, Harmony and ReAtmo are required. Online imagery and the native file picker require Windows. ReAtmo conflicts with the Scatterer and Environmental Visual Enhancements runtimes.

Airport and rocket pad starts remain off by default. Enable them separately in **Launch sites**. ReVehicles is optional. With scenery damage active, airborne planes in Japan can trigger damage within 250 m of buildings, traffic, pedestrians and trees. Yasukuni Shrine has a separate 500 m trigger. The effect can start fires.

## Limits

These are artistic approximations. Map data can split a building into separate damage owners. Terrain can obscure individual lights. Runway 27 at Schiphol still uses a protected corridor that can interrupt roads. Start availability depends on local ground clearance. Validation covers offline geometry, CPU sampling and headless Unity builds. In-flight appearance, performance and physics still need a graphics-capable installation.
