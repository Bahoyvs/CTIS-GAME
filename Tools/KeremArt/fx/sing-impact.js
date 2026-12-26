// Kerem, ultimate, K36: he lands like a meteor. Origin: his feet. Option `part`: "ground", "front" or "all".
import { AQUA, VIOLET, ramp, Ink, TAU, outCubic, outQuint, rnd, clamp01, chip } from "./_kit.js";
import { fit } from "../../core/index.js";

const FPS = 30, N = 21;

export const meta = {
  name: "Kerem singularity impact",
  desc: "A two-frame white flash, a domed burst of energy, two shock rings at different speeds, radial cracks glowing and cooling, and shards raining back down.",
  tags: ["kerem", "impact", "explosion", "ground"],
  size: [296, 260],
  origin: [148, 180],
  duration: N / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, violet: VIOLET, seed: 9, part: "all" },
};

export function draw(p, t, o) {
  const C = ramp(o), V = fit([o.violet], 1)[0], f = Math.floor(t * FPS + 1e-6), G = new Ink(), F = new Ink(), R = rnd(o.seed), u = (f + 1) / N;
  if (f >= N) return;
  const oval = (r, w, col, gap, off = 0) => { for (let d = 0; d < w; d += 1.2) G.path((v) => [Math.cos(v * TAU) * (r - d), (Math.sin(v * TAU) * (r - d)) / 2], Math.ceil(r * 9), (v) => ((v * 9 + off) % 1 < gap ? 0 : d < 1 ? col : C[Math.max(1, C.indexOf(col) - (d < 2.5 ? 1 : 2))])); };

  // the crater: a burnt patch, and cracks racing out from it
  const cr = 40 * outQuint(u * 3), fade = 1 - clamp01((f - 11) / 10);
  for (let y = -22; y <= 22; y++) for (let x = -42; x <= 42; x++) if (Math.hypot(x, y * 2) < cr) G.px(x, y, V, 0.6 * fade);
  for (let i = 0; i < 13; i++) {
    const a = (i / 13) * TAU + R(-0.16, 0.16), L = R(62, 128) * outCubic((f + 1) / 5), seg = 7, pts = [[Math.cos(a) * 10, Math.sin(a) * 5]];
    for (let k = 1; k <= seg; k++) { const b = a + R(-0.2, 0.2), r = 10 + (L * k) / seg; pts.push([Math.cos(b) * r, (Math.sin(b) * r) / 2]); }
    const hot = f - R(0, 3), dead = clamp01((f - 9 - R(0, 3)) / 8); // it cools from its tip back to the middle
    for (let k = 0; k < seg; k++) {
      const [A, B] = [pts[k], pts[k + 1]], along = k / seg;
      if (along > 1 - dead) continue;
      const c = C[Math.max(1, (hot < 3 ? 6 : hot < 6 ? 5 : hot < 10 ? 4 : hot < 14 ? 3 : 2) - (along > 0.6 ? 1 : 0))];
      for (const d of along < 0.55 && f < 12 ? [0, 1] : [0]) G.path((v) => [A[0] + (B[0] - A[0]) * v, A[1] + (B[1] - A[1]) * v + d], 40, () => (d ? C[Math.max(1, C.indexOf(c) - 1)] : c));
    }
  }
  // two shock rings: a fast thin one and a heavy slow one
  const r1 = 24 + 122 * outCubic((f + 1) / 9), r2 = 14 + 92 * outCubic((f + 1) / 15);
  if (f < 10) oval(r1, f < 4 ? 3.6 : 2.4, C[[6, 6, 5, 5, 4, 4, 3, 3, 2, 2][f]], f < 4 ? 0 : (f - 3) * 0.13, 0.2);
  if (f > 0 && f < 17) oval(r2, f < 7 ? 6 : f < 11 ? 3.6 : 1.2, C[f < 4 ? 6 : f < 8 ? 5 : f < 12 ? 4 : f < 15 ? 3 : 2], f < 8 ? 0 : (f - 7) * 0.1, 0.6);

  // the dome: a hard-rimmed half sphere that opens from the bottom
  if (f > 0 && f < 11) {
    const k = f - 1, r = 40 + 62 * outCubic((k + 1) / 7), band = [15, 11, 8, 6, 4.4, 3, 2.2, 1.6, 1.2, 1][k], torn = clamp01((k - 3) / 7);
    for (let y = -Math.ceil(r); y <= r / 2; y++) for (let x = -Math.ceil(r); x <= r; x++) {
      const e = y < 0 ? Math.hypot(x, y * 1.06) : Math.hypot(x, y * 2), d = r - e;
      if (d < 0 || (y > 0 && k > 3)) continue;
      const a = Math.atan2(y, x), lit = (-x * 0.5 - y * 0.85) / Math.max(1, e);
      const facet = Math.floor(((a + 4) * 11) / TAU), g = (((a + 4) * 11) / TAU) % 1;
      if (d > band * (0.75 + 0.5 * ((facet * 7) % 5) / 5)) { if (k < 5 && y < 0) F.px(x, y, C[k < 2 ? 3 : 2], [0.6, 0.45, 0.32, 0.2, 0.1][k]); continue; }
      if (g < torn * 1.05) continue;
      F.px(x, y, d < 1.3 ? C[k < 4 ? 6 : k < 7 ? 5 : 4] : lit > 0.3 ? C[k < 3 ? 5 : 4] : C[k < 3 ? 4 : 3], k < 6 ? 1 : 0.85);
    }
  }
  // the flash: white, two frames
  if (f < 3) {
    const L = [92, 124, 60][f], T = [34, 26, 9][f];
    for (let y = -70; y <= 40; y++) for (let x = -L; x <= L; x++) {
      const s = Math.sqrt(Math.abs(x) / L) + Math.sqrt(Math.abs(y) / (L * 0.52)), c = Math.abs(x) / (T * 2.1) + Math.abs(y) / (T * 1.25);
      if (s <= 1 || c <= 1) F.px(x, y, f < 2 ? (s < 0.9 || c < 0.86 ? C[6] : C[5]) : C[5]);
    }
  }
  // shards: thrown high, turning over, raining down again; they are gone before they settle
  for (let i = 0; i < 20; i++) {
    const a = (i / 20) * TAU + R(-0.15, 0.15), far = R(40, 128), up = R(60, 150), size = R(3, 6.4), spin = R(-7, 7), life = R(0.72, 1), q = (f - 0.5) / (N * life);
    if (q <= 0 || q >= 1) continue;
    const x = Math.cos(a) * far * outCubic(q * 0.9), y = (Math.sin(a) * far * outCubic(q * 0.9)) / 2 - 4 * up * q * (1 - q) * (q < 0.5 ? 1 : 0.98), s = size * (1 - q ** 4);
    if (q > 0.45) F.path((v) => [x, y - 4 - v * 11 * q], 12, (v) => C[v < 0.4 ? 3 : 2]);
    chip(F, x, y, a + spin * q, s, q < 0.3 ? [C[6], C[5], C[3]] : q < 0.7 ? [C[5], C[4], C[2]] : [C[4], C[3], C[1]]);
  }
  if (o.part !== "front") G.flush(p, C[3], 0.4 * (1 - u));
  if (o.part !== "ground") F.flush(p, C[3], f < 3 ? 0.6 : 0.36 * (1 - u));
}
