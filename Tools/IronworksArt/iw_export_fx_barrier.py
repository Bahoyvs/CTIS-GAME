"""usage: python iw_export_fx_barrier.py <project root>   (E1-E7, Skill 1 Hex Barrier)"""
import sys
from iw_exportlib import *
from iw_fx_barrier import *

ex = Exporter(sys.argv[1], 'Skill1')
ground = (0.5, round((CH - CYB) / CH, 4))                       # pivot = centre of the hexagonal zone on the floor
ex.export('hex-barrier-projectile', [proj_frame(i) for i in range(6)], (0.5, 0.5), ms=70, scale=8)
ex.export('hex-barrier-deploy', [deploy_frame(i) for i in range(10)], ground, ms=90, scale=3)
ex.export('hex-barrier-idle', [idle_frame(i) for i in range(8)], ground, ms=120, scale=3)
ex.export('hex-barrier-hit', [hit_frame(i) for i in range(4)], (0.5, 0.5), ms=70, scale=8)
ex.export('hex-barrier-destroyed', [destroy_frame(i) for i in range(8)], ground, ms=90, scale=3)
ex.export('hex-barrier-pickup', [pickup_frame(i) for i in range(8)], ground, ms=90, scale=3)
ex.export('dr-buff', [buff_frame(i) for i in range(6)], (0.5, 0.5), ms=110, scale=8)
