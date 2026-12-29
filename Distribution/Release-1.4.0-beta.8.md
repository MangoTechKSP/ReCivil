# ReCivil 1.4.0-beta.8

## Glass impacts, shopping districts and launch controls

- Small hits on modeled clear panes leave local holes, branching cracks and falling glass. The rest of the building retains its lighting and interior. Stronger impacts can fracture the structure. Repeat sweeps and optional low-speed collision meshes account for the openings.
- Visit Apple Park and the Steve Jobs Theater in Cupertino, Apple Jing’an in Shanghai, Apple Fifth Avenue and the General Motors Building in New York. In Singapore, follow the curved boardwalk to the rebuilt glass dome at Apple Marina Bay Sands. The theater and the glass cube retain their clear surfaces at distance.
- Explore Columbus Circle, ION Orchard, Times Square in Causeway Bay, K11 MUSEA, Omokado, Battersea Power Station and the Mall of the Emirates with Ski Dubai. The offline index adds localized names and search aliases.
- The first airport pages feature the 48 terminal studies. Each result shows a country code. Search for London GB, an ICAO or IATA code, or a localized name. Save airports and pads in separate favorites, jump to the beginning or end of a list and inspect a result with Enter. Selecting a row, opening a preview and saving a star do not enable any starts.
- A terrain start without a contact deck now requires land above sea level. The optional aircraft integration recognizes a ReVehicles cabin camera and exposes a read-only runway and taxi surface check. The aircraft plugin is optional.

## Installation

Use **ReCivil-Sol-1.4.0-beta.8.zip** for the complete installation. Close KSP, back up custom placements and remove the previous ReCivil folder before extracting into the game root. The archive contains one GameData/ReCivil tree for Windows, Linux and macOS. Full-scale Sol Earth, its dependencies, Harmony and ReAtmo are required. Online imagery and the native file picker require Windows. ReAtmo conflicts with the Scatterer and Environmental Visual Enhancements runtimes.

Runway and rocket pad starts remain off by default. Enable airports and pads separately in **Launch sites**. With scenery damage active, airborne planes in Japan can trigger damage within 250 m of buildings, traffic, pedestrians and trees. Yasukuni Shrine has a separate 500 m trigger. The effect can start fires.

## Validation limits

The editor and geometry tests run without a graphics device. The separate CPU shader previews use simplified lighting and the offline sky. No KSP flight, live weather, frame timing, terrain fit or on-device graphics test has been performed for this release. Interior layouts are illustrative. Narrow glass edges can still shimmer at an angle. Some distant daylight views differ slightly from the close model. Individual building review continues. Use a disposable save.
