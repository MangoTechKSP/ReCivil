# Structural damage

A hit can open part of a facade or trigger a complete collapse. Building envelopes, floor bays and the inner frame release on different schedules. Selected enclosed towers also have delayed core segments. The five additional examples are 20 Fenchurch Street, 122 Leadenhall Street, the Seagram Building, the W. R. Grace Building and 550 Madison Avenue.

The simulation runs in local metres. It uses steps no longer than 20 ms and limits the simulated time per rendered frame to 160 ms. Small splinters respond more strongly than concrete members to relative airflow from the same ReAtmo sample as the smoke. Missing or invalid weather data falls back to still air. The performance preset uses simple chips.

Ordinary facade panels and floor plates rotate toward the local ground plane on contact. Resting pieces sample the terrain at their corners to preserve the face shape. Irregular landmark sectors, columns and the simplified mode still use a ground clamp. Fragments cannot damage a craft or transfer loads between buildings. Unloaded districts use a fast settled reconstruction that can differ from the animated resting positions.

## Settled debris

At the highest damage setting each collapse can allocate a 33 × 33 grid with 3 m spacing, centered on its lot. Structural pieces add height to the four surrounding samples when they stop moving. Small splinters contribute no height. Later impacts sample the local depth and slope, reducing rebound and increasing friction. The layer is capped at 1.2 m and uses about 4.3 KiB of sample data per active collapse. The other two quality levels use the terrain alone.

The field approximates accumulated support. Debris can still intersect and the simulation omits pairwise fragment collisions. Tall piles, impacts between moving fragments and cross-building load transfer are outside this approximation.

## Reproducible checks

Run the Unity headless checks. The contact fixture applies identical impacts to two 24 m test buildings and sets an 18 m/s crosswind on one. It checks for downwind displacement, rigid panel edges, finite vertices, a bounded number of dust bursts and eventual sleep. It also checks paused simulation, an invalid wind sample and the reduced chip budget. Separate landmark checks create a fracture mesh for each landmark.

The [review sheet](https://github.com/MangoTechKSP/ReCivil/blob/v1.3.3/Checks/ReCivil-Fieldwork.png) uses the actual animated mesh at four times from an independent fixture. The CPU renderer omits textures, dust and fire. Rebuild the review sheets with the preview script under tools/preview.
