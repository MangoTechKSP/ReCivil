"""Convert the CC BY 4.0 Beck et al. climate classes to row runs.

Source, credits and reproduction instructions are in docs/wilderness.md.
No interpolation or new observations are added.
"""
import hashlib
import struct
import sys
from pathlib import Path

from PIL import Image

SOURCE = '2ca4998bd1acc647eafe9d9838017453a295e6cc4a6e83dfeec1aecde722abdb'


def encode(path):
    if hashlib.sha256(path.read_bytes()).hexdigest() != SOURCE:
        raise ValueError('The 1991-2020 climate raster differs from the reference file')
    with Image.open(path) as layer:
        if layer.size != (4096, 4096) or layer.mode != 'L':
            raise ValueError('Unexpected climate grid')
        pixels = layer.tobytes()
    blob = bytearray(b'RCC1')
    for start in range(0, len(pixels), 4096):
        row = pixels[start:start + 4096]
        code = row[0]
        for i, value in enumerate(row):
            if value != code:
                blob.extend(struct.pack('<HB', i, code))
                code = value
        blob.extend(struct.pack('<HB', 4096, code))
    return blob


if __name__ == '__main__':
    dest = Path(__file__).resolve().parents[1] / 'GameData/ReCivil/PluginData/climate.rcc'
    data = encode(Path(sys.argv[1]))
    dest.write_bytes(data)
    print(len(data), hashlib.sha256(data).hexdigest())
