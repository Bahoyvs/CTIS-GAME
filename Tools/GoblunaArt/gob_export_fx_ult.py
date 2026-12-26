import os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from gob_fx_ult import *
from gob_fx_s2 import burn, BURN
from gob_export_fx_s2 import export, pv   # noqa (re-exports S2 too: harmless, deterministic)

export('Ultimate', 'activation', [activation(i) for i in range(10)], pv(48, 92, 96, 96))
export('Ultimate', 'aura-back', [aura_back(i) for i in range(8)], pv(AFX, AFY, AW, AH))
export('Ultimate', 'aura-front', [aura_front(i) for i in range(8)], pv(AFX, AFY, AW, AH))
export('Ultimate', 'blast', [blast(i) for i in range(8)], pv(21.5, 15.5, 32, 32))
export('Ultimate', 'trail-puff', [puff(i) for i in range(5)], (0.5, 0.5))
export('Ultimate', 'send', [send(i) for i in range(7)], pv(32, 62, 64, 64))
export('Ultimate', 'arrival', [arrival(i) for i in range(7)], pv(23.5, 25.5, 48, 48))
export('Ultimate', 'pass-hit', [pass_hit(i) for i in range(5)], (0.5, 0.5))
export('Ultimate', 'end', [ult_end(i) for i in range(6)], pv(AFX, AFY, AW, AH))
