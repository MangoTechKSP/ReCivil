# Denver International Airport

Jeppesen's mapped anchor is 39.8497790° N, 104.6738278° W. The terminal, its bridge, concourses A through C and the Westin hotel and transit centre form a single architectural model. This replaces six terminal polygons. All 244 mapped jet bridge paths remain separate. The station includes the island platform and part of the approach track. Trains and the highway interchanges are outside this model.

## Sources and interpretation

[Severud Associates, the roof engineer](https://www.severud.com/special-structures/denver-international-airport-jeppesen-terminal-roof/) gives a transverse mast spacing of 150 ft, 60 ft between rows, typical mast lengths of 88 ft and 104 ft at the taller pairs, a 210 ft valley width, an 18.29 m south glass wall and 880 ft curb canopies. [Birdair’s roof account and exterior photographs](https://www.birdair.com/birdair-portfolio/denver-international-airport/) identify 34 columns and the separate canopy rows. The model has 17 pairs on 18.288 m centres with the raised pairs at roughly one-third and two-thirds. The membrane transitions from circular collars to valley cables and scalloped edges. Four larger clerestories have their own framing. The exterior anchors, stay spacing and curvature are visual approximations. The surface is a fitted cable-and-fabric geometry, without dynamic tension analysis.

[DEN’s architectural standards](https://cdn.flydenver.com/app/uploads/2023/09/27111844/denArchitecturalDSM_Q42024.pdf#page=48) provide the terminal's 189 ft height above grade and an 84 ft centre-core atrium reference. These inform the 57.61 m highest terminal finial and 25.61 m atria. The single airport datum simplifies the local grade differences among the buildings. [DEN's A bridge description](https://www.flydenver.com/blog/discover-the-art-along-dens-a-bridge/) specifies a 365 ft free span and a width and clearance of 45 ft. These correspond to 111.25 m and 13.72 m. Both ends are supported by a built-up transition or a stepped gallery. Below the free span the aircraft path is open.

[Gensler’s exterior images](https://www.gensler.com/projects/westin-denver-international-airport) show a concave central roof, cantilevered tips and horizontal floor bands. [Anderson Mason Dale’s station photographs](https://www.amdarchitects.com/hotel-and-transit-center/) show two sweeping glass structures at different heights over the plaza and railhead, with a curved perimeter beam and diagonal support grid. [DEN's operator](https://www.flydenver.com/at-the-airport/services-and-amenities/the-westin-hotel-at-den/) confirms the curved hotel silhouette. [The airport’s sustainability page](https://www.flydenver.com/business-and-community/sustainability/green-buildings/) describes the three-storey conference glazing and adjoining open plaza. Hotel floor count and plan dimensions follow the mapped building. The 60.65 m hotel top, notch profile, overhang depth and station-shell equations are estimated from those images. The station includes large diagonal trusses, slender edge framing, an island platform, two track ends and a stairway.

The apron walls use the surveyed sawtooth and individual gate projections. [The B West expansion team](https://wsarchitect.com/dia-concourse-b-west-expansion/) documents a phased expansion. Gate-side clerestories, roof plant, framing, the ramp cab and the peaked atria are representative details. No individual gate signs or rooftop equipment layouts are claimed as measured. Interior circulation, road connections beyond the curb decks, tower operations and moving trains are outside the model.

Map data © [OpenStreetMap contributors](https://www.openstreetmap.org/copyright), [ODbL](https://opendatacommons.org/licenses/odbl/1-0/). The baseline plans come from the project’s `tools/airport-data/terminals.tsv.gz`, with `bridges.tsv.gz` for the independent paths. The additional hotel, canopy and rail polygons are from a local Overpass extract. Store OSM attribution with the project’s credits and data. Exterior photography is reference material only.

## Landscaping

[Gensler’s station view](https://www.gensler.com/projects/westin-denver-international-airport) shows low ornamental grass areas on the slopes flanking the station. After removing surveyed roads, paths, structures, railway and platform buffers, the following locations remain clear within conservative search areas. These are inferred positions on unoccupied ground. No individual OSM flower bed is asserted. Use 7–10 m radii for grasses, sparse wildflowers or low shrubs, with the separate planting layer.

| East (m) | North (m) | Minimum search clearance (m) |
| ---: | ---: | ---: |
| 57.83 | -347.83 | 19.8 |
| -59.00 | -351.00 | 21.0 |

## CPU checks and critique


| Detail | Triangles | Vertices |
| --- | ---: | ---: |
| Near | 92,861 | 190,053 |
| Far | 8,358 | 17,854 |

The isolated C# 7.3 test used the current Geometry.cs and the existing game references. It found no degenerate triangles or invalid sampled normals. Deterministic rebuilding, translations and rotation passed with a maximum position deviation of 0.00006 m. Coverage tests include all three piers, the B courtyard, hotel and bridge.

The first plan audit found 11 unclassified bridge paths. Two started inside a façade and crossed its boundary. Three started 0.79–1.55 m outside a mapped gate wall, and the remaining paths branched from those connections. The fixed vestibules now cover those gaps. The final 156 direct attachments have at most 0.232 m horizontal mismatch, and the 88 branches meet a parent within 0.067 m. All 76 A, 114 B and 54 C paths are retained. Vertical alignment must still be checked in the integrated airport.

The first colour view revealed two bridge ends unsupported at the upper floor, an overly bare conventional roof and a hotel podium masking the glass lobby. The revision adds the stepped landings, monitors and triangle-framed conference glass. Redundant repeated members were removed while retaining all mast pairs.
