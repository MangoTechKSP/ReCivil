# Airport terminal surveys

The two source tables in `tools/airport-data` and the runtime index `GameData/ReCivil/PluginData/airports.rtm` contain adapted map data © [OpenStreetMap contributors](https://www.openstreetmap.org/copyright), distributed under the [Open Data Commons Open Database License 1.0](https://opendatacommons.org/licenses/odbl/1-0/). Keep this credit with the data and credit OpenStreetMap in the rendered product. The airport catalog and airport reference points come from [OurAirports](https://ourairports.com/data/) under its public domain dedication.

## Snapshot and limits

Seven cached [Overpass](https://overpass-api.de/) queries use OSM database snapshots dated 28 December 2026, from 11:38 to 11:52 UTC. The worldwide query selected 9,420 ways and 476 relations with [aeroway=terminal](https://wiki.openstreetmap.org/wiki/Tag:aeroway%3Dterminal). Supplementary queries covered airport buildings, mapped terminal points, limited airport boundaries and [jet bridges](https://wiki.openstreetmap.org/wiki/Tag:aeroway%3Djet_bridge). The exact queries, timestamps, input checksums, pinned [OurAirports revision](https://github.com/davidmegginson/ourairports-data/tree/7cf29349e536fcd4dc270ae90e8472df23cbf703) and output checksums are in `tools/terminal_sources.json`.

The footprint table covers 2,605 of the 2,766 catalog IDs, including 1,050 of 1,059 large airports. The remaining nine large-airport IDs are FMCZ, HEAR, HTMW, NFNA, OJAM, PTSA, USCM, VIHX and VLLB. The bridge table contains 12,466 mapped paths at 731 airports. Availability varies by mapper, region and kind of building. Terminals include cargo, charter and general aviation buildings. Segmented buildings can occupy several records. One bridge may consist of multiple OSM ways. Missing outlines, bridge sections and heights remain unknown.

Each footprint must match an airport within 7.2 km, subject to tighter runway and reference-point checks. The search includes all 48,077 active land airport IDs in the pinned reference file, including unscheduled neighbors. Where two fields compete, the extractor accepts an exact ICAO aerodrome boundary containing the record center. Conflicting explicit ICAO or IATA tags are rejected. Eighteen reviewed supplemental buildings use matching IDs and locations, ten of which also require the mapped terminal node to lie inside the building.

Ways close only at shared coordinates. Relations keep interior rings. The extractor clips overlaps against accepted buildings, removes covered duplicates and rejects footprints within 28 m of a catalog runway pavement edge. It uses a 0.35 m simplification tolerance first, with a maximum of 3.2 m for complex outlines. Polygon topology must remain valid and area must stay within 1.8%. The original snapshot used a 590-vertex outline constraint. New imports preserve the first valid tolerance regardless of point count. The final minimum pavement clearance is 31.62 m. This check uses catalog runway coordinates and widths. It cannot establish clearances to live aircraft, taxiways or local scenery.

## Additional terminal studies

The [airport catalog](airports.md#architectural-studies) links each regional study. Each study lists the parts interpreted from architectural photographs. The remaining buildings at each field use the mapped outlines when available. Landscaped beds use site-specific coordinates in the terminal frame.

## Extended outline records

In RTM1, a zero ring count, point count or roof index count introduces a signed 32-bit positive count. Extended roof records also use 32-bit indices. Ordinary records retain the compact representation and the shipped snapshot is byte-compatible. The reader rejects impossible source extents, truncated streams, invalid triangle counts and out-of-range indices.

## Table format

Both gzip streams contain UTF-8, one tab-separated row per line, LF terminators and no header. Airport IDs are exact, case-sensitive keys from field 1 of `airports.tsv`. A point is `x,z` in integer decimetres, east and north from a WGS84 anchor. The local projection uses 111,195 metres per degree north, multiplied by the cosine of the anchor latitude for east. Each row has its own anchor.

| Field | terminals.tsv.gz | bridges.tsv.gz |
| --- | --- | --- |
| 1 | Airport ID | Airport ID |
| 2 | OSM way or relation ID, with optional component suffix | OSM way ID |
| 3 | Bounding-box center latitude, degrees | Associated terminal row ID |
| 4 | Bounding-box center longitude, degrees | First point latitude, degrees |
| 5 | Recorded height in metres or 0 | First point longitude, degrees |
| 6 | Recorded above-ground levels or 0 | Recorded width in metres or 0 |
| 7 | English name, local name, reference or a dash | Space-separated path beginning at 0,0 |
| 8 | T terminal, P part or associated gate building, B closed bridge outline | |
| 9 | Space-separated rings separated from one another by a vertical bar | |
| 10 | Space-separated zero-based roof triangle indices | |

The footprint order is airport, kind, then ID. Bridge order is airport, then ID. Prefixes `w` and `r` identify OSM ways and relations. Disconnected pieces after the first append `.1`, `.2` and so on. For example, the hand-built Pudong T1 occupies `ZSPD/w41128791`, and Beijing Daxing's main terminal occupies `ZBAD/r12731810`. Avoid drawing a surveyed shell under a model of the same building.

Outlines omit the repeated end vertex. The outer ring runs clockwise in x,z and holes run counterclockwise. Triangle triples index the concatenated rings and face upward in Unity. Interior and exterior loops may share a single coordinate. The 5,382 rows contain 140,044 points, 483 holes and 130,244 roof triangles. A plain extrusion with two wall triangles per edge peaks at 5,669 triangles for LFPG. Explicit heights exist for 310 rows and level counts for 872.

Each open bridge way starts at the end nearer a mapped terminal. The extractor drops internal, directionally ambiguous, duplicate and exceptionally distant paths. It retains actual mapped endpoints. The greatest retained root gap is 62.7 m. Treat disconnected segments with care and avoid adding a boarding head to every point. Closed bridge footprints appear only in the terminal table.

## Runtime index

The installed mod reads a directory of 2,605 airport codes, reference points, offsets, lengths and 5,382 rotated building envelopes. Only nearby entries are decompressed. Every airport has an independently compressed block of footprints, courtyards, roof triangles and boarding paths. Unmapped airports retain the runway-based fallback. The index does not register launch points.

The file starts with the four ASCII bytes RTM1, a little-endian signed 32-bit airport count and a signed 32-bit directory size. Offsets are relative to the end of this directory. The encoder in `tools/build_terminal_index.py` and decoder in `src/TerminalAtlas.cs` specify the individual fields. Local positions are in decimetres. The game archive does not need either TSV file, the raw map responses or a separate city download.

## Rebuild and verify

To check the committed snapshot without downloading anything, run the following from the repository root.

```text
python tools/verify_terminals.py --terminals tools/airport-data/terminals.tsv.gz --bridges tools/airport-data/bridges.tsv.gz
python tools/build_terminal_index.py --check
dotnet run --project tools/AirfieldTests -c Release
```

The managed test builds both levels of detail for every mapped airport. It verifies the [list of 48 priority airports](https://github.com/MangoTechKSP/ReCivil/blob/v1.4.0-beta.24/Checks/airport-priorities.tsv) and checks the identities of replaced map features. To regenerate the runtime file after updating the input tables, run the index builder without the check flag.

### Recreate the source tables

Use Python 3.10 or later with Shapely 2.1 or later. The reference build used Python 3.14.7, Shapely 2.2.0, GEOS 3.14.1 and zlib-ng 1.3.1. Different GEOS or compression releases may change face order or compressed bytes. Run these commands from the repository root. Unpack the archived OSM query responses and their metadata in `.work/terminal-cache` before the first command for an exact replay. It downloads the pinned airport CSV if missing. To use current OSM data instead, add `--live` to the first command in a fresh cache directory. Live results may differ.

```text
python tools/terminal_sources.py --cache .work/terminal-cache
python tools/airport_terminals.py --world .work/terminal-cache/airports.csv --cache .work/terminal-cache --output .work/terminals.tsv.gz --logs .work/terminal-review
python tools/airport_bridges.py --world .work/terminal-cache/airports.csv --cache .work/terminal-cache --terminals .work/terminals.tsv.gz --output .work/bridges.tsv.gz
python tools/verify_terminals.py --terminals .work/terminals.tsv.gz --bridges .work/bridges.tsv.gz
```

The verifier checks field counts, sorting, IDs, winding, triangle areas, exact spatial union against each polygon including holes, runway clearance, bridge ownership and orientation, 32 major hubs and the Pudong exclusion ID. Review `missing.tsv` and `cost.tsv` in the log directory before replacing the two source tables in `tools/airport-data`.
