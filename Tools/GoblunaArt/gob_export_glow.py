"""Re-export Gobluna's passive / heal / Skill 2 / Ultimate / primary sheets with the stepped glow halo.
Skill 1 stays as it is (approved); ground decals and tiled border segments get no glow."""
import os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from gob_common import *
from gob_glow import glow, pad
from gob_meta import write_meta
import gob_fx_passive as P
import gob_fx_s2 as S
import gob_fx_ult as U
from gob_fx_skull import skull, SW, SH, HCX, HCY

PROJ = sys.argv[1] if len(sys.argv) > 1 else 'S:/Personal_Projects/CTIS_GAME/CTIS-GAME'
ROOT = os.path.join(PROJ, 'Assets/_Project/Art/Sprites/VFX/Gobluna')
TEMPLATE = os.path.join(PROJ, 'Assets/_Project/Art/Sprites/VFX/Bahadir/InsecurePayload/infection-burst.png.meta')
PAD = 5


def export(group, name, frames, pivot, kind='dmg'):
    w, h = frames[0].size
    if kind:
        frames = [glow(pad(f, PAD), heal=(kind == 'heal')) for f in frames]
        pivot = ((pivot[0] * w + PAD) / (w + 2 * PAD), (pivot[1] * h + PAD) / (h + 2 * PAD))
        w, h = w + 2 * PAD, h + 2 * PAD
    d = os.path.join(ROOT, group)
    fr = os.path.join(d, '_frames~')
    os.makedirs(fr, exist_ok=True)
    sheet = new(w * len(frames), h)
    for i, f in enumerate(frames):
        check_palette(f)
        sheet.alpha_composite(f, (i * w, 0))
        f.save(os.path.join(fr, '%s_%02d.png' % (name, i)))
    p = os.path.join(d, name + '.png')
    sheet.save(p)
    write_meta(p, ['%s_%d' % (name, i) for i in range(len(frames))], w, h, 68, TEMPLATE,
               (round(pivot[0], 4), round(pivot[1], 4)))
    print(group, name, sheet.size)


def pv(x, y, w, h):
    return ((x + 0.5) / w, (h - y - 0.5) / h)


# passive + heals (heal glow is pale)
export('Passive', 'passive-heal-wave', [P.passive_wave(i) for i in range(5)], (0.5, 0.5), 'heal')
export('Heal', 'heal-s', [P.heal_s(i) for i in range(5)], (0.5, (24 - 21.5) / 24), 'heal')
export('Heal', 'heal-m', [P.heal_m(i) for i in range(6)], (0.5, (32 - 28.5) / 32), 'heal')
export('Heal', 'heal-l', [P.heal_l(i) for i in range(8)], (0.5, (56 - 48.5) / 56), 'heal')

# Skill 2
export('Skill2', 'eruption', [S.eruption(i) for i in range(8)], pv(16, 44, 32, 48))
for v, tag in enumerate('abc'):
    export('Skill2', 'scorch-' + tag, [S.scorch(v)] + [S.scorch(v, f) for f in range(6)], (0.5, 0.5), None)
export('Skill2', 'cast-flare', [S.cast_flare(i) for i in range(6)], pv(S.HX, S.HY, 48, 48))
export('Skill2', 'ignite', [S.ignite(i) for i in range(5)], pv(12, 21, 24, 24))
for s in ('XS', 'S', 'M', 'L'):
    export('Skill2', 'burn-' + s.lower(), [S.burn(s, i) for i in range(8)], (0.5, 0.5))
export('Skill2', 'ready-flash', [S.ready_flash(i) for i in range(6)], pv(24, 40, 48, 64))
export('Skill2', 'ready-loop', [S.ready_loop(i) for i in range(6)], pv(24, 40, 48, 64))
export('Skill2', 'detonate-ring', [S.detonate(i) for i in range(7)], (0.5, 0.5))
export('Skill2', 'consume-s', [S.consume('S', i) for i in range(8)], (0.5, 0.5))
export('Skill2', 'consume-l', [S.consume('L', i) for i in range(8)], (0.5, 0.5))
export('Skill2', 'stun', [S.stun(i) for i in range(6)], (0.5, 0.5))
export('Skill2', 'death-puff', [S.death(i) for i in range(7)], pv(16, 28, 32, 32))
export('Skill2', 'range-edge', [S.range_edge(i) for i in range(5)], (0.5, 0.5), None)

# Ultimate (blast = the new ghost skull)
export('Ultimate', 'activation', [U.activation(i) for i in range(10)], pv(48, 92, 96, 96))
export('Ultimate', 'aura-back', [U.aura_back(i) for i in range(8)], pv(U.AFX, U.AFY, U.AW, U.AH))
export('Ultimate', 'aura-front', [U.aura_front(i) for i in range(8)], pv(U.AFX, U.AFY, U.AW, U.AH))
export('Ultimate', 'blast', [skull(i) for i in range(8)], pv(HCX, HCY, SW, SH))
export('Ultimate', 'trail-puff', [U.puff(i) for i in range(5)], (0.5, 0.5))
export('Ultimate', 'send', [U.send(i) for i in range(7)], pv(32, 62, 64, 64))
export('Ultimate', 'arrival', [U.arrival(i) for i in range(7)], pv(23.5, 25.5, 48, 48), 'heal')
export('Ultimate', 'pass-hit', [U.pass_hit(i) for i in range(5)], (0.5, 0.5))
export('Ultimate', 'end', [U.ult_end(i) for i in range(6)], pv(U.AFX, U.AFY, U.AW, U.AH))

# Primary: the old comet-orb becomes the Bounce Orb
export('Primary', 'bounce-orb', [U.blast(i) for i in range(8)], pv(21.5, 15.5, 32, 32))
