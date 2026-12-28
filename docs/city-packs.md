# Optional city packs

Install the full ReCivil-Sol archive for all regions, or extract ReCivil-Core and any matching ReCivil-Cities archives into the KSP installation folder. Merge the GameData directories. Keep all archives on the same release version. Start with a clean ReCivil installation when switching from the full download to a subset. Back up personal settings and custom placements first.

Core includes the shared DLL, Unity asset bundle, airport catalog, [offline climate index](wilderness.md) and procedural fallback geometry. Each regional archive supplies its own high-detail landmark meshes alongside local map data. The near-tile worker checks the model ID, format, lengths, indices and SHA-256 checksum before placing a model. An absent or invalid file falls back to the authored geometry in the DLL. Distant tiles use lightweight procedural forms and skip the model files.

The six new city collections feature [London and Paris](london-paris.md), [Singapore and Tokyo](asia-harbors.md) and [Manhattan and Sydney](city-cores.md). The models use hand-authored dimensions and procedural construction. They are exterior interpretations with simplified surroundings.

Counts refer to landmark reference points inside the supplied tiles. Coverage is concentrated around points of interest and does not extend across entire metropolitan areas. Most ordinary buildings are generated from mapped footprints.

| Pack suffix | Tiles | Landmarks | Selected areas and sights |
| --- | ---: | ---: | --- |
| Americas | 178 | 65 | New York, Washington, Chicago, Toronto, Rio de Janeiro, Machu Picchu |
| China-Taiwan | 154 | 35 | Beijing palace axis, Shanghai Pudong, Guangzhou, Hong Kong, Taipei |
| Europe | 147 | 33 | London, Paris, Rome, Barcelona, Berlin, Istanbul, Moscow |
| South-Asia-Gulf-SEA | 114 | 26 | Dubai, Agra, Delhi, Singapore, Kuala Lumpur, Jakarta, Angkor Wat |
| Japan-Korea | 61 | 10 | Tokyo, Osaka, Himeji, Seoul |
| Africa-Jordan | 51 | 13 | Giza, Cairo, Cape Town, Johannesburg, El Jem, Petra |
| Oceania | 29 | 8 | Sydney, Melbourne, Auckland, Wellington |
| **Total** | **734** | **190** | |

Each region contains Models, Atlas and Cover files plus available LiDAR, Vision, Ortho and Trees layers for the same locations. The loader checks the installed Atlas before requesting online data. With streaming enabled, missing local tiles can use cached or downloaded map data. Online coverage and auxiliary layers may differ from the regional extracts. For predictable offline coverage, install the desired packs before flight.

## Release verification

Run `python tools/city_packs.py .work/ReCivil-Sol-1.3.9.zip` with Python 3.9 or newer. The splitter writes Core and seven regional archives alongside the input. It fixes ordering, timestamps and permissions, rejects corrupt models, misplaced anchors, duplicate paths and orphan layers, then reopens every output and compares each extracted file byte for byte with the full release. It only publishes the local ZIPs after checking that the combined paths exactly match the input file set.

## Landmark close-ups in 1.3.8

- **China-Taiwan** includes Taipei 101. The stepped shaft carries paired cloud scrolls, facade fins, horizontal bands and open coin medallions.
- **Americas** includes the Seattle Space Needle. Paired curved legs frame the lift rails and cars. The deck has a perimeter rail and a ribbed underside.
- **South-Asia-Gulf-SEA** includes Marina Bay Sands. Swept tower wings and high links support the long park deck with a rounded overhang, pool and terrace details.

These are original exterior meshes with simpler distant versions. The three near meshes contain 15,128, 6,540 and 10,470 triangles respectively. The counts include the separate glazing pass where present.
