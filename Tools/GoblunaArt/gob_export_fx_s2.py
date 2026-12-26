import os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from gob_fx_s2 import *
from gob_fx_dart2 import dart_v2, dart_ult_v2, trace
from gob_meta import write_meta

PROJ = sys.argv[1] if len(sys.argv) > 1 else "S:/Personal_Projects/CTIS_GAME/CTIS-GAME"
ROOT = os.path.join(PROJ, 'Assets/_Project/Art/Sprites/VFX/Gobluna')
TEMPLATE = os.path.join(PROJ, 'Assets/_Project/Art/Sprites/VFX/Bahadir/InsecurePayload/infection-burst.png.meta')


def export(group, name, frames, pivot):
    d = os.path.join(ROOT, group)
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
    write_meta(p, ['%s_%d' % (name, i) for i in range(len(frames))], w, h, 68, TEMPLATE,
               (round(pivot[0], 4), round(pivot[1], 4)))
    print(name, sheet.size)


def pv(x, y, w, h):          # pixel point (x,y) from top-left -> Unity pivot
    return ((x + 0.5) / w, (h - y - 0.5) / h)


# Skill 1 v2 (bigger darts) + trace
export('Skill1', 'dart', [dart_v2(i) for i in range(4)], (0.5, 0.5))
export('Skill1', 'dart-ult', [dart_ult_v2(i) for i in range(5)], (0.5, 0.5))
export('Skill1', 'dart-trace', [trace(i) for i in range(6)], (0.5, 0.5))

# Skill 2
export('Skill2', 'eruption', [eruption(i) for i in range(8)], pv(16, 44, 32, 48))
for v, tag in enumerate('abc'):
    export('Skill2', 'scorch-' + tag, [scorch(v)] + [scorch(v, f) for f in range(6)], (0.5, 0.5))
export('Skill2', 'cast-flare', [cast_flare(i) for i in range(6)], pv(HX, HY, 48, 48))
export('Skill2', 'ignite', [ignite(i) for i in range(5)], pv(12, 21, 24, 24))
for s in ('XS', 'S', 'M', 'L'):
    W, H = BURN[s]
    export('Skill2', 'burn-' + s.lower(), [burn(s, i) for i in range(8)], (0.5, 0.5))
export('Skill2', 'ready-flash', [ready_flash(i) for i in range(6)], pv(24, 40, 48, 64))
export('Skill2', 'ready-loop', [ready_loop(i) for i in range(6)], pv(24, 40, 48, 64))
export('Skill2', 'detonate-ring', [detonate(i) for i in range(7)], (0.5, 0.5))
export('Skill2', 'consume-s', [consume('S', i) for i in range(8)], (0.5, 0.5))
export('Skill2', 'consume-l', [consume('L', i) for i in range(8)], (0.5, 0.5))
export('Skill2', 'stun', [stun(i) for i in range(6)], (0.5, 0.5))
export('Skill2', 'death-puff', [death(i) for i in range(7)], pv(16, 28, 32, 32))
export('Skill2', 'range-edge', [range_edge(i) for i in range(5)], (0.5, 0.5))
