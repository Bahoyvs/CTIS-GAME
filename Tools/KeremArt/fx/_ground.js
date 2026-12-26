// Convergence follows the mouse, so its floor art has no fixed direction. The game draws these four effects itself at the
// real angle and size (Scripts/VFX/KeremGroundFx.cs is a port of converge-preview/pull/line/push). `dir` is in degrees.
export const TILT = Math.SQRT1_2; // the camera looks down at 45 degrees: how much floor depth and height shrink on screen

/** Floor to screen: a = along the aim, s = to its side, h = height, all in px (64 = 1 unit). */
export function ground(deg) {
  const c = Math.cos((deg * Math.PI) / 180), n = Math.sin((deg * Math.PI) / 180);
  return (a, s, h = 0) => [a * c - s * n, -(a * n + s * c + h) * TILT];
}
export const smooth = (u) => { const v = Math.max(0, Math.min(1, u)); return v * v * (3 - 2 * v); };
/** A flat triangle in screen px. Pixels are see-through: the enemies it runs over stay readable. */
export function tri(ink, A, B, C, color, a = 1) {
  const side = (p, q, x, y) => (q[0] - p[0]) * (y - p[1]) - (q[1] - p[1]) * (x - p[0]), w = side(A, B, C[0], C[1]) < 0 ? -1 : 1;
  const xs = [A[0], B[0], C[0]], ys = [A[1], B[1], C[1]];
  for (let y = Math.floor(Math.min(...ys)); y <= Math.ceil(Math.max(...ys)); y++) for (let x = Math.floor(Math.min(...xs)); x <= Math.ceil(Math.max(...xs)); x++)
    if (side(A, B, x, y) * w >= 0 && side(B, C, x, y) * w >= 0 && side(C, A, x, y) * w >= 0) ink.px(x, y, color, a);
}
export const BODY = 48; // the thread runs this high above the floor, through their middles
export const LEN = 320; // the line: 5H, the skill's lineLength
