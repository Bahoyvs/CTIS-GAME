import os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from gob_fx_passive import *
from gob_meta import write_meta

PROJ = sys.argv[1]
VFX = os.path.join(PROJ, 'Assets/_Project/Art/Sprites/VFX/Gobluna')
TEMPLATE = os.path.join(PROJ, 'Assets/_Project/Art/Sprites/VFX/Bahadir/InsecurePayload/infection-burst.png.meta')
PPU = 68  # same as the Bahadir kit


def export(group, name, frames, pivot):
    d = os.path.join(VFX, group)
    fr = os.path.join(d, '_frames~')
    os.makedirs(fr, exist_ok=True)
    w, h = frames[0].size
    sheet = new(w * len(frames), h)
    for i, f in enumerate(frames):
        check_palette(f)
        sheet.alpha_composite(f, (i * w, 0))
        f.save(os.path.join(fr, '%s_%02d.png' % (name, i)))
    p = os.path.join(d, name + '.png')
    sheet.save(p)
    write_meta(p, ['%s_%d' % (name, i) for i in range(len(frames))], w, h, PPU, TEMPLATE, pivot)
    print(p, sheet.size)


export('Passive', 'passive-heal-wave', [passive_wave(i) for i in range(5)], (0.5, 0.5))
# pivots sit at the ally's feet (centre of the ground ring)
export('Heal', 'heal-s', [heal_s(i) for i in range(5)], (0.5, round((24 - 21.5) / 24, 4)))
export('Heal', 'heal-m', [heal_m(i) for i in range(6)], (0.5, round((32 - 28.5) / 32, 4)))
export('Heal', 'heal-l', [heal_l(i) for i in range(8)], (0.5, round((56 - 48.5) / 56, 4)))
