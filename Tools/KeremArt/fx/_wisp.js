// The little spirit itself, shared by every spirit effect: a dark-cored teardrop, thin bright rim, one diamond eye-glint, a tail that curls up like a flame.
import { TAU } from "./_kit.js";

/**
 * (x, y) is the middle of the head. phase 0..1 sways the tail one full time. size scales it (1 = 16 px tall).
 * hot 0..1 brightens the rim. blink closes the eye.
 */
export function wisp(ink, x, y, C, V, { phase = 0, size = 1, hot = 0, blink = false } = {}) {
  x = Math.round(x); y = Math.round(y); // whole pixels, so bobbing never changes its shape
  const spine = [[x, y, 4.6 * size]];
  for (let i = 1; i <= 22; i++) {
    const v = i / 22, sway = Math.sin((phase - v * 0.4) * TAU) * 1.3 * v;
    // an S: up and to the left, then flicking back to the right
    spine.push([x + (sway - 2.8 * Math.sin(v * 3.9) + 1.2 * v) * size, y - 11.4 * v * size, (4 * (1 - v) ** 1.35 + 0.5) * size]);
  }
  const R = Math.ceil(18 * size);
  for (let j = -R; j <= R; j++) for (let i = -R; i <= R; i++) {
    const X = Math.round(x) + i, Y = Math.round(y) + j;
    let d = 99;
    for (const [sx, sy, r] of spine) d = Math.min(d, Math.hypot(X - sx, Y - sy) - r);
    if (d > 0.1) continue;
    const up = (y - Y) / (10 * size), left = (X - x) + (Y - y) * 0.8 < 0;
    if (d > -1) ink.px(X, Y, up > 0.7 ? C[up > 0.98 ? 3 : 4] : left ? C[hot > 0.5 ? 6 : 5] : C[hot > 0.5 ? 5 : 4]);
    else ink.px(X, Y, d > -2 && !left ? C[2] : hot > 0.8 ? C[4] : V);
  }
  if (size < 0.7) return;
  const ex = x + 1, ey = y;
  if (blink) for (const i of [-1, 0, 1]) ink.px(ex + i, ey, C[3]);
  else {
    for (const [i, j] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) ink.px(ex + i, ey + j, C[5]);
    ink.px(ex, ey, C[6]);
  }
}

/** A triangle outline pointing up, for the spirit's birth and end. */
export function tri(ink, x, y, r, cols, fill) {
  const v = [-90, 30, 150].map((a) => [x + Math.cos((a * TAU) / 360) * r, y + Math.sin((a * TAU) / 360) * r]);
  const side = (a, b, X, Y) => ((b[0] - a[0]) * (Y - a[1]) - (b[1] - a[1]) * (X - a[0])) / Math.hypot(b[0] - a[0], b[1] - a[1]);
  const R = Math.ceil(r) + 1;
  for (let j = -R; j <= R; j++) for (let i = -R; i <= R; i++) {
    const X = Math.round(x) + i, Y = Math.round(y) + j, d = Math.min(side(v[0], v[1], X, Y), side(v[1], v[2], X, Y), side(v[2], v[0], X, Y));
    if (d < -0.2) continue;
    if (d < 0.9) ink.px(X, Y, cols[Y < y ? 0 : 1]);
    else if (fill) ink.px(X, Y, fill);
  }
}
