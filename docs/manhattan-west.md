# One and Two Manhattan West

## Field fit and form

Both survey centers, registered heights and floor counts are retained. Their local avenue grid is rotated −28.842 degrees from east. One, at West 33rd Street, is 303 m high with a broad bow on the eastern front. Two, at West 31st Street, is 285 m high with its curved wall facing north across the plaza. The asymmetric glass perimeter and east wall rake of Two follow the measured survey. Horizontal floor seams and mechanically screened upper and lower levels keep continuous coordinates around the bows.

The original west survey boundaries intersect the adjoining mapped buildings 433530 and 1284578 by 12.27 and 54.95 square metres. The new rear walls fit the mapped neighbours. Their wall gaps are 0.30 and 0.29 m. The full horizontal convex envelope, including outward trim and shaft fins, clears neighbours by 0.207 and 0.204 m respectively. Near office-wall intersection over union with the original survey is 98.72% and 97.24%. Nearest non-tunnel street centreline gaps to the ground-level convex envelopes are 13.80 and 13.98 m in the shipped atlas. Pedestrian paths are intentionally excluded.

One has a flared travertine core, suspended entrance lettering and clear structural glazing. Two has an oak-colored central block, tapered soffit, ten sculpted perimeter supports and a stepped threshold. Both include four revolving entrances, cast-metal trim, lighting, check-in counters, lift doors, benches, planted edges and individual street posts. Two uses four rooftop fan cells and One uses five. Both have inset mechanical decks, fan blades, intakes, ducts, braces ending on the actual parapet curve, access stairs and service booms.

The survey fixes the plan and height. The corner curves, lobby dimensions, planting, lobby relief, detailing, mechanical equipment layouts and materials are interpretations from photographs. The relief is an original geometric design. There are no interiors above the lobby. The distant versions retain the structural openings and primary massing and omit fine glazing and furniture.

## References

- The repository’s `SurveyData.cs` is the source of the rings and mark metadata. See [OpenStreetMap copyright and ODbL terms](https://www.openstreetmap.org/copyright) and the existing project attributions. The adjacent structures and road checks use the shipped ReCivil atlas.
- [SOM’s structural account of One Manhattan West](https://www.som.com/story/the-creative-engineering-behind-one-manhattan-west-2/) describes the cantilevered tower and column-free glazed base.
- [SOM’s Manhattan West development](https://www.som.com/projects/manhattan-west-development/) supplies the paired architectural and structural context.
- [The paired view and plaza by SOM at gooood](https://www.gooood.cn/one-and-two-manhattan-west-by-som.htm) informed the lower dark glass tiers and the differences between the two lobby structures.
- [Two Manhattan West, Archello](https://archello.com/project/two-manhattan-west) shows the flared exterior columns, metal reveal, curved corner glazing, steps and timber core.
- [METALOCUS photographic coverage](https://www.metalocus.es/es/noticias/la-guinda-del-pastel-two-manhattan-west-por-som) provided curtain wall and evening views.
- [Modlar’s Manhattan West entrance and plaza study](https://www.modlar.com/photos/15441/manhattan-west-plaza/) informed the glass wall fins, lettering, entry and pale travertine in One.
- The [paired skyline profile at PERE](https://www.perenews.com/brookfields-brian-kingston-were-so-much-more-than-office/) and the [aerial construction view at CoStar](https://www.costar.com/article/666797378/kpmg-to-relocate-us-headquarters-to-brookfields-two-manhattan-west) informed the rooflines, inward screens and service courts.

The photos are local visual references only. The meshes were constructed in C# from geometric primitives, without photo textures.

## CPU review

| Model | Opaque near | Glass near | Far | Invalid or duplicate opaque triangles |
| --- | ---: | ---: | ---: | ---: |
| One | 13,965 | 292 | 549 | 0 |
| Two | 18,305 | 292 | 1,237 | 0 |

The checks cover the surface area of individual triangles, normal direction, duplication, total height, glass and the clearances against 70 adjacent buildings and 88 mapped transport paths. In-game glass, illumination, ground fit and performance still need flight review.
