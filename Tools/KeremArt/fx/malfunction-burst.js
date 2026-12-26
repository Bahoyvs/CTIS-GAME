// Kerem, passive, K16: a killed enemy's spot glitches inward to a dark point and bursts. Three seeds.
import { AQUA, VIOLET, ramp, Ink, TAU, outCubic, rnd, chip, clamp01 } from "./_kit.js";
import { fit } from "../../core/index.js";

const FPS = 30, N = 14, BANG = 3;
const FLOOR = 36; // the ring lies this far below the middle of the body

export const meta = {
  name: "Kerem malfunction burst",
  desc: "Glitching horizontal slices implode into a violet-cored point, then a faceted aquamarine shockwave, triangular shards and a thin floor ring burst out.",
  tags: ["kerem", "explosion", "arcane", "glitch", "death"],
  size: [128, 130],
  origin: [64, 62],
  duration: N / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, violet: VIOLET, seed: 1 },
};

export function draw(p, t, o) {
  const C = ramp(o), V = fit([o.violet], 1)[0], f = Math.floor(t * FPS + 1e-6), ink = new Ink();
  if (f >= N) return;

  if (f < BANG) {
    // implosion: the body's outline as torn horizontal slices, squeezed in and knocked sideways a new way every frame
    const R = rnd(o.seed * 31 + f), h = [25, 15, 6][f], w = [17, 12, 7][f], jolt = [5, 9, 6][f];
    for (let y = -h; y <= h;) {
      const tall = 1 + Math.floor(R(0, 3)), gap = 1 + Math.floor(R(0, 2.4)), half = w * Math.sqrt(1 - (y / (h + 1)) ** 2) * R(0.6, 1.15), dx = R(-jolt, jolt);
      const col = R() < 0.24 ? C[5] : R() < 0.6 ? C[4] : C[3];
      for (let j = 0; j < tall && y + j <= h; j++) for (let x = Math.round(dx - half); x <= dx + half; x++) {
        const edge = x < dx - half + 2 || x > dx + half - 2;
        ink.px(x, y + j, edge ? col : j === 0 ? C[2] : C[1]);
      }
      y += tall + gap;
    }
    core(ink, [3, 5, 7][f], C, V, f === 2);
    return ink.flush(p, C[3], 0.3);
  }

  const k = f - BANG, u = (k + 1) / (N - BANG), R = rnd(o.seed * 17 + 5);

  // floor ring: thin 2:1 ellipse, breaks into arcs as it opens
  const r = 14 + 41 * outCubic(u * 1.25), off = R(0, 1);
  if (k < 9) ink.path((v) => [Math.cos(v * TAU) * r, FLOOR + (Math.sin(v * TAU) * r) / 2], 360, (v) => {
    const g = ((v + off) * 5) % 1;
    return k > 2 && g < (k - 2) * 0.13 ? 0 : [C[5], C[5], C[4], C[4], C[3], C[3], C[2], C[2], C[2]][k];
  });

  // shockwave: a crooked polygon of flat facets, lit from the top-left; its band thins, then the facets come apart
  const n = 10, R1 = 13 + 27 * outCubic(u * 1.3), band = [9, 7.5, 5.5, 4, 2.8, 1.9, 1.2][k] ?? 0, vs = [];
  const start = R(0, TAU);
  for (let i = 0; i < n; i++) vs.push([start + ((i + (i ? R(-0.2, 0.2) : 0)) / n) * TAU, (i % 2 ? 0.9 : 1.14) * R(0.95, 1.05)]);
  const drop = Array.from({ length: n }, () => R(0, 1));
  if (band) for (let y = -50; y <= 50; y++) for (let x = -50; x <= 50; x++) {
    const a = (((Math.atan2(y, x) - start) % TAU) + TAU) % TAU;
    let i = n - 1;
    while (i > 0 && a < vs[i][0] - start) i--;
    const [a0, m0] = vs[i], [a1, m1] = vs[(i + 1) % n];
    const p0 = [Math.cos(a0) * m0 * R1, Math.sin(a0) * m0 * R1], p1 = [Math.cos(a1) * m1 * R1, Math.sin(a1) * m1 * R1];
    const ex = p1[0] - p0[0], ey = p1[1] - p0[1], L = Math.hypot(ex, ey), nx = ey / L, ny = -ex / L; // outward
    const d = (p0[0] - x) * nx + (p0[1] - y) * ny; // depth behind the facet's outer edge
    if (d < 0 || d > band) continue;
    if (k > 2) { // gaps open at the corners
      const along = ((x - p0[0]) * ex + (y - p0[1]) * ey) / (L * L), g = (k - 2) * (0.05 + drop[i] * 0.07);
      if (along < g || along > 1 - g) continue;
    }
    const lit = -nx * 0.5 - ny * 0.85;
    const c = lit > 0.35 ? 5 : lit > -0.3 ? 4 : 3, dim = k < 2 ? 0 : k < 4 ? 1 : 2;
    ink.px(x, y, C[Math.max(1, d < 1.2 ? Math.min(6, c + 1) - (dim ? dim - 1 : 0) - (k > 2 ? 1 : 0) : c - dim)]);
  }

  // hot middle: white star for the first two frames of the bang, dark core eaten away behind it
  if (k < 3) {
    const L = [17, 12, 6][k];
    for (let y = -L; y <= L; y++) for (let x = -L; x <= L; x++) {
      const q = Math.sqrt(Math.abs(x) / L) + Math.sqrt(Math.abs(y) / (L * 0.8));
      if (q < 1.02) ink.px(x, y, k < 2 ? (q < 0.88 ? C[6] : C[5]) : C[5]);
    }
  }

  // shards: sharp triangles thrown clear, falling a little and shrinking to nothing
  for (let i = 0; i < 11; i++) {
    const a = (i / 11) * TAU + R(-0.24, 0.24), far = R(36, 50), size = R(3, 5.4), spin = R(-3, 3), late = R(0, 0.12);
    const q = clamp01((u - late) / (1 - late)), s = size * (1 - q ** 1.7);
    if (q <= 0 || s < 0.7) continue;
    const x = Math.cos(a) * (8 + far * outCubic(q)), y = Math.sin(a) * (8 + far * 0.8 * outCubic(q)) + 9 * q * q;
    chip(ink, x, y, a + spin * q, s, k < 3 ? [C[6], C[5], C[3]] : k < 6 ? [C[5], C[4], C[2]] : [C[4], C[3], C[2]]);
  }

  // two leftover glitch slices hang where the body was
  if (k > 1 && k < 7) for (let i = 0; i < 3; i++) {
    const y = Math.round(R(-13, 13)), x = R(-9, 9) + (k % 2 ? 3 : -2), w = R(4, 9) * (1 - (k - 2) / 6);
    for (let j = -w; j <= w; j++) ink.px(x + j, y, k < 5 ? C[3] : C[2]);
  }
  ink.flush(p, C[3], [0.46, 0.42, 0.34, 0.26, 0.2, 0.16, 0.12, 0.1, 0.07, 0.05, 0.03][k]);
}

/** The point everything falls into: violet, with a thin rim that turns white on the last frame. */
function core(ink, r, C, V, hot) {
  for (let y = -r; y <= r; y++) for (let x = -r; x <= r; x++) {
    const d = Math.hypot(x, y);
    if (d <= r + 0.3) ink.px(x, y, d > r - 0.8 ? (hot || x + y < 0 ? C[6] : C[4]) : d > r - 1.8 ? C[0] : V);
  }
}
