// The arcane orb's body, shared by its flight, cast and collapse: violet-navy core, churning bands, a razor rim lit from the top-left.
import { TAU } from "./_kit.js";

/** churn 0..1 turns the bands one full time. energy 0..1 is how much of the surface they cover. */
export function sphere(ink, x, y, r, C, V, churn, energy = 1) {
  const R = Math.ceil(r + 1), ax = 0.5, ca = Math.cos(ax), sa = Math.sin(ax);
  for (let j = -R; j <= R; j++) for (let i = -R; i <= R; i++) {
    const d = Math.hypot(i, j);
    if (d > r + 0.3) continue;
    const lit = -(i * 0.6 + j * 0.8) / Math.max(d, 1);
    if (d > r - 0.75) { ink.px(x + i, y + j, lit > 0.35 ? C[6] : lit > -0.25 ? C[4] : C[2]); continue; }
    if (r < 4) { ink.px(x + i, y + j, V); continue; }
    // the point on the sphere, turned about a tilted axis: bands that really wrap round it
    const nx = i / r, ny = j / r, nz = Math.sqrt(Math.max(0, 1 - nx * nx - ny * ny));
    const px = nx * ca + ny * sa, py = -nx * sa + ny * ca, lon = Math.atan2(px, nz);
    const v = Math.sin(py * 7.2 + Math.sin(lon * 2 - churn * TAU) * 1.25 + Math.sin(lon + churn * TAU * 2 + 1) * 0.6);
    const edge = d > r - 1.9;
    const band = v - (1 - energy) * 1.6;
    ink.px(x + i, y + j, band > 0.93 && lit > -0.5 ? C[5] : band > 0.62 ? (lit < -0.45 ? C[3] : C[4]) : band > 0.3 ? (lit < -0.2 ? C[2] : C[3]) : edge ? C[1] : d < r * 0.62 ? V : C[0]);
  }
}

/** One side (near or far) of a tilted ring with two gaps. */
export function ring(ink, x, y, r, flat, tilt, spin, near, cols, gap = 0.13) {
  const c = Math.cos(tilt), s = Math.sin(tilt);
  ink.path((v) => {
    const a = (near ? 0 : Math.PI) + v * Math.PI, X = Math.cos(a) * r, Y = Math.sin(a) * r * flat;
    return [x + X * c - Y * s, y + X * s + Y * c];
  }, 120, (v) => {
    const g = (((((near ? 0 : 0.5) + v / 2) * TAU + spin) / Math.PI) % 1 + 1) % 1;
    return g < gap ? 0 : g < gap + 0.13 ? cols[0] : cols[1];
  });
}
