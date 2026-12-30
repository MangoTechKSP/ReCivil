# ReCivil 1.4.0-beta.15

## Night approaches

- Look for red obstruction lights above tall buildings at dusk. Lights on one tower flash together every two seconds. Neighbouring buildings have independent timing. The lights use the city mesh and shader, with no per-lamp scripts.
- The flight panel suspends automatic layout while hidden or in map view. Reopening waits for a fresh layout before drawing the window.
- New York JFK has individual lighting, pavement and optical limits for its four intersecting runways. Hong Kong has three distinct strips, six approach arrays and corrected centre runway starts. Wheel support now follows both arrow-marked extensions of 07C/25C.
- Six apron starts too close to mapped terminal walls have been removed. All runway choices remain available. The other 2,655 apron starts are generic positions. Check clearance for your aircraft.
- A small ground reservation no longer thins an entire forest tile. Mountain canopy fills additional gaps and grass fans waste fewer samples below the surface.

## Installation

Use **ReCivil-Sol-1.4.0-beta.15.zip** for the complete installation. Close KSP, back up custom placements and remove the previous ReCivil folder before extracting into the game root. The archive contains one GameData/ReCivil tree for Windows, Linux and macOS. Full-scale Sol Earth, its dependencies, Harmony and ReAtmo are required. Online imagery and the native file picker require Windows. ReAtmo conflicts with the Scatterer and Environmental Visual Enhancements runtimes.

Runway and rocket pad starts remain off by default. Enable airports and pads separately in **Launch sites**. With scenery damage active, airborne planes in Japan can trigger damage within 250 m of buildings, traffic, pedestrians and trees. Yasukuni Shrine has a separate 500 m trigger. The effect can start fires.

## Validation limits

Unity headless checks covered 734 tiles. Offline tests covered 3,782 runway pairs, 64,570 directional fixtures across 23 strips in both orientations and two detail levels, 52,308 PAPI lenses and nine towers in near, distant and simulated packed views. New York omits remote lead-in lights. Hong Kong retains a small lateral offset and possible terrain penetration near 25C. Scenery is unsuitable for navigation.

Game lighting, wheel contact, frame times and live terrain remain unverified. The timed beacons are a visual approximation.
