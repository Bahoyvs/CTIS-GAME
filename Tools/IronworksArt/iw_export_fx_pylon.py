"""usage: python iw_export_fx_pylon.py <project root>   (F1-F10, Skill 2 Magnetic Pylon)"""
import sys
from iw_exportlib import *
import iw_fx_pylon as P
import iw_fx_tether as T

ex = Exporter(sys.argv[1], 'Skill2')
base = (0.5, round((P.H - P.BY) / P.H, 4))                        # pivot = where the shaft meets the floor
ex.export('pylon-projectile', [P.proj_frame(i) for i in range(6)], (0.5, 0.5), ms=70, scale=8)
ex.export('pylon-deploy', [P.deploy_frame(i) for i in range(9)], base, ms=100, scale=4)
ex.export('pylon-idle', [P.idle_frame(i) for i in range(8)], base, ms=120, scale=4)
ex.export('pylon-destroyed', [P.destroy_frame(i) for i in range(7)], base, ms=100, scale=4)
ex.export('pylon-fold', P.fold_frames(), base, ms=80, scale=4)
ex.export('tether-beam', [T.tether_frame(i) for i in range(6)], (0.0, 0.5), ms=90, scale=8)
ex.export('tether-pulse-bead', [T.bead_frame(i) for i in range(5)], (round(57 / 64, 4), 0.5), ms=70, scale=6)
ex.export('tether-pulse-pop', [T.pop_frame(i) for i in range(5)], (0.5, 0.5), ms=80, scale=8)
ex.export('tether-zap', [T.zap_frame(i) for i in range(5)], (0.5, round((32 - 22) / 32, 4)), ms=80, scale=8)
ex.export('slowed-overlay', [T.dial_frame(i) for i in range(4)], (0.5, 0.5), ms=160, scale=10)
ex.export('pylon-retract-stream', [T.stream_frame(i) for i in range(8)], (round(8 / 64, 4), 0.5), ms=70, scale=4)
ex.export('pylon-ally-burst', [T.charge_frame(i) for i in range(8)], (round(36 / 64, 4), 0.5), ms=80, scale=4)
ex.export('speed-trail', [T.trail_frame(i) for i in range(4)], (round(40 / 48, 4), round((32 - 26) / 32, 4)), ms=90, scale=8)
