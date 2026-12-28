# São Paulo–Guarulhos (SBGR / GRU)

The centre is at −23.4257366, −46.4758217. The terminal axes turn 16.8 degrees from east, with a separate −11.6 degree offset for the old domestic piers. The replacement covers Terminal 2, Terminal 3 and their 52 surveyed boarding paths. The other seven survey rows remain, including Terminal 1, the narrow roofs and freight facilities.

## Basis for the reconstruction

* [SP.PROJECT construction and completion photographs](https://spproject.com.br/projetos/aeroporto-guarulhos-tps3/) identify the ten fixed boarding corridors, the processor, concourse and parking links. Their [aerial photograph](https://spproject.com.br/wp-content/uploads/2019/01/AIG-02.jpg) is the principal reference for the seven main roof runs, three raised check-in folds, projected front canopy, hipped pier ends, glass facade and paired daylight apertures. Their [walkway photograph](https://spproject.com.br/wp-content/uploads/2019/01/AIG-24.jpg) shows exposed diagonal braces, enclosed glazing and planted roof strips at the garage crossings.
* [Revista Grandes Construções and Engecorps project architect Andrei de Mesquita](https://grandesconstrucoes.com.br/Noticias/Exibir/comeca-a-montagem-da-cobertura-do-terminal-3-do-aeroporto-internacional-de-guarulhos) describe the built aluminium roof with varying heights and angles and glass between the sections. [Hunter Douglas](https://architectural.hunterdouglas.com.br/projetos/aeroporto-internacional-de-so-paulo/) provides daylight and column photographs.
* [Jornal Z Norte's elevated photograph of the T2 pier](https://jornalznorte.com.br/geral/aeroporto-de-guarulhos-opera-com-novos-numeros-de-cabeceiras-de-pista) shows the dark membrane, pale polygonal ends, linear mechanical housings, horizontal terminal glazing and projecting centre block. The [Instituto Brasileiro de Aviação overview](https://institutoaviacao.org/wp-content/uploads/2024/01/imagem_2024-01-12_152954033-780x470.png) provides the relative profiles of the chevrons, central office building, control tower and links.
* Horizontal survey © [OpenStreetMap contributors](https://www.openstreetmap.org/copyright), ODbL 1.0. The Overpass survey dates to 2026-12-28 13:20 UTC. Key refinements include w384877902/3, w384189893, w385453418, w469684368, w469684374/5, w480959390, w779741425 and the tower pair w777586119/120.
* Eight apron polygons use the original boundary nodes, merged once to avoid double coverage by multipolygon relations. The IDs are w345135264, w345135265, w1455282849, w1455296744, w383982884, w383982886, w1455296745 and w383982882. The mesh uses y = −0.014 m. Separate service infill follows the edge of the piers and surveyed bridge axes, cut away from all eight painted aprons.

## CPU verification

The checks compile the terminal with the shared mesh builder and measure the triangles at both distances.

| Measure | Result |
| --- | ---: |
| Near / distant triangle counts | 45,809 / 3,115 |
| Degenerate faces, second-face winding errors, invalid normals | 0 |
| Maximum position error after rotating and translating the full mesh | 0.000173 m |
| T2 roof and curb coverage / intersection over union | 99.893% / 99.831% |
| T3 roof coverage / intersection over union, including projected eaves | 99.975% / 91.896% |
| Eight apron polygons combined | 233,306 m² |
| Apron boundary area overlap / T3 viaduct overlap | 99.999% / 99.633% |
| Surveyed bridge path omissions | 0 |
| Minimum full-hull separation from 10L–28R and 10R–28L runway edges | 309.1 m / 686.3 m |
| Selected side −1 taxi, apron spawn and painted apron clearance | 214.65 m / 600.35 m / 363.16 m |

The clay and vertex-colour renderings are CPU projections, with separate check-in, passenger-eye, boarding-bridge, flyby and long-distance views. The frames contain a neutral reference plane instead of surrounding scenery. They do not test in-game shader appearance or dynamic collision. Building elevations, secondary roof seams, mullion subdivision, end ramps, pavement infill, surface markings and smaller equipment are visual estimates. The tower heights use the 24.68 m and 27.45 m survey tags. There is no simulated passenger interior, active traffic or new collider.

## Forecourt planting

Four low beds occupy the Terminal 3 forecourt and Terminal 2 parking islands. Each lies at least 12.9 m from the nearest surveyed building, elevated route or canopy. The extraction does not cover every surface road. Ground exclusions take priority.
