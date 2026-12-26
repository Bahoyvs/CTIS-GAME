"""usage: python iw_export_fx_ult.py <project root>   (G1-G8, Ultimate Overdrive Overlord)"""
import sys
from iw_exportlib import *
from iw_fx_ult import *

ex = Exporter(sys.argv[1], 'Ultimate')
feet192 = (0.5, round((GH - GFY) / GH, 4))
feet96 = (0.5, round((AH - AFY) / AH, 4))
ex.export('overdrive-activation', [activation_frame(i) for i in range(12)], feet192, ms=90, scale=2)
ex.export('overdrive-aura', [aura_frame(i) for i in range(8)], feet96, ms=100, scale=4)
ex.export('overdrive-afterimage', [afterimage_frame(i) for i in range(4)], (round(30 / 64, 4), round(2 / 64, 4)), ms=80, scale=6)
ex.export('taunt-pulse', [taunt_frame(i) for i in range(9)], (0.5, round((THT - TCY) / THT, 4)), ms=80, scale=3)
ex.export('taunt-mark', [mark_frame(i) for i in range(6)], (0.5, 0.5), ms=110, scale=10)
base = (0.5, round((MH - MBY) / MH, 4))
ex.export('mini-barrier-spawn', [mini_spawn_frame(i) for i in range(5)], base, ms=80, scale=8)
ex.export('mini-barrier-idle', [mini_idle_frame(i) for i in range(4)], base, ms=140, scale=8)
ex.export('mini-barrier-despawn', [mini_despawn_frame(i) for i in range(4)], base, ms=90, scale=8)
ex.export('royal-reboot', [reboot_frame(i) for i in range(12)], feet192, ms=90, scale=2)
ex.export('overdrive-end', [powerdown_frame(i) for i in range(7)], feet96, ms=100, scale=4)
