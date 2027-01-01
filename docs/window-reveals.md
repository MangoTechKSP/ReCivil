# Window reveals on generated buildings

## Windows after dark

Distant glass preserves the lamp temperatures of neighbouring offices. The renderer combines up to four suites across two storeys, weighting their actual light output by coverage. A closed office contributes no light. A distant apartment group uses the expected brightness of its occupied windows. Once entire storeys become smaller than a pixel, each building approaches a stable average.

The close views keep the previous occupancy, blinds and room geometry. Local power loss fades both the resolved and the filtered light. Daylight checks and comparisons with the lights switched off matched the previous software renders pixel for pixel.

A software test with 1,600 office suites found that the colour correlation between resolved rooms and rooms eight pixels wide improved from 0.041 to 0.998. The mean difference during half-pixel motion decreased from 0.60 to 0.43 on the 0–255 scale in the distant office sample. Higher contrast increased the corresponding average across all scales from 1.44 to 1.47 for offices and from 0.94 to 1.02 for homes. These are sampling tests, not frame times.

At street level, window frames now sit behind the face of the wall. Looking along the street exposes the sides of the opening. Looking down exposes the sill. At night, light from the rooms follows the window frames and leaves the surrounding brick and stone dark.

## How the material works

[City.shader](https://github.com/MangoTechKSP/ReCivil/blob/v1.4.0-beta.31/Unity/Assets/City.shader) uses the existing [apartment](https://github.com/MangoTechKSP/ReCivil/blob/v1.4.0-beta.31/Unity/Assets/Materials/Apartment.png) and [classic masonry](https://github.com/MangoTechKSP/ReCivil/blob/v1.4.0-beta.31/Unity/Assets/Materials/Classic.png) sheets. Both source images measure 1,254 × 1,254 pixels. Their rows have unequal heights, and four apartment openings span two bays. The shader locates each opening in the original image and projects the view ray onto a recessed pane. The assumed depths are 14 cm for apartments and 19.5 cm for classic masonry.

The opening clips both reflected sky and interior light. The centre of the photographed bay determines occupancy, so adjacent parts of a double window share the same circuit. The sampled curtains and blinds modulate the brightness. The lot identifier, vertex power gain and global light intensity retain their original roles.

The effect applies to all walls using material kinds 1 and 2. It assumes upright walls with metre-based texture coordinates. The original material takes over gradually as the pixel footprint increases from 0.012 to 0.046 wall cells per pixel. This threshold depends on projection, viewing angle and resolution.

## Offline checks

The comparison used the same generated meshes, textures and cameras on both sides. A Direct3D 11 WARP harness ran the city surface code with preview lighting and the offline panorama. The fixtures used synthetic building plans.

| Check | Observation |
| --- | --- |
| Front elevation at night | In a native 1,920 × 1,200 frame, 92,592 of 266,933 lit pixels fell outside the measured classic window bounds before the change (34.7%). Afterward, all 149,620 lit pixels fell inside. |
| Power cut | Zero vertex gain and zero global intensity gave identical images in three views, including a building generated from a simulated satellite roof detection. |
| Subpixel motion | Both materials were sampled by day and night, at two horizontal phases half a pixel apart and 11 footprint widths. At 0.0459 cells per pixel the maximum difference between versions was one 8-bit level. All 40 comparisons at 0.0465 or above matched exactly. |
| Distant district | Day and night renders of a 437-lot district matched pixel for pixel at 1,920 × 1,200. |
| Geometry and damage | Eight near and distant fixtures covered courtyard clearance, concave plans, wall sweeps and UV alignment. All 16 partial and total collapse checks settled with finite vertex positions. |

For the first check, a pixel counted as lit if powering the wall increased any colour channel by more than 25 on an 8-bit scale. Pixel centres were projected onto the source image and tested against the measured rectangular openings. The result describes one elevation and camera. Fine sash lines can still change under subpixel motion at close range.

## Cost and limits

The change adds no geometry, draw calls or texture reads. The standalone preview pixel shader grew from 4,312 to 4,501 static instruction slots and from 26 to 27 temporary registers. The compiled branch skips the aperture calculation beyond the footprint threshold. These counts do not measure frame time on a player's GPU.

The recess is visual. Collision, courtyards and damage still follow the original building shell. A wall can still end partway through a window at a roofline or corner. Replacing either texture with a different layout requires updating the aperture coordinates in `rcMasonryBay`. The offline checks do not cover Unity's generated lighting passes, live reflections or other graphics backends.
