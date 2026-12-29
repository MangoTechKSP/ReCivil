# Office lighting and the Shanghai and Seoul skylines

## Shanghai Tower

At the lower entrance, the canopy projects over a recessed pickup lane. Follow the outside edge upwards. The outer wall rotates around a separate, roughly cylindrical occupied core. Rows of lights stop below the hollow crown. Look down through the opening for the ring, trusses, collector and central grille.

The model uses a 632 m tip, a turn of 120 degrees between the 45 m and 605 m reference plates, and a final width of about 56 percent of the lower width. The near wall has 69 main chords with two procedural panes per chord. The model follows [Gensler's design study](https://www.gensler.com/uploads/document/242/file/Shanghai_Tower_Facade_Design_Process_11_10_2011.pdf) and [the design team's comparison of panel layouts](https://global.ctbuh.org/resources/papers/download/1006-the-parametric-design-of-shanghai-towers-form-and-facade.pdf). The strengthened bands use the elevations in a [structural monitoring study](https://global.ctbuh.org/resources/papers/2326-Zhang_StructuralHealthMonitoringofShanghaiTowerConsideringTime-dependentEffects.pdf).

The [retail frontage](https://www.gensler.com/projects/shanghai-tower-retail-podium) fits inside the existing 64 m parcel. The model compresses the commercial wing. The positions of maintenance details, obstruction lights, planting and occupied rooms are estimates. The upper collector is visible through the roof. No occupied glass extends above 561 m. The close model uses 89,740 triangles and the distant model uses 6,108.

## Lotte World Tower

In Seoul, fly above the two fins and look down into the opening. The footbridge should cross open space below the tips, with access stairs at both ends. The lower facade transitions from broad, curved sides to narrow ribs at the crown. The entrance includes revolving doors.

[KPF's project photographs](https://www.kpf.com/project/lotte-world-tower), [the bridge opening](https://www.kpf.com/news/sky-bridge-opens-at-lotte-world-tower-541-meters-above-seoul), the [engineering account](https://ascelibrary.org/doi/10.1061/ciegag.0001302) and the [architectural lighting supplier](https://www.martin.com/en-US/news/lotte-world-tower-in-south-korea-takes-illumination-to-new-heights-with-martin-by-harman) guide the form. The model reaches 555 m, with the crossing at 541 m. It uses one fixed lighting arrangement. The crossing supports, entrance fit-out and room layouts are estimates. The near and far models have 72,424 and 9,500 triangles respectively.

## Upright room coordinates

Some glazing used the right material, but reversing the winding to make its normal point outside also rotated the room behind it. The affected panels could show an entire bank of offices sideways. The fix carries the window coordinates with each physical corner through that change of order. The mesh audit measures the direction in which the vertical room coordinate rises on the wall. It also checks that room coordinates, light gain and the variation seed survive a fracture.

The following values are approximate areas of affected, nearly vertical powered glazing in the **close model**. They refer to model triangles, not to measured glass areas on the real buildings.

| Building | Previous area | Area after correction |
| --- | ---: | ---: |
| Burj Khalifa | 107,823 m² | 0 m² |
| One World Trade Center | 32,999 m² | 0 m² |
| Jumeirah Emirates Towers Hotel | 22,819 m² | 0 m² |
| Emirates Office Tower | 21,757 m² | 0 m² |
| Burj Al Arab | 17,466 m² | 0 m² |
| The Boulevard at Emirates Towers | 1,246 m² | 0 m² |

The [Dubai models](dubai-towers.md) retain independent plant, atrium and roof materials. Burj Khalifa uses reflective service glass above its high louvre bank. The boundary and the room count at Burj Al Arab are estimates. Near and distant occupied floors now share the same vertical origin. The tests do not measure live reflection probes, weather, view-dependent shimmer or frame time.
