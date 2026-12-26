import os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from gob_fx_s1 import *
from gob_meta import write_meta

PROJ = sys.argv[1]
VFX = os.path.join(PROJ, 'Assets/_Project/Art/Sprites/VFX/Gobluna/Skill1')
TEMPLATE = os.path.join(PROJ, 'Assets/_Project/Art/Sprites/VFX/Bahadir/InsecurePayload/infection-burst.png.meta')


def export(name, frames, pivot):
    fr = os.path.join(VFX, '_frames~')
    os.makedirs(fr, exist_ok=True)
    w, h = frames[0].size
    sheet = new(w * len(frames), h)
    for i, f in enumerate(frames):
        check_palette(f)
        sheet.alpha_composite(f, (i * w, 0))
        f.save(os.path.join(fr, '%s_%02d.png' % (name, i)))
    p = os.path.join(VFX, name + '.png')
    sheet.save(p)
    write_meta(p, ['%s_%d' % (name, i) for i in range(len(frames))], w, h, 68, TEMPLATE, pivot)
    print(p, sheet.size)


export('dart', [dart_normal(i) for i in range(4)], (0.5, 0.5))
export('dart-ult', [dart_ult(i) for i in range(5)], (0.5, 0.5))
export('throw', [throw(i) for i in range(4)], (round(2.5 / 24, 4), 0.5))     # pivot at Gobluna's hand
export('hit', [hit(i) for i in range(4)], (0.5, 0.5))
