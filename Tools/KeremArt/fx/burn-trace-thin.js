// Kerem, ultimate, K39: burning floor, 0.25H, laid under the shard bolts.
import { base, trace } from "./_trace.js";

export const meta = { ...base, name: "Kerem burn trace thin", desc: "A dim dab of burning floor, 0.25H, laid under the shard bolts: it catches, burns low and cools.", size: [30, 28], origin: [15, 18] };

export const draw = (p, t, o) => trace(p, t, o, { rx: 8, flames: 3, tall: [5, 9] });
