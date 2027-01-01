# Helsinki

Fifty places share the standard offline destination browser, including seven park and garden studies. Search for **Helsinki** or **Helsingfors**. Try **Tuomiokirkko**, **Senatstorget**, **Oodi**, **Temppeliaukio** or **Löyly**. The place names use the game's ten interface languages. Finnish and Swedish names also work as search terms. A destination points to scenery and does not provide a runway, landing clearance or a flat spawn surface.

## Three routes

* **Senate Square to the harbour.** Face north from the Alexander II monument. The cathedral's broad steps rise from the plaza to a granite terrace. To the west, dark paving marks the former Ulrika Eleonora Church. Turn south past Sederholm House and City Hall for the market stalls, obelisk and Old Market Hall. Across the harbour are the observation wheel, floating pool and Uspenski Cathedral.
* **The station and Töölönlahti.** The clock tower and lantern bearers mark the entrance to the station. Follow the train sheds towards the sweeping timber facade at Oodi, then the music centre and Finlandia Hall. Continue north past the Winter Garden to the stadium tower.
* **The islands and parks.** Follow the white timber bridges to Seurasaari. Visit the organ pipes at Sibelius Park or the observatory at Kaivopuisto. At Suomenlinna, the church doubles as a lighthouse. King's Gate has its own destination on a separate island.

## Geometry and lighting

Each entry has an individual near model, a lower-detail outline, a local footprint and a separate damage record. The cathedral and square share one terrain sample. The terrace is part of the cathedral. The pool, landing steps and Seurasaari crossing use the waterline and their own lower structures. Park paths replace overlapping mapped paths while the harbour service lanes remain. A level check keeps elevated roads and tunnels separate.

At dusk, compare the station's clock, the upper panes of the arched window and the cooler hall behind its lanterns. Check the illuminated stonework at the cathedral against the copper domes, darker recesses and warmer glazing. The light is baked into the model's vertex data. The existing power circuit dims it on damage without a separate light object for every column.

Park paths, the timber crossing to Seurasaari, harbour paving and pool decks use a second baked light pattern. It follows the individual lamp posts and stall openings. The same power circuit controls the light on the ground. There are no extra real-time lights.

## Coverage and limitations

The [offline map](helsinki-atlas.md) covers about 62 square kilometres. Models use the map, published plans and photographs as references. Many dimensions, the exact lamp levels and the smallest ornaments are estimates. The parks depict selected areas and features within each site. Terrain, shoreline fit, lamp intensity and collision behaviour still need comparison on a graphics-capable game installation. Offline previews use simplified ambient light and a flat test surface.

## Model notes and sources

- [Nine places around the station and city centre](helsinki-centre.md)
- [Nine public buildings, venues and greenhouses](helsinki-civic.md)
- [Eight churches and chapels](helsinki-faith.md)
- [Seven park, garden and bridge sites](helsinki-parks.md)
- [Nine sites around Senate Square and the civic waterfront](helsinki-senate.md)
- [Eight harbour and island destinations](helsinki-water.md)
- [Local names and search terms](helsinki-labels.md)
- [Helsinki Cathedral at night](https://note.com/rich_dunlin6172/n/nad6ca7474249)
