# Central Helsinki offline map

The Helsinki extract covers the city centre, Seurasaari, Töölö, Kallio, the southern waterfront and Suomenlinna. Its 42 adjoining zoom-14 tiles span about 7.29 × 8.51 km, or 62.04 km², from 24.873047° to 25.004883° E and 60.130564° to 60.207075° N. Columns 9324–9329 and rows 4739–4745 each include both endpoints. The 42 vector files and 42 matching land-cover masks add 1,615,907 bytes before packaging.

All 50 landmark plots fit within this area, including parts that cross tile boundaries. Coverage describes the source data. The game fits scenery to the installed terrain. The coastline, bridge decks and fitted building bases can differ from mapped water boundaries.

## Buildings, routes and shoreline

The vector extract uses the 27 December 2026 [OpenFreeMap](https://openfreemap.org/) snapshot 20261227_080001_pt with the [© OpenMapTiles schema](https://openmaptiles.org/schema/). Map data © [OpenStreetMap contributors](https://www.openstreetmap.org/copyright). The extracted map database is distributed under [ODbL 1.0](https://opendatacommons.org/licenses/odbl/1-0/). The Finnish data include material from the National Land Survey of Finland, as described in the [contributor credits](https://www.openstreetmap.org/copyright#contributors).

Each .rcz contains a gzip-compressed vector tile. The extract retains building, transportation, landcover, landuse, water and park layers when present. A single record can group many polygons and a building may have several components or span tiles. After excluding hidden records and clipping to the tile squares, the 1,655 visible building records contain 11,815 polygon pieces. The union of these outlines covers about 5.72 km². This area includes the original footprints before landmark replacement. Mapped heights may be estimates.

The near reader accepts 9,958 transportation records. Of these, 8,390 match the surface-road or path classes and filters used before local trimming. The retained data include 169 water records, with about 30.17 km² of mapped water inside the extract. Vector features and land-cover classes have different survey dates and resolutions. Narrow piers, small islands and ornamental pools can differ between them.

## Ground masks

The masks are derived from Zanaga et al. (2022), [ESA WorldCover 10 m 2021 v200](https://doi.org/10.5281/zenodo.7254221), under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). © ESA WorldCover project 2021 / Contains modified Copernicus Sentinel data (2021) processed by ESA WorldCover consortium. The source is the [N60E024 land-cover raster](https://esa-worldcover.s3.eu-central-1.amazonaws.com/v200/2021/map/ESA_WorldCover_10m_2021_v200_N60E024_Map.tif).

Each .wc stores 256 × 256 one-byte land classes, ordered from south to north and compressed with gzip. The original classes were cropped and resampled at destination cell centres. The denser output grid does not increase the source resolution. Among 2,752,512 classified cells, 494,727 are tree cover, 65,811 grassland, 832,215 built-up and 1,342,749 permanent water. The remainder are bare or sparsely vegetated ground, wetlands and cropland. The local masks take precedence over the global wilderness fallback.

## Offline checks

All vector layers matched the source records after filtering. Every land-cover cell matched an independent lookup in the original raster blocks. An isolated test exercised the project map reader on all 42 pairs, including near and distant reads and deferred road and water loading. These checks cover data and placement extents. They do not test terrain fitting, physical contact, pedestrian routing or traffic in a running game.
