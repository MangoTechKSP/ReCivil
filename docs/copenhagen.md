# Copenhagen Kastrup (EKCH)

Copenhagen has several generations of terminal architecture in one airfield. Terminal 3 uses two curved, tapering roof leaves with a glazed seam, a row of external wind braces and pointed station end. Terminal 2 has three rows of tall pyramids above its eastern hall and a lower field of skylights towards Pier A. The historic Vilhelm Lauritzen terminal retains its separate site, curved west wing, wavy entrance roof, rooftop lookout and windsock. Tower Syd has a flat base building, tapered concrete stem and a rounded triangular, two-level cab. The operating tower reaches 72 m.

The passenger concourses follow the mapped plan, including the turn in Pier C, the glazed link to E and the narrow CPH Go hall. The model includes 41 individual passenger bridges. Eight at Pier B use surveyed bridge endpoints. The other 33 use the mapped piers, gates and aircraft stand alignments as guides. Cab positions, façade modules, finishes, signs and most local heights are interpretations. The model represents the surveyed configuration and omits the planned Terminal 3 expansion.

## Sources

Plans, bridge endpoints and road alignments are adapted from [OpenStreetMap contributors](https://www.openstreetmap.org/copyright) under ODbL 1.0. Selected features include [Terminal 3](https://www.openstreetmap.org/relation/21036258), [Terminal 2](https://www.openstreetmap.org/way/702120960), [the historic terminal](https://www.openstreetmap.org/relation/2956891), [Tower Syd](https://www.openstreetmap.org/way/473064747) and the [base building](https://www.openstreetmap.org/way/288759993). The C# plan tables identify the associated survey features.

Vilhelm Lauritzen Architects documents the [Terminal 3 structure](https://vilhelmlauritzen.com/project/terminal-3-koebenhavns-lufthavn/), [Terminal 2 lighting](https://vilhelmlauritzen.com/project/terminal-2), [Pier E](https://vilhelmlauritzen.com/project/finger-e-koebenhavns-lufthavn), [1939 terminal and relocation](https://vilhelmlauritzen.com/collection-of-projects/the-vilhelm-lauritzen-terminal-copenhagen-airport/) and [operating tower](https://vilhelmlauritzen.com/project/kontroltaarn-koebenhavns-lufthavn/). The design study also used exterior photographs of the station roof, historic façades, tower and apron. The runtime model uses authored geometry and colours with no embedded photographs.

## Placement and clearance

The two outlying buildings have separate ground samples. No custom vehicle deck is needed here. The station crossing remains open for the two carriageways of Lufthavnsboulevarden. The glass station canopies rise over the short service bridges across the railway trench.

A CPU build yielded 112,736 near and 16,765 far triangles. Height-clipped mesh sweeps across the mapped vehicle roads detected no overlap in a 4.55 m high vehicle envelope at either detail level. The station crossing retained at least 6.10 m of nominal headroom, and the raised canopies left 5.52 m above the service bridge decks. The nearest projected gap to the surveyed edge of taxiway F3 was 13.0 m, and the gap to runway 12/30 was 116.72 m. These checks use surveyed positions, the road renderer’s class widths and nominal levels before local terrain displacement.
