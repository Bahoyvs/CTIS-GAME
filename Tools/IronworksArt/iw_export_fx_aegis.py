"""usage: python iw_export_fx_aegis.py <project root>"""
import sys
from iw_exportlib import *
from iw_fx_aegis import *

ex = Exporter(sys.argv[1], 'Feature')
ex.export('block-parry-flash', [shield_frame(i) for i in range(6)], (0.5, 0.5), ms=80)
ex.export('shield-gain-pulse', [pulse_frame(i) for i in range(6)], (0.5, 0.5), ms=90)
