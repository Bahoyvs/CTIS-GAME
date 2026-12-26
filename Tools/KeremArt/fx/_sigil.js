// The 4-segment diamond rune (K05), shared by its loops, its ticks and the completion pop.
import { TAU } from "./_kit.js";

const A = 30, B = 15; // half width and half height: 1.0H wide, 2:1
// fill order starts at the front, where the enemy standing on it hides the least
const SIDES = [[1, 1], [-1, 1], [-1, -1], [1, -1]];

/**
 * One side of the rune. style: "off" (a faint outline) or [outer, body, inner] colors. gap: how far the piece stops
 * short of the corners (0 = joined). out: pushed away from the middle, in px. to: filled up to this share.
 */
export function segment(ink, C, i, style, { gap = 0.13, out = 0, to = 1 } = {}) {
  const [sx, sy] = SIDES[i], ox = sx * out, oy = sy * out * 0.5;
  for (let y = -B - 6; y <= B + 6; y++) for (let x = -A - 10; x <= A + 10; x++) {
    const dx = (x - ox) * sx, dy = (y - oy) * sy;
    if (dx < 0 || dy < 0 || (gap > 0 && (dx < 0.5 || dy < 0.5))) continue;
    const d = dx / A + dy / B;
    if (d > 1.02 || d < 0.72) continue;
    const s = dy / B / d;
    if (s < gap || s > 1 - gap) continue;
    const outer = d > 0.955, inner = d < 0.785, end = gap > 0 && (s < gap + 0.05 || s > 1 - gap - 0.05);
    if (style === "off") {
      if (outer || inner || end) ink.under(x, y, outer ? C[2] : C[1], outer ? 0.62 : 0.5);
    } else if (s <= gap + (1 - 2 * gap) * to) ink.px(x, y, outer ? style[0] : inner ? style[2] : style[1]);
  }
}

/** The core triangle, lying on the floor. rot in radians, size 0..1. */
export function triangle(ink, rot, size, line, tip) {
  const v = [0, 1, 2].map((k) => [Math.cos(rot + (k * TAU) / 3) * 13 * size, Math.sin(rot + (k * TAU) / 3) * 6.5 * size]);
  for (let k = 0; k < 3; k++) {
    const [p, q] = [v[k], v[(k + 1) % 3]];
    ink.path((u) => [p[0] + (q[0] - p[0]) * u, p[1] + (q[1] - p[1]) * u], 40, () => line);
  }
  for (const [x, y] of v) { ink.px(x, y, tip); ink.px(x + (x > 0 ? -1 : 1), y, tip); }
}
