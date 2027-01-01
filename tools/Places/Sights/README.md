# Landmark destinations

`src/Places/Sights.tsv` contains 1,256 destinations for navigation. It covers 1,177 sites grouped by metropolitan area in 17 cities and 79 additional ReCivil sites. Some landmarks such as Versailles, Badaling and airports lie outside the city proper. The records do not add meshes, change terrain or indicate that a site is safe to land on.

## Data and provenance

- [Wikidata](https://www.wikidata.org/wiki/Wikidata:Licensing) supplies names and [P625](https://www.wikidata.org/wiki/Property:P625) coordinates under CC0. Each Q identifier can be checked by appending it to `https://www.wikidata.org/wiki/`.
- `selection.txt` orders the manually chosen Wikidata items by city. The initial pool came from [Wikidata Query Service](https://query.wikidata.org/) proximity searches ordered by sitelink count. The final selection adds individually chosen destinations. Each row contains the city and a list of item IDs separated by a vertical bar.
- `models.txt` links 107 of these sites to [ReCivil](../../../Checks/landmarks.csv) model IDs. `LOCAL_MODELS` in `catalog.py` adds 42 destinations in Beijing, Dubai, Hong Kong, London, New York, Shanghai, Singapore and Tokyo using names and coordinates from the model manifest. `other.txt` adds 79 more sites, including the single links to Milan and Barcelona. ReCivil model coordinates take precedence to align with the installed landmark. The 50 Helsinki records use the same manifest coordinates and ten display labels from [Names.tsv](../../../GameData/ReCivil/PluginData/Names.tsv). [helsinki.tsv](helsinki.tsv) supplies model IDs, Finnish and Swedish names and pipe-separated search aliases. The generator retains identical translations under each language tag and adds the model ID and title as search keys. The Helsinki rows need no Wikidata requests. These 278 model links form one subset of the in-game index. The full model registry supplies additional positions.
- Beijing has 79 searchable destinations. All 24 modeled sites also accept the localized labels from [Names.tsv](../../../GameData/ReCivil/PluginData/Names.tsv). The former combined Drum and Bell Towers record links to the Drum Tower, while the Bell Tower has its own position. The original World Trade Center Tower III search maps to Tower 3A. Tower 3B is a separate destination.
- [The Pentagon (Q11208)](https://www.wikidata.org/wiki/Q11208) supplies multilingual labels for model `Pentagon`. For a ReCivil 1.1.1 manifest that predates this model, `catalog.py` uses the ReCivil model center at 38.871000, −77.055962. [Empire State Building (Q9188)](https://www.wikidata.org/wiki/Q9188) is linked to model `ESB` under New York. Both destinations work offline.
- `chinese.txt` and `ALIASES` in `catalog.py` supplement missing translations and common search terms. The generator uses [OpenCC](https://github.com/yichen0831/opencc-python) for simplified and traditional Chinese. Every record has English and both Chinese forms. Other language coverage varies by site. Identical aliases are stored once.
- Fields are tab-separated latitude, longitude, two-letter country or region code, English name, then `language=name` aliases. `=value` adds a search synonym and `@=city` identifies the associated city. Latitude and longitude are decimal degrees. A coordinate may reference a center, entrance or point in a larger complex.

## Rebuild

Use Python 3.10 or newer in a development environment. Run these commands from this folder in the ReCivil source tree.

```sh
python -m pip install requests opencc-python-reimplemented==0.1.7
python catalog.py build ../../../Checks/landmarks.csv
```

Only developers rebuilding the catalog need network access or Python. The generator caches responses in the ignored `cache` folder. Fresh Wikidata responses can change name variants or coordinates. The checked-in TSV is the release input. The optional `python catalog.py discover` command refreshes candidate lists for manual review without changing the selection. The build checks minimum counts, unique coordinates, city proximity, names and coverage of the ReCivil manifest.
