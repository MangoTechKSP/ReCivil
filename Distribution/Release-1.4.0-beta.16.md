# ReCivil 1.4.0-beta.16

## Changi, Charles de Gaulle and meadow coverage

- Singapore Changi has three individual runway layouts, with the displaced 20R threshold, stepped centre-runway screens, five CAT II approach patterns and a CAT I approach on 20R.
- Paris Charles de Gaulle has four runway layouts and eight PAPI profiles. During the simulated segregated operation the outer approach and touchdown lights are on. Their inner counterparts remain dark. Threshold, end, edge and centreline lights remain in use.
- The new meadow fans spread grass across gaps and follow crests more closely. In 192 paired software views, 187 showed greater coverage with the same geometry counts. More blades survive the alpha test, so GPU cost needs checking.
- Nearby grass reuses local placement calculations across frames. Terrain changes invalidate the cached results. Exclusions and burn masks remain live.
- The obstruction light on the Al Faisaliah Centre now sits on the central cap, clear of the converging braces in level views. The supports can still obscure the light from below.

## Installation

Use **ReCivil-Sol-1.4.0-beta.16.zip** for the complete installation. Close KSP, back up custom placements and remove the previous ReCivil folder before extracting into the game root. The archive contains one GameData/ReCivil tree for Windows, Linux and macOS. Full-scale Sol Earth, its dependencies, Harmony and ReAtmo are required. Online imagery and the native file picker require Windows. ReAtmo conflicts with the Scatterer and Environmental Visual Enhancements runtimes.

Runway and rocket pad starts remain off by default. Enable airports and pads separately in **Launch sites**. With scenery damage active, airborne planes in Japan can trigger damage within 250 m of buildings, traffic, pedestrians and trees. Yasukuni Shrine has a separate 500 m trigger. The effect can start fires.

## Validation limits

The catalogue covers 1,489 PAPI ends. The model uses permanent installations and does not enforce temporary closures. The 26R support surface at Paris extends about 74 m into the depicted overrun. A sharp terrain step can still hide a light near 02R at Singapore. Do not use the scenery for navigation.

The installation does not add gate departures. Ordinary apron starts are independent of mapped boarding bridges. In-game lighting, wheel interactions, live terrain and frame rates remain unverified.
