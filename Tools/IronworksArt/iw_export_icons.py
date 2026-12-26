"""usage: python iw_export_icons.py <project root>   (I1-I10 ability icons)"""
import os, sys
from iw_exportlib import folder_meta, write_meta, check_palette
from iw_fx_icons import *

proj = sys.argv[1]
out = os.path.join(proj, 'Assets/_Project/Art/Sprites/UI/Icons/Ironworks')
os.makedirs(os.path.join(out, '_preview~'), exist_ok=True)
folder_meta(out)
template = os.path.join(proj, 'Assets/_Project/Art/Sprites/VFX/Bahadir/InsecurePayload/infection-burst.png.meta')
icons = [(n, f()) for n, f in ICONS]
sheet = new(64 * len(icons), 64)
for i, (n, im) in enumerate(icons):
    check_palette(im)
    assert all(im.getpixel((x, y))[3] == 255 for x in range(64) for y in range(64)), n
    sheet.alpha_composite(im, (i * 64, 0))
p = os.path.join(out, 'ironworks-ability-icons.png')
sheet.save(p)
write_meta(p, [n for n, _ in icons], 64, 64, 64, template, (0.5, 0.5), custom_pivot=False)
small = icon_hexdr(32)
check_palette(small)
p2 = os.path.join(out, 'ironworks-i8-hex-dr-32.png')
small.save(p2)
write_meta(p2, ['ironworks-i8-hex-dr-32'], 32, 32, 64, template, (0.5, 0.5), custom_pivot=False)
# previews: full size x4 and the 32x32 downscale check (nearest, as the HUD will show them)
big = Image.new('RGBA', (64 * 5 * 3, 64 * 2 * 3 + 64), (0, 0, 0, 255))
for i, (n, im) in enumerate(icons):
    big.paste(im.resize((192, 192), Image.NEAREST), ((i % 5) * 192, (i // 5) * 192))
big.save(os.path.join(out, '_preview~', 'icons-contact.png'))
sm = Image.new('RGBA', (32 * 10 * 4, 32 * 4), (0, 0, 0, 255))
for i, (n, im) in enumerate(icons):
    s32 = icon_hexdr(32) if n == 'i8-hex-dr' else im.resize((32, 32), Image.NEAREST)
    sm.paste(s32.resize((128, 128), Image.NEAREST), (i * 128, 0))
sm.save(os.path.join(out, '_preview~', 'icons-at-32.png'))
print(p, sheet.size)
