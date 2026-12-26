// The singularity Kerem carries in Ultimate Mode (K38), shared by the change into it (K37), the aura and its end (K44).
// Everything is measured from the middle of his body: his head is at -31, his feet at +31.
import { TAU } from "./_kit.js";

/** The orbit rings: [centre y, tilt, half width, half height, direction, which half is in front]. Their front halves pass over his head and under his feet. */
export const ORBITS = [[25, -0.16, 55, 13, 1, 1], [-27, 0.2, 47, 11, -1, -1]];
export const DISC = { x: 0, y: -17, r: 25 };

export const orbitPoint = ([cy, tilt, rx, ry], a) => {
  const x = Math.cos(a) * rx, y = Math.sin(a) * ry;
  return [x * Math.cos(tilt) - y * Math.sin(tilt), cy + x * Math.sin(tilt) + y * Math.cos(tilt)];
};

/** One half of a ring. front: the near one. u loops it. torn 0..1 opens it up. */
export function orbit(ink, C, k, u, front, torn = 0) {
  const O = ORBITS[k], [, , , , dir, near] = O;
  ink.path((v) => orbitPoint(O, v * TAU), 480, (v) => {
    if (Math.sin(v * TAU) * near > 0 !== front) return 0;
    const g = (((v - dir * u) * 3) % 1 + 1) % 1, e = dir > 0 ? g : 1 - g; // three runs of light, each with a gap ahead of it
    if (g < 0.09 + torn * 0.9) return 0;
    return front ? (e > 0.88 ? C[6] : e > 0.6 ? C[5] : C[4]) : e > 0.88 ? C[4] : e > 0.5 ? C[3] : C[2];
  });
}

/** The dark disc behind his shoulders with its thin bright accretion ring. size 0..1. */
export function disc(ink, C, V, u, size = 1, bright = 1) {
  const { x: X, y: Y, r } = DISC, R = r * size;
  if (R < 2) return;
  for (let y = -Math.ceil(R) - 1; y <= R + 1; y++) for (let x = -Math.ceil(R) - 1; x <= R + 1; x++) {
    const d = Math.hypot(x, y);
    if (d > R + 0.4) continue;
    if (d > R - 1.1) { // the rim: two hot stretches run round it
      const g = (((Math.atan2(y, x) / TAU - u) * 2) % 1 + 1) % 1;
      ink.px(X + x, Y + y, C[Math.max(2, (g > 0.8 ? 6 : g > 0.5 ? 5 : g > 0.2 ? 4 : 3) - (bright < 1 ? 1 : 0))]);
    } else ink.px(X + x, Y + y, d > R - 2.4 ? C[1] : d > R * 0.62 ? V : C[0], 0.92);
  }
  // matter falling in: a flat tilted swirl across it, seen on both sides
  ink.path((v) => { const a = v * TAU, w = R * 1.62; const px = Math.cos(a) * w, py = Math.sin(a) * w * 0.2; return [X + px * 0.96 - py * 0.28, Y + 2 + px * 0.28 + py * 0.96]; }, 360, (v) => {
    const g = (((v - u) * 2) % 1 + 1) % 1;
    return g < 0.16 ? 0 : g > 0.86 ? C[6] : g > 0.55 ? C[5] : C[g > 0.34 ? 4 : 3];
  });
}
