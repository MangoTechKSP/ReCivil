# Glass damage

Start in a disposable flight with impact damage enabled. Approach the glass pavilion at the Steve Jobs Theater or the cube on Fifth Avenue. Aim for the middle of a clear panel. A steel joint, display wall, column or opaque facade is a separate surface.

## What to look for

A low-energy strike opens a hole in the hit pane. Unequal radial cracks and short branches surround the edge. Small reflective pieces start in the pane’s plane, follow the impact and settle independently. A glass-only hit keeps the intact structure, room lights and remaining clear panels. It produces no structural dust or fire.

The continuous contact test skips the opening and continues on to other surfaces, including the opposite window. If you switch to low-speed solid contacts, the collider rebuilds around the missing glass. Reset damage to restore the shell. Hits are stored in tile coordinates for the current flight. Returning to the area restores the openings without playing the impact again.

A strike on a support or a stronger cumulative impact can switch to structural fracture. At full collapse the lit sections lose power and the existing one-generation collateral damage rule still applies. At night inspect the surviving offices as well as the debris.

## Limits

- This path requires real transparent triangles. Window grids painted on opaque walls use the existing structural response. Glass and metal joints can be close together.
- The local pane response runs while cumulative damage is below 24% of the structure’s capacity and no structural breach has begun. This is a gameplay threshold. The model does not simulate material stress or laminated glass layers.
- A structure stores four independent openings. Nearby strikes can enlarge an opening to a radius of 3.2 m. Additional hits still add structural damage. Depending on the detail setting, a local impact creates 9, 17 or 29 shard groups.
- Collision and rendering use the same spherical cut. A low-speed mesh approximates each circular intersection with a circumscribed 40-sided polygon. The opening can widen by about 0.31% of the projected radius plus 0.5 mm.
- The theater and Fifth Avenue keep a transparent outer surface at distance. Many other buildings have an opaque distant version. Revisit the near model to inspect fine damage.
- Mesh, CPU shader and collision tests do not measure KSP frame time, hardware rendering or Unity physics cooking.
