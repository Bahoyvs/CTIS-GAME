"""Shared exporter for the Ironworks sheets (sheet + Unity meta + frames + preview GIF/contact)."""
import os, sys, hashlib
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(HERE, '..', 'GoblunaArt'))
from iw_common import *
from gob_meta import write_meta
from iw_preview import make_gif, make_contact

PPU = 64   # 64 px = 1 world unit


def folder_meta(path):
    m = path + '.meta'
    if os.path.exists(m):
        return
    guid = hashlib.md5(path.replace('\\', '/').split('Assets/')[-1].encode()).hexdigest()
    open(m, 'w', encoding='utf8', newline='\n').write(
        'fileFormatVersion: 2\nguid: %s\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n'
        '  userData: \n  assetBundleName: \n  assetBundleVariant: \n' % guid)


class Exporter:
    def __init__(self, proj, group):
        self.group = os.path.join(proj, 'Assets/_Project/Art/Sprites/VFX/Ironworks', group)
        self.template = os.path.join(proj, 'Assets/_Project/Art/Sprites/VFX/Bahadir/InsecurePayload/infection-burst.png.meta')
        os.makedirs(os.path.join(self.group, '_frames~'), exist_ok=True)
        os.makedirs(os.path.join(self.group, '_preview~'), exist_ok=True)
        folder_meta(os.path.dirname(self.group))
        folder_meta(self.group)

    def export(self, name, frames, pivot, ms=110, scale=None):
        w, h = frames[0].size
        sheet = new(w * len(frames), h)
        for i, f in enumerate(frames):
            check_palette(f)
            sheet.alpha_composite(f, (i * w, 0))
            f.save(os.path.join(self.group, '_frames~', '%s_%02d.png' % (name, i)))
        p = os.path.join(self.group, name + '.png')
        sheet.save(p)
        write_meta(p, ['%s_%d' % (name, i) for i in range(len(frames))], w, h, PPU, self.template, pivot)
        pv = os.path.join(self.group, '_preview~')
        make_gif(frames, os.path.join(pv, name + '.gif'), k=scale or (8 if w <= 32 else 4), ms=ms)
        make_contact(frames, os.path.join(pv, name + '-contact.png'), k=3, cols=3)
        print(p, sheet.size)
