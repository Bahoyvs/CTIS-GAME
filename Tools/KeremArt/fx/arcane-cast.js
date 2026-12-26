// Kerem, skill 1, K22: the orb swells at his hands, then it is fired. Option `dir` 0..15 turns it (16 angles, clockwise).
// The visible orb leaves on frame FIRE: KeremShardVisual holds it back that long.
import { AQUA, VIOLET, ramp, Ink, TAU, outCubic, rnd, chip } from "./_kit.js";
import { sphere } from "./_orb.js";
import { fit } from "../../core/index.js";

const FPS = 30, N = 8, FIRE = 3;

export const meta = {
  name: "Kerem arcane cast",
  desc: "The orb swells as two rings tighten round it, then a recoil burst: a flat oval pressure ring facing forward and streaking shards.",
  tags: ["kerem", "muzzle", "arcane", "directional"],
  size: [104, 104],
  origin: [52, 52],
  duration: N / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, violet: VIOLET, seed: 6, dir: 0 },
};

export function draw(p, t, o) {
  const C = ramp(o), V = fit([o.violet], 1)[0], f = Math.floor(t * FPS + 1e-6), turn = (o.dir / 16) * TAU, ink = new Ink(turn), R = rnd(o.seed);
  if (f >= N) return;
  const at = (x, y) => [x * ink.cs - y * ink.sn, x * ink.sn + y * ink.cs];

  if (f < FIRE) {
    const r = [27, 19, 13][f];
    for (const s of [-1, 1]) ink.path((v) => {
      const a = v * TAU, x = Math.cos(a) * r, y = Math.sin(a) * r * 0.42, c = Math.cos(s * 0.55), n = Math.sin(s * 0.55);
      return [x * c - y * n, x * n + y * c];
    }, 200, (v) => { const g = ((v * 2 + s * f * 0.16 + 1) % 1); return g < 0.14 ? 0 : g < 0.36 ? C[6] : [C[3], C[4], C[5]][f]; });
    sphere(ink, 0, 0, [4, 7.5, 11][f], C, V, f * 0.12, 0.9);
    return ink.flush(p, C[3], 0.28 + f * 0.1);
  }

  const k = f - FIRE, u = (k + 1) / (N - FIRE);
  // pressure ring: a tall thin oval standing across the shot, thrown forward, thinning and tearing open
  const X = 8 + 12 * outCubic(u), ry = 10 + 21 * outCubic(u), rx = ry * 0.3, w = [3.2, 2.6, 1.8, 1.1, 0.8][k];
  ink.fill(X, 0, ry + 4, (x, y) => {
    const e = Math.hypot((x - X) / rx, y / ry), d = (1 - e) * rx * (0.55 + 0.6 * Math.abs(y) / ry), a = Math.atan2(y / ry, (x - X) / rx);
    if (d < 0 || d > w) return 0;
    if (k > 1 && ((a / TAU) * 6 + 6.2) % 1 < (k - 1) * 0.24) return 0;
    const front = x > X;
    return d < 1 ? C[[6, 6, 5, 4, 3][k]] : front ? C[[5, 4, 3, 3, 2][k]] : C[[4, 3, 2, 2, 2][k]];
  });
  // recoil: a short hot flash where the orb was
  if (k < 2) {
    const L = [16, 9][k];
    ink.fill(2, 0, L + 2, (x, y) => { const q = Math.sqrt(Math.abs(x - 2) / L) + Math.sqrt(Math.abs(y) / (L * 0.7)); return q < 1 ? (k === 0 || q < 0.7 ? C[6] : C[5]) : 0; });
  }
  // streaking shards: long thin triangles, forward in a narrow fan, two kicked back
  for (let i = 0; i < 7; i++) {
    const back = i > 4, a = back ? Math.PI + (i === 5 ? 0.55 : -0.55) : (i - 2) * 0.27 + R(-0.05, 0.05), far = back ? 17 : i === 2 ? 35 : R(24, 31), L = (back ? 7 : i === 2 ? 24 : R(15, 20)) * (1 - u * 0.75);
    const d = 9 + far * outCubic(u), ca = Math.cos(a), sa = Math.sin(a);
    if (L < 1.5) continue;
    ink.fill(d * ca, d * sa, L + 2, (x, y) => {
      const q = x * ca + y * sa - d, s = Math.abs(-x * sa + y * ca);
      if (q > L * 0.5 || q < -L * 0.5) return 0;
      return s <= 1.7 * (0.5 - q / L) * (1 - u * 0.4) + 0.35 ? (k < 1 ? C[6] : q > 0 ? C[k < 3 ? 5 : 4] : C[k < 3 ? 4 : 2]) : 0;
    });
  }
  for (let i = 0; i < 4; i++) {
    const a = R(-0.9, 0.9), [x, y] = at(Math.cos(a) * (12 + 22 * outCubic(u)), Math.sin(a) * (12 + 24 * outCubic(u)));
    chip(ink, x, y, a + turn + k, 2.8 * (1 - u * 0.8), [C[5], C[4], C[2]]);
  }
  ink.flush(p, C[3], [0.5, 0.36, 0.24, 0.14, 0.07][k]);
}
