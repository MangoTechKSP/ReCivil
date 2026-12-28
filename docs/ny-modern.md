# Five Manhattan landmarks

The models in `Unity/Assets/City/NYModernSet.cs` use original geometry. Reference photographs were inspected for silhouette, colour, spacing and architectural details. No photographs are distributed. Both levels of detail use the same anchor and bearing.

| Model | Photographic comparison and simplifications | Near / far triangles |
| --- | --- | --- |
| Verre | The [street-level view](https://www.53w53.com/) shows how the exposed diagrid crosses the lower glass. The [skyline view](https://www.theb1m.com/video/53w53-manhattans-modern-masterpiece) informed the stepped blades and sloping ridges. Five wedges approximate the complex crown. | 2,764 / 1,620 |
| Vessel | The [view from the plaza](https://www.markaroundtheworld.com/post/my-experience-at-new-york-city-s-iconic-vessel-ascending-the-hive-in-hudson-yards) shows the widening copper-lined flights and transparent balustrades. The well stays open. Steps simplify into ramps at distance. The stair network is a visual approximation. | 13,188 / 2,376 |
| Shed | The [exterior photograph](https://www.meer.com/es/100346-habitando-la-armonia) shows the puffy triangular membrane and exposed glazed base. The [engineering account](https://www.asce.org/publications-and-news/civil-engineering-source/civil-engineering-magazine/issues/magazine-issue/article/2020/11/sculptural-nyc-arts-center-facade-designed-to-move) describes the 120 ft shell. Wheels and rails depict the parked configuration. | 3,972 / 948 |
| NYTimes | [Aerial photography](https://www.bigcityaerials.com/) and the [architect’s project page](https://www.rpbw.com/project/the-new-york-times-building) informed the inset corners, elevated screens and mast. Grouped bands stand in for individual ceramic rods to limit aliasing. | 1,978 / 1,166 |
| WinterGarden | The [marina view](https://streeteasy.com/blog/what-to-know-about-living-in-battery-park-city/) and [front elevation](https://www.brookfieldproperties.com/en/our-properties/brookfield-place-retail-and-winter-garden-205.html) show the projecting glazed arch and recessed semicircular grille. The near model includes two rows of palm trees. | 4,584 / 1,880 |

Placement was cross-checked against [NYC building footprints](https://data.cityofnewyork.us/Housing-Development/Building-Footprints/nqwf-w8eh). The Times tower sits on the eastern half of its block. For shared footprints, separate [Shed](https://mapcarta.com/W681503639) and [Winter Garden](https://mapcarta.com/W277919050) locations identify the centres of the architectural features. Vessel uses the plaza sculpture footprint, independent of the arts centre.

The near totals include transparent surfaces. Generated near and distant heights were within 0.25 m of their configured values. Each model produced a nonempty fracture mesh in a standalone geometry test.
