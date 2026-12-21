"""Exports GOB-UI-01..04 to the Unity project (PNG sheets, @2x, frames, Unity metas)."""
import hashlib, os, re, sys, uuid
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from gob_ui import *

PROJ = sys.argv[1]
DST = os.path.join(PROJ, 'Assets/_Project/Art/Sprites/UI/Icons/Gobluna')
FR = os.path.join(DST, 'gobluna-frames~')          # trailing '~' => Unity ignores the folder
TEMPLATE = os.path.join(PROJ, 'Assets/_Project/Art/Sprites/UI/Icons/Bahadir/bahadir-status-icons.png.meta')
os.makedirs(FR, exist_ok=True)


def strip(ims):
    s = new(sum(i.width for i in ims), ims[0].height)
    x = 0
    for i in ims:
        s.alpha_composite(i, (x, 0)); x += i.width
    return s


def write_meta(png, names, fw, fh, ppu, guid=None):
    path = png + '.meta'
    if os.path.exists(path) and guid is None:
        m = re.search(r'^guid: (\w+)', open(path, encoding='utf8').read(), re.M)
        guid = m.group(1) if m else None
    guid = guid or uuid.uuid4().hex
    t = open(TEMPLATE, encoding='utf8').read()
    t = re.sub(r'^guid: \w+', 'guid: ' + guid, t, flags=re.M)
    t = re.sub(r'spritePixelsToUnits: \d+', 'spritePixelsToUnits: %d' % ppu, t)
    head, rest = t.split('    sprites:\n', 1)
    lines = rest.split('\n')
    k = next(i for i, l in enumerate(lines) if l == '    outline: []')
    tail = '\n'.join(lines[k:])
    img_h = fh
    blocks, table = [], []
    for i, n in enumerate(names):
        h = hashlib.md5((guid + n).encode()).hexdigest()
        sid = h[:16] + '0800000000000000'
        iid = int(h[16:32], 16) % (2 ** 62)
        table.append('      %s: %d' % (n, iid))
        blocks.append(f'''    - serializedVersion: 2
      name: {n}
      rect:
        serializedVersion: 2
        x: {i * fw}
        y: 0
        width: {fw}
        height: {fh}
      alignment: 0
      pivot: {{x: 0.5, y: 0.5}}
      border: {{x: 0, y: 0, z: 0, w: 0}}
      customData: 
      outline: []
      physicsShape: []
      tessellationDetail: -1
      bones: []
      spriteID: {sid}
      internalID: {iid}
      vertices: []
      indices: 
      edges: []
      weights: 
''')
    # keep the template's "weights: []" style
    body = ''.join(blocks).replace('weights: \n', 'weights: []\n')
    tail = re.sub(r'    nameFileIdTable:\n(?:      .*\n)+', '    nameFileIdTable:\n' + '\n'.join(table) + '\n', tail)
    open(path, 'w', encoding='utf8', newline='\n').write(head + '    sprites:\n' + body + tail)


def save(name, ims, fnames, ppu, frames_prefix):
    s = strip(ims) if len(ims) > 1 else ims[0]
    check_palette(s)
    p = os.path.join(DST, name)
    s.save(p)
    write_meta(p, fnames, ims[0].width, ims[0].height, ppu)
    for fn, im in zip(fnames, ims):
        im.save(os.path.join(FR, fn + '.png'))
    return p


icons = make_icons()
names = ['Icon_Gobluna_' + n for n, _ in icons]
ims = [i for _, i in icons]
save('gobluna-ability-icons.png', ims, names, 32, '')
# 64x64 upscale (nearest) as its own sheet
big = [up(i, 2) for i in ims]
save('gobluna-ability-icons@2x.png', big, [n + '@2x' for n in names], 64, '')

save('gobluna-ult-ready-frame.png', [ult_frame(i) for i in range(8)],
     ['Frame_Gobluna_ult-ready_%d' % i for i in range(8)], 32, '')
save('gobluna-s2-fill-ring.png', [fill_ring(i / 11) for i in range(12)],
     ['Ring_Gobluna_s2-fill_%02d' % i for i in range(12)], 32, '')
save('gobluna-s2-fill-ring-full.png', [full_pulse(i) for i in range(6)],
     ['Ring_Gobluna_s2-full_%d' % i for i in range(6)], 32, '')
for sz, fr in status_set().items():
    save('gobluna-status-green-fire-%d.png' % sz, [fr[0]], ['Status_Gobluna_green-fire-%d' % sz], 16, '')
    save('gobluna-status-green-fire-%d-flicker.png' % sz, fr, ['Status_Gobluna_green-fire-%d_f%d' % (sz, i) for i in range(4)], 16, '')
print('exported')
