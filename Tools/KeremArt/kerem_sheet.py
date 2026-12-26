"""One GIF with every exported effect of an ability side by side, looping, drawn from the game's own sheets.

usage: python Tools/KeremArt/kerem_sheet.py primary|passive|skill1|skill2 <out.gif>
skill2 only has the parts with sheets: the lane, pull, thread and wave are drawn by the game (KeremGroundFx).
"""
import os
import re
import sys
from PIL import Image, ImageDraw, ImageFont
from kerem_fx import OUT

# label, layers (back to front), loops?, first frame of the direction shown, frames per direction
CELLS = {'primary': [
    ('K02 bolt', ['Primary/shard-bolt'], True, 9), ('K03 pierce', ['Primary/shard-pierce'], False, 6),
    ('K04 shatter', ['Primary/shard-shatter'], False, 0), ('K06 charge', ['Seize/seize-charge'], False, 0),
    ('K05 seal 1', ['Sigil/sigil-1'], True, 0), ('K05 seal 2', ['Sigil/sigil-2'], True, 0),
    ('K05 seal 3', ['Sigil/sigil-3'], True, 0), ('K05 seal 4', ['Sigil/sigil-full'], True, 0),
    ('K05 fill', ['Sigil/sigil-tick-3'], False, 0), ('K05 complete', ['Sigil/sigil-complete'], False, 0),
    ('K08 tether', ['Seize/tether'], True, 0), ('K09 cage', ['Seize/seize-grip-back', 'Seize/seize-grip-front'], True, 0),
    ('K09 drag', ['Seize/seize-drag'], False, 0), ('K10 slam', ['Seize/seize-slam-ground', 'Seize/seize-slam-front'], False, 0),
    ('K11 break', ['Seize/seize-break'], False, 0),
], 'passive': [
    ('K16 burst, seed 1', ['Passive/malfunction-burst-1'], False, 0), ('K16 burst, seed 2', ['Passive/malfunction-burst-2'], False, 0),
    ('K16 burst, seed 3', ['Passive/malfunction-burst-3'], False, 0), ('K17 recharge', ['Passive/recharge-tick'], False, 0),
    ('K18 birth', ['Passive/spirit-birth'], False, 0), ('K19 idle', ['Passive/spirit-idle'], True, 0),
    ('K20 dash', ['Passive/spirit-dash'], True, 9), ('K20 hit', ['Passive/spirit-hit'], False, 0),
    ('K21 renew', ['Passive/spirit-idle', 'Passive/spirit-renew'], False, 0), ('K18 fade', ['Passive/spirit-fade'], False, 0),
], 'skill1': [
    ('K22 cast', ['Arcane/arcane-cast'], False, 8), ('K23 orb', ['Arcane/arcane-orb'], True, 24),
    ('K23 smoke, big', ['Arcane/arcane-smoke-1'], False, 0), ('K23 smoke, small', ['Arcane/arcane-smoke-4'], False, 0),
    ('K24 pops, seed 1', ['Arcane/arcane-micro-1'], False, 0), ('K24 pops, seed 2', ['Arcane/arcane-micro-2'], False, 0),
    ('K24 pops, seed 3', ['Arcane/arcane-micro-3'], False, 0), ('K25 collapse', ['Arcane/arcane-collapse'], False, 0),
], 'skill2': [
    ('K27 streak', ['Converge/pull-streak'], True, 6), ('K30 landing', ['Converge/converge-land'], False, 0),
    ('K30 wall', ['Converge/converge-wall'], False, 0),
], 'ultimate': [
    ('K31 target', ['Singularity/sing-target'], True, 0), ('K32 take-off', ['Singularity/sing-takeoff'], False, 0),
    ('K33 pyre', ['Singularity/sing-pyre'], True, 0), ('K35 ignite', ['Singularity/ignite'], True, 0),
    ('K37 ascend', ['Singularity/sing-ascend'], False, 0), ('K38 aura', ['Singularity/sing-aura-back', 'Singularity/sing-aura-front'], True, 0),
    ('K39 thin', ['Singularity/burn-trace-thin-1'], False, 0), ('K39 medium', ['Singularity/burn-trace-medium-1'], False, 0),
    ('K39 patch', ['Singularity/burn-trace-patch-1'], False, 0), ('K40 wrap, bolt', ['Singularity/sing-overlay-bolt'], True, 12),
    ('K40 wrap, orb', ['Singularity/sing-overlay-orb'], True, 12), ('K41 ready', ['Singularity/sing-ready'], True, 0),
    ('K41 glint', ['Singularity/sing-ready-glint'], True, 0), ('K42 gather', ['Singularity/sing-gather-ground', 'Singularity/sing-gather-front'], False, 0),
    ('K44 end', ['Singularity/sing-end'], False, 0),
]}
K, W, H, COLS, REST, N = 2, 156, 132, 5, 12, 72


def frames(path, limit):
    png = os.path.join(OUT, path + '.png')
    im = Image.open(png).convert('RGBA')
    rects = re.findall(r'x: (\d+)\n        y: (\d+)\n        width: (\d+)\n        height: (\d+)\n      alignment: 9\n      pivot: {x: ([-\d.e]+), y: ([-\d.e]+)}', open(png + '.meta', encoding='utf8').read())
    out = []
    cells = [(*map(int, r[:4]), float(r[4]), float(r[5])) for r in rects]
    if len({c[2:4] for c in cells}) > 1:  # packed: put every frame back round its pivot
        half = max(max(px, 1 - px) * w for _, _, w, _, px, _ in cells), max(max(py, 1 - py) * h for _, _, _, h, _, py in cells)
        for x, y, w, h, px, py in cells:
            full = Image.new('RGBA', (int(half[0]) * 2 + 4, int(half[1]) * 2 + 4))
            full.paste(im.crop((x, im.height - y - h, x + w, im.height - y)), (round(full.width / 2 - px * w), round(full.height / 2 - (1 - py) * h)))
            out.append(full)
        return out[:limit] if limit else out
    for x, y, w, h, _, _ in cells:
        out.append(im.crop((x, im.height - y - h, x + w, im.height - y)))
    return out[:limit] if limit else out


def main(ability, path):
    font = ImageFont.load_default(size=15)
    cells = [(label, [frames(p, limit) for p in layers], loop) for label, layers, loop, limit in CELLS[ability]]
    cols = min(COLS, 3) if len(cells) <= 6 else COLS
    rows = -(-len(cells) // cols)
    out = []
    for t in range(N):
        im = Image.new('RGBA', (W * cols, H * rows), (84, 80, 77, 255))
        for i, (_, layers, loop) in enumerate(cells):
            for fs in layers:
                k = t % len(fs) if loop else t % (len(fs) + REST)
                if k < len(fs):
                    f = fs[k]
                    if f.width > W or f.height > H:
                        l, t0 = max(0, (f.width - W) // 2), max(0, (f.height - H) // 2)
                        f = f.crop((l, t0, l + min(W, f.width), t0 + min(H, f.height)))
                    im.alpha_composite(f, (i % cols * W + (W - f.width) // 2, i // cols * H + (H - f.height) // 2))
        im = im.resize((im.width * K, im.height * K), Image.NEAREST)
        d = ImageDraw.Draw(im)
        for i, (label, _, _) in enumerate(cells):
            d.text((i % cols * W * K + 8, i // cols * H * K + 6), label, fill=(235, 232, 228, 255), font=font)
        out.append(im.convert('RGB'))
    out[0].save(path, save_all=True, append_images=out[1:], duration=33, loop=0)
    print(path)


if __name__ == '__main__':
    main(*sys.argv[1:3])
