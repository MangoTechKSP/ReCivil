# ReCivil 1.4.0-beta.12

## Forests, meadows and approach views

- Forests on measured, densely wooded hillsides follow the steepness of the ground more consistently as the slope changes direction. Tall crowns and understorey trees vary with local cover. Tropical regions have different palm mixes.
- Nearby grass now has curved blades, shaded roots and seed heads. At maximum model detail, small tufts fill gaps within 10 m of the view focus. Lowering detail below maximum removes this extra layer. Performance mode uses a smaller mesh.
- At San Francisco, compare 10L and 10R with 28L and 28R. The four ends have individual identifiers, threshold markings, chevrons and rubber deposits. Painted overruns add no usable distance. The approach guides and physical runway stay in place.
- Xichang LC-2 gains open service galleries, braced landings, new pipe runs and a more detailed travelling frame. The launch area and ground start remain separate.

## Installation

Use **ReCivil-Sol-1.4.0-beta.12.zip** for the complete installation. Close KSP, back up custom placements and remove the previous ReCivil folder before extracting into the game root. The archive contains one GameData/ReCivil tree for Windows, Linux and macOS. Full-scale Sol Earth, its dependencies, Harmony and ReAtmo are required. Online imagery and the native file picker require Windows. ReAtmo conflicts with the Scatterer and Environmental Visual Enhancements runtimes.

Runway and rocket pad starts remain off by default. Enable airports and pads separately in **Launch sites**. With scenery damage active, airborne planes in Japan can trigger damage within 250 m of buildings, traffic, pedestrians and trees. Yasukuni Shrine has a separate 500 m trigger. The effect can start fires.

## Validation limits

Seven walking-height CPU projections of a clear meadow showed 41% mean ground coverage at maximum detail, up from 6%. That density increases raw grass fragments from 0.061 to 1.537 per screen pixel before clipping and depth rejection. Twenty-nine selected mountain tiles showed mean crown cover rising from 23.36% to 29.27%. Ten timed mountain examples used about 22% more worker CPU cycles for high-detail forest generation. These measurements cannot predict in-game frame rates. Check terrain alignment, lighting and smoothness on your own graphics hardware. Airport and launch scenery is for simulation only.
