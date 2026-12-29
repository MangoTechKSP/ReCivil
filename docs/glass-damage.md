# Glass damage

Start in a disposable flight with impact damage enabled. Approach the glass pavilion at the Steve Jobs Theater or the cube on Fifth Avenue. Aim for the middle of a clear panel. A steel joint, display wall, column or opaque facade is a separate surface.

## What to look for

A low-energy strike opens an irregular hole in the hit pane. Each of the four locations uses a different orientation. Unequal radial cracks and short branches surround the edge. Small reflective pieces start in the pane’s plane, follow the impact and settle independently. A glass-only hit keeps the intact structure, room lights and remaining clear panels. It produces no structural dust or fire.

The continuous contact test skips the opening and continues on to other surfaces, including the opposite window. If you switch to low-speed solid contacts, the collider rebuilds around the missing glass. Reset damage to restore the shell. Hits are stored in tile coordinates for the current flight. Returning to the area restores the openings without playing the impact again.

A strike on a support or a stronger cumulative impact can switch to structural fracture. At full collapse the lit sections lose power and the existing one-generation collateral damage rule still applies. At night inspect the surviving offices as well as the debris.

## Limits

- This path requires real transparent triangles. Curtain walls with opaque backing still carry structural loads. A direct structural impact on a modeled glass surface can eject thin reflective shards. Steel mullions, concrete and opaque stone use solid debris. The wall classification follows the surface material, so a painted seam within a single curtain wall is part of the same surface. Glass and metal joints can be close together.
- The local pane response runs while cumulative damage is below 24% of the structure’s capacity and no structural breach has begun. This is a gameplay threshold. The model does not simulate material stress or laminated glass layers.
- A structure stores four independent openings. Nearby strikes can enlarge an opening to a radius of 3.2 m. Additional hits still add structural damage. Depending on the detail setting, a local impact creates 9, 17 or 29 shard groups.
- The opening is the union of two convex shapes cut by 14 planes each. The shader, sweep test and nearby collision mesh all use this shape. To reduce invisible obstructions from floating-point rounding, the mesh adds 0.5 mm to the clipping threshold. At a grazing angle this can produce a wider gap in the plane of the glass. The radius bounds the entire cut.
- The theater and Fifth Avenue keep a transparent outer surface at distance. Apple Marina Bay Sands and many other buildings use an opaque distant version. Revisit the near model to inspect fine damage.
- Mesh, CPU shader and collision tests do not measure KSP frame time, hardware rendering or Unity physics cooking.

## Night reflections after impact

A cached live sky or district reflection may still contain daylight immediately after a time jump. Both materials now release obsolete inputs before the next capture cooldown. Damage and power changes cancel unfinished district captures. The static panorama remains visible until six faces agree on the lighting and power state. The live image already contains the scene illumination, so it receives no second night multiplier.

Offline transition checks cover both camera materials, early returns, interrupted captures and repair. They cannot measure on-screen brightness on a particular graphics driver.
