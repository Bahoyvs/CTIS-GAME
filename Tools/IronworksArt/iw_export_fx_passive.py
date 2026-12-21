"""Exports the Ironworks passive (beam mode) sheets.  usage: python iw_export_fx_passive.py <project root>"""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
sys.path.insert(0, os.path.join(HERE, '..', 'GoblunaArt'))
from iw_fx_beam import *
from gob_meta import write_meta
from iw_preview import make_gif, make_contact

PROJ = sys.argv[1]
GROUP = os.path.join(PROJ, 'Assets/_Project/Art/Sprites/VFX/Ironworks/Passive')
TEMPLATE = os.path.join(PROJ, 'Assets/_Project/Art/Sprites/VFX/Bahadir/InsecurePayload/infection-burst.png.meta')
PPU = 64


def folder_meta(path):
    m = path + '.meta'
    if os.path.exists(m):
        return
    import hashlib
    guid = hashlib.md5(path.replace('\\', '/').split('Assets/')[-1].encode()).hexdigest()
    open(m, 'w', encoding='utf8', newline='\n').write(
        'fileFormatVersion: 2\nguid: %s\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n'
        '  userData: \n  assetBundleName: \n  assetBundleVariant: \n' % guid)


def export(name, frames, pivot, tile_preview=0, ms=110):
    fr = os.path.join(GROUP, '_frames~')
    pv = os.path.join(GROUP, '_preview~')
    os.makedirs(fr, exist_ok=True)
    os.makedirs(pv, exist_ok=True)
    folder_meta(os.path.dirname(GROUP))
    folder_meta(GROUP)
    w, h = frames[0].size
    sheet = new(w * len(frames), h)
    for i, f in enumerate(frames):
        check_palette(f)
        sheet.alpha_composite(f, (i * w, 0))
        f.save(os.path.join(fr, '%s_%02d.png' % (name, i)))
    p = os.path.join(GROUP, name + '.png')
    sheet.save(p)
    write_meta(p, ['%s_%d' % (name, i) for i in range(len(frames))], w, h, PPU, TEMPLATE, pivot)
    pf = frames
    if tile_preview:
        pf = []
        for f in frames:
            t = new(w * tile_preview, h)
            for k in range(tile_preview):
                t.alpha_composite(f, (k * w, 0))
            pf.append(t)
    k = 8 if w <= 32 else 4
    make_gif(pf, os.path.join(pv, name + '.gif'), k=k, ms=ms)
    make_contact(pf, os.path.join(pv, name + '-contact.png'), k=4 if w <= 48 else 3, cols=3 if not tile_preview else 2)
    print(p, sheet.size)


export('beam-aura', [aura(i) for i in range(6)], (0.5, 0.5), ms=100)
export('beam-muzzle', [muzzle(i) for i in range(5)], (round(MZ_CX / 48, 4), 0.5))     # pivot = aperture centre, left-middle
export('beam-body', [body(i) for i in range(6)], (0.5, 0.5), tile_preview=3, ms=90)
export('beam-impact', [impact(i) for i in range(6)], (round(IM_CX / 64, 4), 0.5))     # pivot = contact point

# the beam body is tiled by the engine (SpriteRenderer Tiled) -> needs Full Rect meshes
m = os.path.join(GROUP, 'beam-body.png.meta')
t = open(m, encoding='utf8').read()
open(m, 'w', encoding='utf8', newline='\n').write(t.replace('spriteMeshType: 1', 'spriteMeshType: 0'))
