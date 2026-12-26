"""Previews for Kerem's sprite: a big contact sheet and a turnaround GIF beside the other actors at 1:1 pixel scale.

usage: python Tools/KeremArt/kerem_preview.py <out_dir>
"""
import glob
import os
import sys
from PIL import Image, ImageDraw, ImageFont
from kerem_sprite import CELL, build

ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '../..'))
SPR = os.path.join(ROOT, 'Assets/_Project/Art/Sprites')
BG = (112, 108, 104, 255)


def scaled(im, k):
    return im.resize((im.width * k, im.height * k), Image.NEAREST)


def contact(views, path, k=8):
    out = Image.new('RGBA', (CELL * 4 * k, CELL * k), BG)
    for i, key in enumerate('SENW'):
        out.alpha_composite(scaled(views[key], k), (i * CELL * k, 0))
    out.save(path)


def lineup_gif(views, path, k=5):
    gob = Image.open(os.path.join(SPR, 'Hero/Gobluna/Gobluna_rotations_4dir.png')).convert('RGBA')
    bah = Image.open(glob.glob(os.path.join(SPR, 'Hero/*/bahadir.png'))[0]).convert('RGBA')
    grunt = Image.open(os.path.join(SPR, 'Enemies/The Grunt/south.png')).convert('RGBA')
    cells = {'S': (0, 0), 'E': (64, 0), 'N': (0, 64), 'W': (64, 64)}
    frames = []
    for key in 'SENW':
        f = Image.new('RGBA', (232, 82), BG)
        d = ImageDraw.Draw(f)
        d.ellipse((10, 70, 56, 80), fill=(92, 88, 86, 255))
        f.alpha_composite(views[key], (1, 14))
        for n, other in enumerate((gob, bah)):
            x, y = cells[key]
            f.alpha_composite(other.crop((x, y, x + 64, y + 64)), (62 + n * 52, 14))
        f.alpha_composite(grunt, (166, 18))
        big = scaled(f, k)
        t = ImageDraw.Draw(big)
        font = ImageFont.load_default(size=20)
        for x, name in ((33, 'Kerem  ' + key), (94, 'Gobluna'), (146, 'Bahadir'), (200, 'Grunt')):
            t.text((x * k - 36, 10), name, fill=(20, 18, 22, 255), font=font)
        frames.append(big.convert('P', palette=Image.ADAPTIVE, colors=128))
    frames[0].save(path, save_all=True, append_images=frames[1:], duration=900, loop=0, disposal=2)


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    v = build()
    contact(v, os.path.join(out, 'kerem_contact.png'))
    lineup_gif(v, os.path.join(out, 'kerem_turnaround.gif'))
    print('ok')
