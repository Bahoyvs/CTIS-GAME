"""Exports the Ironworks primary-attack sheets (+ Unity .meta, per-frame PNGs, preview GIF + contact sheet).

usage: python iw_export_fx_slam.py <project root>
"""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
sys.path.insert(0, os.path.join(HERE, '..', 'GoblunaArt'))
from iw_fx_slam import *
from gob_meta import write_meta          # shared Unity meta writer (point filter, sliced strip)
from iw_preview import make_gif, make_contact

PROJ = sys.argv[1]
GROUP = os.path.join(PROJ, 'Assets/_Project/Art/Sprites/VFX/Ironworks/Primary')
TEMPLATE = os.path.join(PROJ, 'Assets/_Project/Art/Sprites/VFX/Bahadir/InsecurePayload/infection-burst.png.meta')
PPU = 64   # 64 px = 1 world unit (style brief)


def folder_meta(path):
    m = path + '.meta'
    if os.path.exists(m):
        return
    import hashlib
    guid = hashlib.md5(path.replace('\\', '/').split('Assets/')[-1].encode()).hexdigest()
    open(m, 'w', encoding='utf8', newline='\n').write(
        'fileFormatVersion: 2\nguid: %s\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n'
        '  userData: \n  assetBundleName: \n  assetBundleVariant: \n' % guid)


def export(name, frames, pivot):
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
    make_gif(frames, os.path.join(pv, name + '.gif'))
    make_contact(frames, os.path.join(pv, name + '-contact.png'))
    print(p, sheet.size)


# pivot = ground centre of the splash
export('slam-impact', [slam_a1(i) for i in range(8)], (0.5, round((64 - 34) / 64, 4)))
export('slam-hit-spark', [spark(i) for i in range(5)], (0.5, 0.5))
export('slam-impact-stage2', [slam_a3(i) for i in range(8)], (0.5, round((64 - 34) / 64, 4)))
export('slam-impact-stage3', [slam_a4(i) for i in range(8)], (0.5, round((96 - 50) / 96, 4)))
