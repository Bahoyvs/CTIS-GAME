"""Preview helpers: GIF on a dark checkered floor + an upscaled contact sheet."""
from PIL import Image

BG_A, BG_B = (30, 30, 38, 255), (38, 38, 48, 255)


def _floor(w, h, k):
    bg = Image.new('RGBA', (w, h), BG_A)
    px = bg.load()
    for y in range(h):
        for x in range(w):
            if ((x // 8) + (y // 4)) % 2:
                px[x, y] = BG_B
    return bg.resize((w * k, h * k), Image.NEAREST)


def make_gif(frames, path, k=4, ms=110):
    w, h = frames[0].size
    out = []
    for f in frames:
        bg = _floor(w, h, k)
        bg.alpha_composite(f.resize((w * k, h * k), Image.NEAREST))
        out.append(bg.convert('RGB').convert('P', palette=Image.ADAPTIVE, colors=64))
    durs = [ms] * len(frames)
    durs[-1] = 420
    out[0].save(path, save_all=True, append_images=out[1:], duration=durs, loop=0, disposal=2)


def make_contact(frames, path, k=3, cols=4):
    w, h = frames[0].size
    rows = (len(frames) + cols - 1) // cols
    sheet = Image.new('RGBA', (cols * w * k, rows * h * k), (0, 0, 0, 255))
    for i, f in enumerate(frames):
        bg = _floor(w, h, k)
        bg.alpha_composite(f.resize((w * k, h * k), Image.NEAREST))
        sheet.alpha_composite(bg, ((i % cols) * w * k, (i // cols) * h * k))
    sheet.convert('RGB').save(path)
