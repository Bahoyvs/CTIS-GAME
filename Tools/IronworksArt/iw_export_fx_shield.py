"""usage: python iw_export_fx_shield.py <project root>   (D1-D3; D4-D6 are exported by iw_export_fx_heal.py)"""
import sys
from iw_exportlib import *
from iw_fx_shield import *

ex = Exporter(sys.argv[1], 'PassiveShield')
piv = (0.5, round((96 - CY) / 96, 4))          # pivot = ground centre of the dome, at the hero's feet
ex.export('shield-form', [form_frame(i) for i in range(8)], piv, ms=100, scale=4)
ex.export('shield-idle', [idle_frame(i) for i in range(8)], piv, ms=120, scale=4)
ex.export('shield-break', [break_frame(i) for i in range(7)], piv, ms=90, scale=4)
