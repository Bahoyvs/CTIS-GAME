"""Writes Unity .png.meta files (point filter, sliced strip) from an existing project meta used as template."""
import hashlib, os, re, uuid


def write_meta(png, names, fw, fh, ppu, template, pivot=(0.5, 0.5), custom_pivot=True):
    path = png + '.meta'
    guid = None
    if os.path.exists(path):
        m = re.search(r'^guid: (\w+)', open(path, encoding='utf8').read(), re.M)
        guid = m.group(1) if m else None
    guid = guid or uuid.uuid4().hex
    t = open(template, encoding='utf8').read()
    t = re.sub(r'^guid: \w+', 'guid: ' + guid, t, flags=re.M)
    t = re.sub(r'spritePixelsToUnits: \d+', 'spritePixelsToUnits: %d' % ppu, t)
    head, rest = t.split('    sprites:\n', 1)
    lines = rest.split('\n')
    k = next(i for i, l in enumerate(lines) if l == '    outline: []')
    tail = '\n'.join(lines[k:])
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
      alignment: {9 if custom_pivot else 0}
      pivot: {{x: {pivot[0]}, y: {pivot[1]}}}
      border: {{x: 0, y: 0, z: 0, w: 0}}
      customData: 
      outline: []
      physicsShape: []
      tessellationDetail: -1
      bones: []
      spriteID: {sid}
      internalID: {iid}
      vertices: []
      indices: []
      edges: []
      weights: []
''')
    tail = re.sub(r'    nameFileIdTable:\n(?:      .*\n)+', '    nameFileIdTable:\n' + '\n'.join(table) + '\n', tail)
    open(path, 'w', encoding='utf8', newline='\n').write(head + '    sprites:\n' + ''.join(blocks) + tail)
