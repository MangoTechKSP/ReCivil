# Mount Everest

Open **Nature** and enable **Yosemite, Yellowstone and Everest terrain**. **Mount Everest** prepares an approach from the southwest, about 2.9 km from the top and 1,700 m above the host terrain. Look northeast along the rock face toward the summit pyramid. The Position form still requires confirmation. The scene is visual. Terrain collision, radar altitude and vessel placement continue to use the planet's own terrain.

## Relief and materials

The embedded elevation grid covers 5.76 km by 5.76 km around 27.9881° N, 86.9250° E. It includes the summit ridges, the head of the Western Cwm and the South Col area. NASA's [Everest and Lhotse views](https://science.nasa.gov/earth/earth-observatory/the-eight-thousanders/) show how these features connect. The rock colors interpret the [summit limestone and north-dipping Yellow Band](https://pubs.geoscienceworld.org/gsl/jgs/article/182/1/jgs2024-118/648536/The-making-of-Mt-Everest-channel-flow-and-low). Snow pockets, broken ledges and blue ice seams are artistic details. They do not record current snow or glacier conditions.

The 30 m radar product smooths the summit. Its resampled center is 8,720.5 m. A correction to the [surveyed snow height of 8,848.86 m](https://giwmscdntwo.gov.np/media/pdf_upload/sd%20journal%202078_yvrpebb.pdf#page=73) falls quadratically to zero over the central 375 m. The displayed altitude depends on the surface of the installed planet.

The renderer samples a 49 × 49 grid at 120 m spacing and compares the elevation differences in the high shoulders and lower basins. A common height shift does not count as missing relief. Where the host already resolves the mountain, the surface can rise at most 8 cm above the sampled ground. Higher outcrops remain exposed. A coarse host receives only a bounded adjustment toward the fitted survey, with at most 2,200 m of missing relief. The correction fades over the outer 975 m into a buried edge. The terrain itself is unchanged. Differing planetary tessellation or shader displacement can still hide parts of this surface.

The near mesh has 43,264 triangles and 21,825 shared vertices. Its 30 m center joins a 60 m outer grid with split transition edges. Reduced detail uses 18,432 triangles at 60 m spacing. Both levels share the summit and perimeter. The scene adds one opaque mesh and no particle system.

## Elevation source and reproduction

The source is the [Copernicus DEM GLO-30 public 2021 release on AWS](https://registry.opendata.aws/copernicus-dem/), tiles [N27 E086](https://copernicus-dem-30m.s3.amazonaws.com/Copernicus_DSM_COG_10_N27_00_E086_00_DEM/Copernicus_DSM_COG_10_N27_00_E086_00_DEM.tif) and [N28 E086](https://copernicus-dem-30m.s3.amazonaws.com/Copernicus_DSM_COG_10_N28_00_E086_00_DEM/Copernicus_DSM_COG_10_N28_00_E086_00_DEM.tif). Both use point samples on a one arcsecond grid. The first sample is the northwest point at 86° E and 28° N or 29° N respectively.

For each of 193 rows and columns, convert the signed north and east offsets to angles on a 6,371,010 m sphere. Divide east offsets by the cosine of the center latitude as well. Offsets run from −2,880 m to +2,880 m in steps of 30 m, with the southern row first. Bilinearly interpolate the point samples across the tile boundary. Multiply by two, round to the nearest integer, difference the flattened row-major sequence from an initial zero, encode as little-endian signed 16-bit values, gzip and encode as Base64. The half-metre quantization describes storage precision. Summit correction and material detail are applied at mesh construction.

## Copernicus data notice

The [GLO-30 license](https://documentation.dataspace.copernicus.eu/APIs/SentinelHub/Data/DEM/resources/license/License-COPDEM-30.pdf) applies to the adapted elevation data. Retain these notices with the distribution.

> produced using Copernicus WorldDEM-30 © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

> The organisations in charge of the Copernicus programme by law or by delegation do not incur any liability for any use of the Copernicus WorldDEM-30.

ReCivil is an independent project and has no official endorsement from the data providers.
