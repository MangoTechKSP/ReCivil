ReCivilPhoto is an optional local photo search helper.

Install the complete ReCivilPhoto folder next to GameData. Keep the bundled libraries outside GameData. Start the helper from ReCivil or run ReCivilPhoto.exe and select a PNG, JPEG, WebP, BMP or TIFF file. The shorter edge must be at least 16 pixels. The longer edge must not exceed 32,768 pixels and the total image size must not exceed 48 megapixels.

Crop excess sky, black borders and interface panels. The model compares local images against the landmark index and exits after the search. A score ranks candidates and does not express statistical confidence. Confirm a match manually. Night views, similar buildings and extreme close-ups may yield false matches.

See the project README for build instructions. The core distribution does not include the helper or its model weights.
