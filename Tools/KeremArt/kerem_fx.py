"""Renders Kerem's pixelfx effects (Tools/KeremArt/fx/*.js) and puts them in the game as sprite strips.

usage: python Tools/KeremArt/kerem_fx.py <effect> [...]      e.g. cast-flick
Needs Node and a pixelfx checkout next to the CTIS_GAME folder (or set PIXELFX). For each effect it copies the
sources into the checkout, runs its checks, and writes <group>/<effect>.png + .meta (64 PPU, point filter,
uncompressed). The empty last frame of a one-shot is dropped: PixelFxSprite ends by itself.
"""
import glob
import json
import os
import re
import shutil
import subprocess
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.abspath(os.path.join(HERE, '../..'))
sys.path.insert(0, os.path.join(HERE, '..', 'GoblunaArt'))
from PIL import Image
from gob_meta import write_meta

PIXELFX = os.environ.get('PIXELFX') or os.path.abspath(os.path.join(ROOT, '../../pixelfx'))
OUT = os.path.join(ROOT, 'Assets/_Project/Art/Sprites/VFX/Kerem')
TEMPLATE = os.path.join(ROOT, 'Assets/_Project/Art/Sprites/VFX/Bahadir/InsecurePayload/infection-burst.png.meta')
GROUPS = {'cast-flick': 'Primary'}


def render(name):
    """The effect's frames as RGBA images, plus its pixelfx metadata."""
    dst = os.path.join(PIXELFX, 'src/fx/kerem')
    os.makedirs(dst, exist_ok=True)
    for f in glob.glob(os.path.join(HERE, 'fx', '*.js')):
        shutil.copy(f, dst)
    fx = 'kerem/' + name
    subprocess.run(['node', 'tools/check.mjs', fx], cwd=PIXELFX, check=True)
    subprocess.run(['node', 'tools/render.mjs', fx, '--sheet', '--all', '--zoom', '6'], cwd=PIXELFX, check=True)
    base = os.path.join(PIXELFX, 'records/kerem', name, name)
    data = json.load(open(base + '.json', encoding='utf8'))
    sheet = Image.open(base + '.png').convert('RGBA')
    frames = []
    for f in data['frames']:
        r = f['frame']
        frames.append(sheet.crop((r['x'], r['y'], r['x'] + r['w'], r['y'] + r['h'])))
    if not data['meta']['pixelfx']['loop']:
        assert frames[-1].getbbox() is None, name + ' does not end empty'
        frames.pop()
    return frames, data['meta']['pixelfx']


def export(name):
    frames, meta = render(name)
    w, h = frames[0].size
    folder = os.path.join(OUT, GROUPS[name])
    os.makedirs(folder, exist_ok=True)
    strip = Image.new('RGBA', (w * len(frames), h), (0, 0, 0, 0))
    for i, f in enumerate(frames):
        strip.paste(f, (i * w, 0))
    png = os.path.join(folder, name + '.png')
    strip.save(png)
    ox, oy = meta['pivot']
    write_meta(png, ['%s_%d' % (name, i) for i in range(len(frames))], w, h, 64, TEMPLATE,
               pivot=((ox + 0.5) / w, 1 - (oy + 0.5) / h))   # the middle of the origin pixel
    text = open(png + '.meta', encoding='utf8').read()
    text = re.sub(r'filterMode: \d', 'filterMode: 0', text)
    text = re.sub(r'textureCompression: \d', 'textureCompression: 0', text)
    open(png + '.meta', 'w', encoding='utf8', newline='\n').write(text)
    print('%s: %d frames of %dx%d at %s fps -> %s' % (name, len(frames), w, h, meta['fps'], png))


if __name__ == '__main__':
    for n in sys.argv[1:]:
        export(n)
