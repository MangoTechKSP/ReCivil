"""Build a deterministic, tile-addressable offline tree cover layer from GSI PTC v1.

The source is a palette GeoTIFF. Never convert it to RGB or grayscale.
Only its palette indices are the published percent / water / missing codes.
Offline build dependencies: Python 3, NumPy and Pillow with libtiff.
"""
import argparse
from hashlib import sha256
from pathlib import Path
from struct import pack
import json
import zlib

import numpy as np
from PIL import Image

SOURCE_SIZE = (43200, 21600)
BLOCK = 120
LEVELS = np.array([0, 2, 5, 10, 16, 23, 31, 40, 49, 59, 69, 79, 89, 100], dtype=np.uint8)
WATER, MISSING = 14, 15
URL = 'https://www1.gsi.go.jp/geowww/globalmap-gsi/download/data/gm-global/gm_ve_v1.tif'


def open_ptc(path):
    # This exception to the Pillow pixel cap is scoped to the known global raster.
    previous = Image.MAX_IMAGE_PIXELS
    try:
        Image.MAX_IMAGE_PIXELS = 43200 * 21600
        im = Image.open(path)
    finally:
        Image.MAX_IMAGE_PIXELS = previous
    tags = im.tag_v2
    keys = dict((int(k), (loc, n, v)) for k, loc, n, v in np.asarray(tags[34735][4:]).reshape(-1, 4))
    if (im.size != SOURCE_SIZE or im.mode != 'P' or tags[258] != (8,)
            or keys.get(2048) != (0, 1, 4326) or keys.get(1025) != (0, 1, 1)
            or not np.allclose(tags[33550], (1/120, 1/120, 0), rtol=0, atol=1e-12)
            or not np.allclose(tags[33922], (0, 0, 0, -180, 90, 0), rtol=0, atol=1e-10)):
        raise ValueError('Expected the WGS84, north-up, pixel-as-area GSI PTC v1 grid at 30 arcseconds')
    # libtiff repeats the size check when it decodes the single-image tile.
    try:
        Image.MAX_IMAGE_PIXELS = 43200 * 21600
        im.load()
    finally:
        Image.MAX_IMAGE_PIXELS = previous
    return im


def aggregate(raw, factor):
    h, w = raw.shape
    if np.any((raw > 100) & (raw < 254)):
        raise ValueError('Unexpected PTC palette entry')
    pixels = raw.reshape(h//factor, factor, w//factor, factor)
    valid = pixels <= 100
    count = valid.sum(axis=(1, 3), dtype=np.uint8)
    total = np.where(valid, pixels, 0).sum(axis=(1, 3), dtype=np.uint16)
    # Only measured land contributes. Water is not a sample of treeless land.
    mean = total.astype(np.float32) / np.maximum(count, 1)
    boundaries = (LEVELS[1:].astype(np.float32) + LEVELS[:-1]) * 0.5
    codes = np.searchsorted(boundaries, mean, side='right').astype(np.uint8)
    water = (pixels == 254).any(axis=(1, 3))
    codes[count == 0] = np.where(water[count == 0], WATER, MISSING)
    land = count > 0
    errors = np.abs(LEVELS[codes[land]].astype(np.float32) - mean[land])
    return codes, (errors.size, float(errors.sum(dtype=np.float64)), float(errors.max(initial=0)))


def pack_block(codes):
    if np.all(codes == codes[0, 0]):
        return bytes([int(codes[0, 0])])
    packed = (codes[:, ::2] | (codes[:, 1::2] << 4)).tobytes()
    compressor = zlib.compressobj(9, zlib.DEFLATED, -15)
    return compressor.compress(packed) + compressor.flush()


def build(path, out, factor=3):
    width, height = (v // factor for v in SOURCE_SIZE)
    if factor not in (3, 4) or width % BLOCK or height % BLOCK:
        raise ValueError('Expected 3 or 4 input pixels per output axis')
    payload = bytearray()
    n = width * height // (BLOCK * BLOCK)
    header = pack('<4sHHHH', b'RCT1', width, height, BLOCK, 0)
    base = len(header) + (n + 1) * 4
    offsets = [base]
    histogram = np.zeros(256, np.uint64)
    bins = np.zeros(16, np.uint64)
    count, total_error, max_error = 0, 0., 0.
    with open_ptc(path) as im:
        for y in range(0, height, BLOCK):
            raw = np.asarray(im.crop((0, y*factor, SOURCE_SIZE[0], (y+BLOCK)*factor)))
            histogram += np.bincount(raw.ravel(), minlength=256).astype(np.uint64)
            encoded, errors = aggregate(raw, factor)
            bins += np.bincount(encoded.ravel(), minlength=16).astype(np.uint64)
            count += errors[0]
            total_error += errors[1]
            max_error = max(max_error, errors[2])
            for x in range(0, width, BLOCK):
                payload.extend(pack_block(encoded[:, x:x+BLOCK]))
                offsets.append(base + len(payload))
            if y % (10*BLOCK) == 0:
                print(f'{y//BLOCK+1}/{height//BLOCK} block rows, {len(payload):,} bytes', flush=True)
    if len(offsets) != n + 1 or histogram.sum() != np.prod(SOURCE_SIZE):
        raise ValueError('Incomplete raster')
    archive = header + pack(f'<{n+1}I', *offsets) + payload
    archive += pack('<I', zlib.adler32(archive))
    out.write_bytes(archive)
    stats = dict(source_url=URL, source_bytes=path.stat().st_size,
                 source_sha256=sha256(path.read_bytes()).hexdigest(),
                 source_histogram=histogram.tolist(), source_size=SOURCE_SIZE,
                 factor=factor, size=(width, height), levels=LEVELS.tolist()+[254, 255],
                 output_histogram=bins.tolist(), output_bytes=len(archive),
                 output_sha256=sha256(archive).hexdigest(), block_side=BLOCK,
                 land_cells=count, mean_absolute_quantization_error=total_error/count,
                 max_absolute_quantization_error=max_error)
    out.with_suffix('.json').write_text(json.dumps(stats, indent=2)+'\n', encoding='utf-8')
    print({k:v for k,v in stats.items() if 'histogram' not in k})
    return stats


if __name__ == '__main__':
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('input', type=Path)
    p.add_argument('output', type=Path)
    p.add_argument('--factor', type=int, choices=(3,4), default=3)
    args = p.parse_args()
    build(args.input, args.output, args.factor)
