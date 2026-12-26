"""Renders Kerem's pixelfx effects (Tools/KeremArt/fx/*.js) and puts them in the game as sprite sheets.

usage: python Tools/KeremArt/kerem_fx.py <effect> [...] | all      e.g. cast-flick
Needs Node and a pixelfx checkout next to the CTIS_GAME folder (or set PIXELFX). For each effect it copies the
sources into the checkout, runs its checks, and writes <group>/<name>.png + .meta (64 PPU, point filter,
uncompressed, wrapped into rows so it stays within Unity's 2048 px limit). The empty last frame of a one-shot is
dropped: PixelFxSprite ends by itself.
"""
import glob
import json
import os
import re
import shutil
import subprocess
import sys
from concurrent.futures import ThreadPoolExecutor

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.abspath(os.path.join(HERE, '../..'))
sys.path.insert(0, os.path.join(HERE, '..', 'GoblunaArt'))
from PIL import Image
from gob_meta import write_meta

PIXELFX = os.environ.get('PIXELFX') or os.path.abspath(os.path.join(ROOT, '../../pixelfx'))
OUT = os.path.join(ROOT, 'Assets/_Project/Art/Sprites/VFX/Kerem')
TEMPLATE = os.path.join(ROOT, 'Assets/_Project/Art/Sprites/VFX/Bahadir/InsecurePayload/infection-burst.png.meta')
MAX = 2048

# effect: group; angles = that many pre-drawn directions in one sheet (option `dir`); variants = one sheet each,
# {file name: options}; tiled = full-rect sprites, for SpriteRenderer's Tiled mode.
# of = the source file when it isn't the effect's own name; opts = options for every render.
# Not here, because the game draws them itself at the real size and angle: seize-area (Scripts/VFX/KeremSeizeArea.cs)
# and converge-preview, -pull, -line and -push (Scripts/VFX/KeremGroundFx.cs).
EFFECTS = {
    'cast-flick': dict(group='Primary'),
    'shard-bolt': dict(group='Primary', angles=16),
    'shard-pierce': dict(group='Primary', angles=16),
    'shard-shatter': dict(group='Primary'),
    'sigil': dict(group='Sigil', variants={'sigil-%d' % n: {'lit': n} for n in (1, 2, 3)}),
    'sigil-full': dict(group='Sigil'),
    'sigil-tick': dict(group='Sigil', variants={'sigil-tick-%d' % n: {'lit': n} for n in (1, 2, 3, 4)}),
    'sigil-complete': dict(group='Sigil'),
    'seize-charge': dict(group='Seize'),
    'tether': dict(group='Seize', tiled=True),
    'seize-grip': dict(group='Seize', variants={'seize-grip-' + p: {'part': p} for p in ('back', 'front', 'shadow')}),
    'seize-drag': dict(group='Seize'),
    'seize-slam': dict(group='Seize', variants={'seize-slam-' + p: {'part': p} for p in ('ground', 'front')}),
    'seize-break': dict(group='Seize'),
    'malfunction-burst': dict(group='Passive', variants={'malfunction-burst-%d' % n: {'seed': n} for n in (1, 2, 3)}),
    'recharge-tick': dict(group='Passive'),
    'spirit-birth': dict(group='Passive'),
    'spirit-fade': dict(group='Passive'),
    'spirit-idle': dict(group='Passive'),
    'spirit-dash': dict(group='Passive', angles=16),
    'spirit-hit': dict(group='Passive'),
    'spirit-renew': dict(group='Passive'),
    'arcane-cast': dict(group='Arcane', angles=16),
    'arcane-orb': dict(group='Arcane', opts={'part': 'orb'}),
    'arcane-wake': dict(group='Arcane', of='arcane-orb', opts={'part': 'wake'}, angles=16),
    'arcane-micro': dict(group='Arcane', variants={'arcane-micro-%d' % n: {'seed': n} for n in (1, 2, 3)}),
    'arcane-collapse': dict(group='Arcane'),
    'pull-streak': dict(group='Converge', angles=16),
    'converge-land': dict(group='Converge'),
    'converge-wall': dict(group='Converge'),
}


