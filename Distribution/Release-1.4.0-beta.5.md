# ReCivil 1.4.0-beta.5

## Glass, light and impact damage

- Shanghai's Three ITC towers have smoother petal rims and recessed light housings. The strip clears the terrace even in the valleys between petals.
- Beijing's China Zun has a new lobby and suspended glass crown with a recessed equipment well. Taipei 101 has a rebuilt observation terrace, screened plant, telescoping mast and seven-colour evening cycle. London's Shard has separate wing walls, winter gardens and an open steel spire.
- Undamaged windows on a partially fractured structure keep their mapped coordinates, suite identifier and light level. Fallen pieces disconnect from power. A second impact and the final resting pose both invalidate nearby reflections.
- The street reflection now includes nearby airport and launch facility pages. The observed sky and the local reflection share a direction across rotated facilities.
- San Francisco International and Singapore Changi have separate passenger and control tower lighting. Jewel has triangular roof gaskets, an open oculus, moving water and impact foam. The model shows the above-ground drop only.

Read the [tower study](https://github.com/MangoTechKSP/ReCivil/blob/v1.4.0-beta.5/docs/glass-towers.md) for sources and fitted details. These are architectural studies. Interiors and equipment placements are approximate.

## Installation

Use **ReCivil-Sol-1.4.0-beta.5.zip** for the complete installation. Close KSP, back up custom placements and remove the previous ReCivil folder before extracting into the game root. The archive contains one GameData/ReCivil tree for Windows, Linux and macOS. Full-scale Sol Earth, its dependencies, Harmony and ReAtmo are required. Online imagery and the native file picker require Windows. ReAtmo conflicts with the Scatterer and Environmental Visual Enhancements runtimes.

Runway and rocket pad starts remain off by default. Enable airports and pads separately in **Launch sites**. With scenery damage active, airborne planes in Japan can trigger damage within 250 m of buildings, traffic, pedestrians and trees. Yasukuni Shrine has a separate 500 m trigger. The effect can start fires.

## Validation limits

The editor and geometry tests run without a graphics device. The separate CPU shader previews use simplified lighting and the offline sky. No KSP flight, live weather, frame timing, terrain fit or on-device graphics test has been performed for this release. Interior layouts are illustrative. The lowest glass panels of the Three ITC crowns can still change their reflection abruptly at an oblique angle. Some office lights can change intensity at distance. Individual building review continues. Use a disposable save.
