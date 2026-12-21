"""usage: python iw_export_fx_heal.py <project root>   (D4-D6)"""
import sys
from iw_exportlib import *
from iw_fx_heal import *

ex = Exporter(sys.argv[1], 'PassiveShield')
ex.export('energy-wave-heal', [wave_frame(i) for i in range(8)], (0.5, round((80 - D4Y) / 80, 4)), ms=100, scale=3)       # pivot = ground centre
ex.export('heal-received', [ally_heal_frame(i) for i in range(6)], (0.5, round(4 / 48, 4)), ms=110, scale=8)             # pivot = ally's feet
ex.export('deployment-pickup', [pickup_frame(i) for i in range(7)], (0.5, 0.5), ms=90)                                  # pivot = the gauntlet
