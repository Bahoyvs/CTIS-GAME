// Kerem, ultimate, K39: burning floor, 1.5H, under an explosion.
import { base, trace } from "./_trace.js";

export const meta = { ...base, name: "Kerem burn trace patch", desc: "A dim dab of burning floor, 1.5H, under an explosion: it catches, burns low and cools.", size: [116, 78], origin: [58, 48] };

export const draw = (p, t, o) => trace(p, t, o, { rx: 47, flames: 20, tall: [8, 15] });
