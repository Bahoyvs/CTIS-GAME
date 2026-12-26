// Kerem, ultimate, K39: burning floor, 0.6H, laid under the orb and the thread.
import { base, trace } from "./_trace.js";

export const meta = { ...base, name: "Kerem burn trace medium", desc: "A dim dab of burning floor, 0.6H, laid under the orb and the thread: it catches, burns low and cools.", size: [56, 42], origin: [28, 26] };

export const draw = (p, t, o) => trace(p, t, o, { rx: 19, flames: 7, tall: [6, 12] });
