"""Writes Kerem's 4-facing sheet and its Unity .meta (point filter, uncompressed, 64 PPU) into the Hero folder."""
import os
import re
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(HERE, '..', 'GoblunaArt'))
sys.path.insert(0, HERE)
from gob_meta import write_meta
from kerem_sprite import CELL, build, sheet

ROOT = os.path.abspath(os.path.join(HERE, '../..'))
OUT = os.path.join(ROOT, 'Assets/_Project/Art/Sprites/Hero/Kerem')
TEMPLATE = os.path.join(ROOT, 'Assets/_Project/Art/Sprites/VFX/Bahadir/InsecurePayload/infection-burst.png.meta')
NAME = 'Kerem_rotations_4dir'
# Unity rect origins (bottom-left), same order as Gobluna's sheet: _0 = S, _1 = E, _2 = N, _3 = W
RECTS = [(0, CELL), (CELL, CELL), (0, 0), (CELL, 0)]


def main():
    os.makedirs(OUT, exist_ok=True)
    png = os.path.join(OUT, NAME + '.png')
    sheet(build()).save(png)
    write_meta(png, ['%s_%d' % (NAME, i) for i in range(4)], CELL, CELL, 64, TEMPLATE, custom_pivot=False)
    meta = png + '.meta'
    text = open(meta, encoding='utf8').read()
    spots = iter(RECTS)
    text = re.sub(r'x: \d+\n        y: 0\n', lambda m: 'x: %d\n        y: %d\n' % next(spots), text)
    text = re.sub(r'filterMode: \d', 'filterMode: 0', text)
    text = re.sub(r'textureCompression: \d', 'textureCompression: 0', text)
    open(meta, 'w', encoding='utf8', newline='\n').write(text)
    print(png)


if __name__ == '__main__':
    main()
