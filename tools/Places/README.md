# Offline city names for ReCivil

ReCivil embeds [Places.tsv](../../src/Places/Places.tsv) in the plugin. Looking up a city in this file works entirely offline. No download, account or API key is needed to play.

The catalog contains 854 cities and populated places across 202 country and territory codes. Each row has names in 26 languages, including the ten UI languages. Some languages share the same spelling. Aliases include additional local scripts and common forms such as NYC, Peking and Dubai. The entries mark representative locations within cities. The coordinates do not identify clear landing areas.

## Sources and reuse

- [Natural Earth, populated places at 1:10m](https://www.naturalearthdata.com/downloads/10m-cultural-vectors/10m-populated-places/) supplies most names and coordinates. The [v5.1.2 GeoJSON](https://github.com/nvkelso/natural-earth-vector/blob/v5.1.2/geojson/ne_10m_populated_places.geojson) is pinned by SHA-256 in the generator. Natural Earth releases these data into the [public domain](https://www.naturalearthdata.com/about/terms-of-use/).
- [Wikidata structured data](https://www.wikidata.org/wiki/Wikidata:Licensing) supplies the P625 coordinates of the first 16 cities and the coordinates and labels for Wenchang, Jiuquan, Cape Canaveral and Cupertino. Wikidata releases its structured data under [CC0](https://creativecommons.org/publicdomain/zero/1.0/). The generator records each item ID and revision, for example [Shanghai, Q8686](https://www.wikidata.org/w/index.php?title=Q8686&oldid=2588335818).
- ReCivil supplements these names with alternative spellings, translations and local aliases. The two-letter region codes follow the source. SO and the user-assigned XK replace the two missing codes for Hargeisa and Pristina.

## Rebuild and verify

From the repository root, run `python tools/Places/build.py` with Python 3.9 or newer. This fetches the pinned Natural Earth file at build time only. Use `--source path/to/ne_10m_populated_places.geojson` to supply your own copy. Add `--check` to compare the result to the committed file without changing it.

The selection includes national capitals, world cities, places with a Natural Earth scale rank of 3 or lower, cities with a population estimate of at least one million, and selected smaller destinations. Entries without an item ID and two homonyms outside the selected destinations are skipped. The first 16 rows are featured cities. Other rows follow in alphabetical order.

The file uses UTF-8, tabs and no header. Each row stores latitude, longitude in decimal degrees, region code, English name, then language-tagged labels such as `de=Tokio` and optional search aliases such as `=NYC`. A missing alias field is valid. Coordinates use a period as decimal separator. See [the player and source notes](../../docs/places.md) for the landmark index and optional online lookup.
