"""Preview GIF of an effect on Kerem at his casting hand: at real speed, then slowed down.

usage: python Tools/KeremArt/kerem_fx_preview.py cast-flick <out.gif>
"""
import json
import os
import sys
from PIL import Image, ImageDraw, ImageFont
from kerem_fx import GROUPS, OUT, PIXELFX
from kerem_sprite import CELL, build

HAND = (40, 49)          # casting hand in the E facing's 64x64 cell
K, W, HGT = 6, 104, 84
FLOOR, TILE = (104, 100, 96, 255), (94, 90, 87, 255)


def scene():
    im = Image.new('RGBA', (W, HGT), FLOOR)
    d = ImageDraw.Draw(im)
    for i in range(-HGT * 2, W * 2, 32):       # 2:1 floor grid
        d.line([(i, 0), (i + HGT * 2, HGT)], fill=TILE)
        d.line([(i, HGT), (i + HGT * 2, 0)], fill=TILE)
    d.ellipse((18, 70, 52, 80), fill=(82, 78, 76, 255))
    return im


def main(name, path):
    strip = Image.open(os.path.join(OUT, GROUPS[name], name + '.png')).convert('RGBA')
    info = json.load(open(os.path.join(PIXELFX, 'records/kerem', name, name + '.json'), encoding='utf8'))['meta']['pixelfx']
    w, h = info['frameSize']
    ox, oy = info['pivot']
    at = (4, 14)
    font = ImageFont.load_default(size=18)
    frames, ms = [], []

    def add(i, label, t):
        im = scene()
        im.alpha_composite(build()['E'], at)
        if i is not None:
            layer = Image.new('RGBA', im.size, (0, 0, 0, 0))
            layer.paste(strip.crop((i * w, 0, i * w + w, h)), (at[0] + HAND[0] - ox, at[1] + HAND[1] - oy))
            im.alpha_composite(layer)
        im = im.resize((W * K, HGT * K), Image.NEAREST)
        ImageDraw.Draw(im).text((10, 8), label, fill=(24, 22, 26, 255), font=font)
        frames.append(im.convert('RGB'))
        ms.append(t)

    n = strip.width // w
    for _ in range(3):
        for i in range(n):
            add(i, 'real speed', 30)
        add(None, 'real speed', 420)
    for i in range(n):
        add(i, 'slowed down, frame %d/%d' % (i + 1, n), 350)
    add(None, 'slowed down', 500)
    frames[0].save(path, save_all=True, append_images=frames[1:], duration=ms, loop=0)
    contact = Image.new('RGB', (W * 4 * n, HGT * 4))
    for i in range(n):
        contact.paste(frames[3 * (n + 1) + i].resize((W * 4, HGT * 4), Image.NEAREST), (i * W * 4, 0))
    contact.save(os.path.splitext(path)[0] + '-frames.png')
    print(path)


if __name__ == '__main__':
    main(*sys.argv[1:3])