def sync():
    dst = os.path.join(PIXELFX, 'src/fx/kerem')
    os.makedirs(dst, exist_ok=True)
    for f in glob.glob(os.path.join(HERE, 'fx', '*.js')):
        shutil.copy(f, dst)


def render(name, opts=None):
    """The effect's frames as RGBA images, plus its pixelfx metadata."""
    out = os.path.join('records', '_kerem', name + ''.join('-%s' % v for v in (opts or {}).values())) # own folder: renders run side by side
    subprocess.run(['node', 'tools/render.mjs', 'kerem/' + name, '--sheet', '--max', '2', '--zoom', '1', '--out', out,
                    '--opts', json.dumps(opts or {})], cwd=PIXELFX, check=True, stdout=subprocess.DEVNULL)
    base = os.path.join(PIXELFX, out, 'kerem', name, name)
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


def write(name, group, frames, meta, tiled=False):
    w, h = frames[0].size
    cols = min(len(frames), MAX // w)
    rows = -(-len(frames) // cols)
    assert rows * h <= MAX, name + ' is too big for one sheet'
    folder = os.path.join(OUT, group)
    os.makedirs(folder, exist_ok=True)
    sheet = Image.new('RGBA', (w * cols, h * rows), (0, 0, 0, 0))
    for i, f in enumerate(frames):
        sheet.paste(f, (i % cols * w, i // cols * h))
    png = os.path.join(folder, name + '.png')
    sheet.save(png)
    ox, oy = meta['pivot']
    # the middle of the origin pixel; a tile starts exactly at its left edge
    write_meta(png, ['%s_%d' % (name, i) for i in range(len(frames))], w, h, 64, TEMPLATE,
               pivot=(0 if tiled else (ox + 0.5) / w, 1 - (oy + 0.5) / h))
    text = open(png + '.meta', encoding='utf8').read()

    def place(m):   # write_meta lays out one row; wrap it (Unity counts y from the bottom)
        i = int(m.group(1)) // w
        return 'x: %d\n        y: %d\n        width' % (i % cols * w, (rows - 1 - i // cols) * h)
    text = re.sub(r'x: (\d+)\n        y: 0\n        width', place, text)
    text = re.sub(r'filterMode: \d', 'filterMode: 0', text)
    text = re.sub(r'textureCompression: \d', 'textureCompression: 0', text)
    if tiled:
        text = re.sub(r'spriteMeshType: \d', 'spriteMeshType: 0', text)
    open(png + '.meta', 'w', encoding='utf8', newline='\n').write(text)
    print('%s: %d frames of %dx%d, %dx%d sheet, %s fps' % (name, len(frames), w, h, w * cols, h * rows, meta['fps']))


def export(name):
    e = EFFECTS[name]
    src, base = e.get('of', name), e.get('opts', {})
    subprocess.run(['node', 'tools/check.mjs', 'kerem/' + src], cwd=PIXELFX, check=True, stdout=subprocess.DEVNULL)
    if 'angles' in e:
        frames = []
        for d in range(e['angles']):
            f, meta = render(src, dict(base, dir=d))
            frames += f
        write(name, e['group'], frames, meta)
    else:
        for out, opts in e.get('variants', {name: base}).items():
            frames, meta = render(src, opts)
            write(out, e['group'], frames, meta, e.get('tiled', False))


if __name__ == '__main__':
    sync()
    with ThreadPoolExecutor(4) as pool:
        list(pool.map(export, EFFECTS if sys.argv[1:] == ['all'] else sys.argv[1:]))
    shutil.rmtree(os.path.join(PIXELFX, 'records', '_kerem'), ignore_errors=True)
