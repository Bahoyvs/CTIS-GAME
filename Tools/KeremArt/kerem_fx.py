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
# {file name: options}; tiled = full-rect sprites, for SpriteRenderer's Tiled mode; packed = every frame cut to what is drawn
# in it, each with its own pivot (for the big ones).
# ui = for the HUD: full-rect sprites, frames that don't move stored once, `size` crops the canvas to its middle;
# cursor = drawn twice as big (32x32, what the system cursor takes) and readable, KeremHud cuts it up.
# of = the source file when it isn't the effect's own name; opts = options for every render.
# Not here, because the game draws them itself at the real size and angle: seize-area (Scripts/VFX/KeremSeizeArea.cs)
# and converge-preview, -pull, -line, -push and -sweep, sing-streak and sing-shock (Scripts/VFX/KeremGroundFx.cs).
UI = '../../UI/Kerem' # groups are folders under OUT
EFFECTS = {
    'icon': dict(group='../../UI/Icons/Kerem', ui=True, variants=dict(
        {'icon-' + w: {'which': w} for w in ('primary', 'seize', 'arcane', 'converge', 'ult', 'nova')},
        **{'icon-passive': {'which': 'passive', 'size': 50}})),
    'ui-charge': dict(group=UI, ui=True, variants={'ui-charge-' + s: {'shape': s} for s in ('orb', 'diamond')}),
    'ui-sing-bar': dict(group=UI, ui=True, variants={'ui-sing-bar-' + p: {'part': p} for p in ('frame', 'fill', 'tip', 'full')}),
    'cursor': dict(group=UI, ui=True, cursor=True, variants={'cursor-' + p: {'part': p} for p in ('aim', 'claw')}),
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
    'arcane-orb': dict(group='Arcane', angles=16),
    'arcane-smoke': dict(group='Arcane', variants={'arcane-smoke-%d' % n: {'seed': n} for n in (1, 2, 3, 4, 5)}),
    'arcane-micro': dict(group='Arcane', variants={'arcane-micro-%d' % n: {'seed': n} for n in (1, 2, 3)}),
    'arcane-collapse': dict(group='Arcane'),
    'pull-streak': dict(group='Converge', angles=16),
    'converge-land': dict(group='Converge'),
    'converge-wall': dict(group='Converge'),
    'sing-target': dict(group='Singularity'),
    'sing-takeoff': dict(group='Singularity', packed=True),
    'sing-pyre': dict(group='Singularity'),
    'sing-pyre-out': dict(group='Singularity'),
    'ignite': dict(group='Singularity'),
    'sing-impact': dict(group='Singularity', packed=True, variants={'sing-impact-' + p: {'part': p} for p in ('ground', 'front')}),
    'sing-ascend': dict(group='Singularity', packed=True),
    'sing-aura': dict(group='Singularity', variants={'sing-aura-' + p: {'part': p} for p in ('back', 'front')}),
    'burn-trace-thin': dict(group='Singularity', variants={'burn-trace-thin-%d' % n: {'seed': n} for n in (1, 2, 3)}),
    'burn-trace-medium': dict(group='Singularity', variants={'burn-trace-medium-%d' % n: {'seed': n} for n in (1, 2, 3)}),
    'burn-trace-patch': dict(group='Singularity', variants={'burn-trace-patch-%d' % n: {'seed': n} for n in (1, 2)}),
    'sing-overlay-bolt': dict(group='Singularity', of='sing-overlay', opts={'on': 'bolt'}, angles=16, packed=True),
    'sing-overlay-orb': dict(group='Singularity', of='sing-overlay', opts={'on': 'orb'}, angles=16, packed=True),
    'sing-ready': dict(group='Singularity'),
    'sing-ready-glint': dict(group='Singularity'),
    'sing-gather': dict(group='Singularity', packed=True, variants={'sing-gather-' + p: {'part': p} for p in ('ground', 'front')}),
    'sing-nova': dict(group='Singularity', packed=True, variants={'sing-nova-' + p: {'part': p} for p in ('ground', 'front')}),
    'sing-end': dict(group='Singularity'),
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


def write(name, group, frames, meta, tiled=False, cursor=False):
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
               pivot=(0 if tiled and group not in (UI, EFFECTS['icon']['group']) else (ox + 0.5) / w, 1 - (oy + 0.5) / h))
    text = open(png + '.meta', encoding='utf8').read()

    def place(m):   # write_meta lays out one row; wrap it (Unity counts y from the bottom)
        i = int(m.group(1)) // w
        return 'x: %d\n        y: %d\n        width' % (i % cols * w, (rows - 1 - i // cols) * h)
    text = re.sub(r'x: (\d+)\n        y: 0\n        width', place, text)
    text = re.sub(r'filterMode: \d', 'filterMode: 0', text)
    text = re.sub(r'textureCompression: \d', 'textureCompression: 0', text)
    if tiled:
        text = re.sub(r'spriteMeshType: \d', 'spriteMeshType: 0', text)
    if cursor:
        text = re.sub(r'isReadable: \d', 'isReadable: 1', text)
    open(png + '.meta', 'w', encoding='utf8', newline='\n').write(text)
    print('%s: %d frames of %dx%d, %dx%d sheet, %s fps' % (name, len(frames), w, h, w * cols, h * rows, meta['fps']))


def write_packed(name, group, frames, meta):
    """Like write(), but every frame is cut to its drawn pixels and they are laid out in shelves, tallest first."""
    ox, oy = meta['pivot']
    boxes = [f.getbbox() or (ox, oy, ox + 1, oy + 1) for f in frames]
    order = sorted(range(len(frames)), key=lambda i: boxes[i][1] - boxes[i][3])
    area = sum((b[2] - b[0] + 2) * (b[3] - b[1] + 2) for b in boxes)
    width = min(MAX, max(max(b[2] - b[0] for b in boxes) + 2, int(area ** 0.5 * 1.08)))
    at, x, y, shelf = {}, 0, 0, 0
    for i in order:
        w, h = boxes[i][2] - boxes[i][0], boxes[i][3] - boxes[i][1]
        if x + w > width:
            x, y, shelf = 0, y + shelf + 2, 0
        at[i] = (x, y)
        x, shelf = x + w + 2, max(shelf, h)
    height = y + shelf
    assert height <= MAX, name + ' is too big for one sheet'
    folder = os.path.join(OUT, group)
    os.makedirs(folder, exist_ok=True)
    sheet = Image.new('RGBA', (width, height), (0, 0, 0, 0))
    for i, f in enumerate(frames):
        sheet.paste(f.crop(boxes[i]), at[i])
    png = os.path.join(folder, name + '.png')
    sheet.save(png)
    write_meta(png, ['%s_%d' % (name, i) for i in range(len(frames))], 1, 1, 64, TEMPLATE)
    text = open(png + '.meta', encoding='utf8').read()

    def place(m):
        i = int(m.group(1))
        l, t, r, b = boxes[i]
        w, h = r - l, b - t
        return ('x: %d\n        y: %d\n        width: %d\n        height: %d\n      alignment: 9\n      pivot: {x: %s, y: %s}'
                % (at[i][0], height - at[i][1] - h, w, h, (ox + 0.5 - l) / w, 1 - (oy + 0.5 - t) / h))
    text = re.sub(r'x: (\d+)\n        y: 0\n        width: 1\n        height: 1\n      alignment: 9\n      pivot: \{[^}]*\}', place, text)
    text = re.sub(r'filterMode: \d', 'filterMode: 0', text)
    text = re.sub(r'textureCompression: \d', 'textureCompression: 0', text)
    open(png + '.meta', 'w', encoding='utf8', newline='\n').write(text)
    print('%s: %d packed frames, %dx%d sheet, %s fps' % (name, len(frames), width, height, meta['fps']))


def write_ui(name, e, frames, meta, opts):
    if all(f.tobytes() == frames[0].tobytes() for f in frames):
        frames = frames[:1]
    if 'size' in opts:
        s, (w, h) = opts['size'], frames[0].size
        frames = [f.crop(((w - s) // 2, (h - s) // 2, (w + s) // 2, (h + s) // 2)) for f in frames]
    k = 2 if e.get('cursor') else 1
    frames = [f.resize((f.width * k, f.height * k), Image.NEAREST) for f in frames]
    write(name, e['group'], frames, dict(meta, pivot=[f / 2 - 0.5 for f in frames[0].size]), tiled=True, cursor=e.get('cursor', False))


def export(name):
    e = EFFECTS[name]
    src, base = e.get('of', name), e.get('opts', {})
    subprocess.run(['node', 'tools/check.mjs', 'kerem/' + src], cwd=PIXELFX, check=True, stdout=subprocess.DEVNULL)
    if 'angles' in e:
        frames = []
        for d in range(e['angles']):
            f, meta = render(src, dict(base, dir=d))
            frames += f
        (write_packed if e.get('packed') else write)(name, e['group'], frames, meta)
    else:
        for out, opts in e.get('variants', {name: base}).items():
            frames, meta = render(src, opts)
            if e.get('ui'):
                write_ui(out, e, frames, meta, opts)
                continue
            if e.get('packed'):
                write_packed(out, e['group'], frames, meta)
            else:
                write(out, e['group'], frames, meta, e.get('tiled', False))


if __name__ == '__main__':
    sync()
    with ThreadPoolExecutor(4) as pool:
        list(pool.map(export, EFFECTS if sys.argv[1:] == ['all'] else sys.argv[1:]))
    shutil.rmtree(os.path.join(PIXELFX, 'records', '_kerem'), ignore_errors=True)
