// Kerem, ultimate, K43: the peak of everything he has. Origin: his feet. Option `part`: "ground", "front" or "all".
import { AQUA, VIOLET, ramp, Ink, TAU, outCubic, outQuint, rnd, clamp01, chip } from "./_kit.js";
import { tri } from "./_ground.js";
import { fit } from "../../core/index.js";

const FPS = 30, N = 30, W = 224;

export const meta = {
  name: "Kerem singularity nova",
  desc: "A white diamond flash, a dark violet dome with a blazing edge, three staggered floor rings, twelve great blades flung outward and falling embers.",
  tags: ["kerem", "explosion", "nova", "ultimate"],
  size: [456, 376],
  origin: [228, 256],
  duration: N / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, violet: VIOLET, seed: 11, part: "all" },
};

export function draw(p, t, o) {
  const C = ramp(o), V = fit([o.violet], 1)[0], f = Math.floor(t * FPS + 1e-6), G = new Ink(), F = new Ink(), R = rnd(o.seed);
  if (f >= N) return;

  // ---- the floor ----
  const heal = clamp01((f - 14) / 15);
  const scorch = 150 * outQuint((f + 1) / 6);
  if (f > 0) for (let y = -78; y <= 78; y++) for (let x = -156; x <= 156; x++) {
    const a = Math.atan2(y * 2, x), d = Math.hypot(x, y * 2) / (scorch * (0.92 + 0.08 * Math.sin(a * 9 + 1) + 0.05 * Math.sin(a * 17)));
    if (d < 1 && d > heal * 1.05) G.px(x, y, d < 0.55 ? C[0] : V, (d < 0.55 ? 0.55 : 0.42) * (1 - heal * 0.5));
  }
  for (let i = 0; i < 24; i++) { // rays burnt into it
    const a = (i / 24) * TAU + R(-0.09, 0.09), far = R(90, 210) * outCubic((f + 1) / 7), near = 16 + (far - 16) * clamp01((f - 7 - R(0, 4)) / 13);
    if (near < far - 3) G.path((v) => { const r = near + (far - near) * v; return [Math.cos(a) * r, (Math.sin(a) * r) / 2]; }, 230, (v) => C[Math.max(1, (f < 4 ? 6 : f < 8 ? 5 : f < 14 ? 4 : 3) - (v > 0.7 ? 1 : 0))]);
  }
  for (const [born, reach, wide, life] of [[0, 224, 5, 12], [3, 190, 7, 15], [7, 150, 4, 17]]) { // three rings, one after another
    const k = f - born;
    if (k < 0 || k >= life) continue;
    const r = 20 + (reach - 20) * outCubic((k + 1) / (life * 0.75)), w = Math.max(1, wide * (1 - k / life)), torn = clamp01((k - life * 0.45) / (life * 0.55)), hot = k < 3 ? 6 : k < life * 0.5 ? 5 : k < life * 0.75 ? 4 : 3;
    for (let d = 0; d < w; d += 1.1) G.path((v) => [Math.cos(v * TAU) * (r - d), (Math.sin(v * TAU) * (r - d)) / 2], Math.ceil(r * 9), (v) => ((v * 14 + born * 0.3) % 1 < torn ? 0 : C[Math.max(1, hot - (d > 3 ? 2 : d > 1 ? 1 : 0))]));
  }

  // ---- the dome ----
  if (f > 0 && f < 17) {
    const k = f - 1, r = 58 + 158 * outCubic((k + 1) / 10), band = [24, 20, 16, 12, 9, 7, 5.5, 4.4, 3.4, 2.8, 2.2, 1.8, 1.4, 1.2, 1, 1][k], torn = clamp01((k - 5) / 11), inner = [0.8, 0.62, 0.46, 0.32, 0.2, 0.1][k] ?? 0;
    const spikes = Array.from({ length: 40 }, () => R(0.2, 1));
    for (let y = -Math.ceil(r) - 14; y <= r / 2; y++) for (let x = -W; x <= W; x++) {
      const e = y < 0 ? Math.hypot(x, y * 1.02) : Math.hypot(x, y * 2);
      if (e > r + 13 || (y > 0 && k > 6)) continue;
      const turn = ((Math.atan2(y, x) / TAU + 1) % 1) * 40, i = Math.floor(turn), g = turn - i, d = r - e;
      if (d < 0) { // tongues of flame standing off its edge
        const tall = (y < 0 ? 12 : 5) * spikes[i] * (1 - torn), at = 1 - Math.abs(g * 2 - 1);
        if (-d < tall * at && k > 0) F.px(x, y, C[-d < tall * at * 0.45 ? 5 : 4]);
        continue;
      }
      const b = band * (0.8 + 0.4 * spikes[(i * 7) % 40]);
      if (d > b) { if (inner > 0 && y < 0) F.px(x, y, d < b + 7 ? C[1] : V, inner); continue; }
      if (torn > 0 && g < torn * 1.1 * (0.6 + 0.6 * spikes[(i * 3) % 40])) continue;
      const q = d / b;
      F.px(x, y, C[Math.max(2, (q < 0.22 ? 6 : q < 0.5 ? 5 : q < 0.8 ? 4 : 3) - (k > 9 ? 2 : k > 5 ? 1 : 0))]);
    }
  }
  // ---- the flash: a great white diamond, two frames ----
  if (f < 3) {
    const L = [150, 215, 110][f], T = [66, 44, 12][f];
    for (let y = -130; y <= 70; y++) for (let x = -L; x <= L; x++) {
      const s = Math.sqrt(Math.abs(x) / L) + Math.sqrt(Math.abs(y + 20) / (L * 0.6)), c = Math.abs(x) / (T * 1.5) + Math.abs(y + 20) / T;
      if (s < 1 || c < 1) F.px(x, y, f < 2 ? (s < 0.9 || c < 0.9 ? C[6] : C[5]) : C[5]);
    }
  }
  // ---- twelve blades: long two-sided triangles, flying point first ----
  for (let i = 0; i < 12; i++) {
    const a = ((i + 0.5) / 12) * TAU + R(-0.08, 0.08), far = R(165, 200), up = R(26, 74), big = R(24, 34), q = clamp01((f - 1) / R(15, 20)), d = 26 + (far - 26) * outCubic(q * 1.05), s = big * (q < 0.55 ? 1 : 1 - ((q - 0.55) / 0.45) ** 1.5);
    if (f < 2 || q >= 1 || s < 3) continue;
    const lift = up * Math.sin(Math.min(1, q * 1.15) * Math.PI * 0.8), x = Math.cos(a) * d, y = (Math.sin(a) * d) / 2 - 16 - lift, dx = Math.cos(a), dy = Math.sin(a) * 0.62 - 0.24 + q * 0.5, l = Math.hypot(dx, dy), ux = dx / l, uy = dy / l;
    const tip = [x + ux * s, y + uy * s], back = [x - ux * s * 0.42, y - uy * s * 0.42], w = s * 0.34, A = [x - uy * w - ux * s * 0.6, y + ux * w - uy * s * 0.6], B = [x + uy * w - ux * s * 0.6, y - ux * w - uy * s * 0.6], top = A[1] < B[1] ? [A, B] : [B, A], hot = q < 0.35 ? 0 : q < 0.65 ? 1 : 2;
    if (q < 0.6) for (const c of [-3, 0, 3]) F.path((v) => [back[0] - ux * v * 46 * (1 - q) - uy * c, back[1] - uy * v * 46 * (1 - q) + ux * c], 50, (v) => C[v < 0.3 ? 5 : v < 0.6 ? 4 : 3]);
    tri(F, tip, back, top[0], C[[6, 5, 4][hot]]); tri(F, tip, back, top[1], C[[4, 3, 2][hot]]);
    F.path((v) => [back[0] + (tip[0] - back[0]) * v, back[1] + (tip[1] - back[1]) * v], 40, () => C[6 - hot]);
  }
  // ---- embers, raining out of it ----
  for (let i = 0; i < 70; i++) {
    const a = R(0, TAU), d = 30 + R(0, 175), born = R(3, 9), life = R(12, 20), up = R(50, 150), q = (f - born) / life, size = R(0.8, 3.2);
    if (q <= 0 || q >= 1) continue;
    const x = Math.cos(a) * d * (0.6 + 0.4 * outCubic(q * 1.4)), y = (Math.sin(a) * d) / 2 - up * (1 - q ** 1.7), c = q < 0.35 ? 5 : q < 0.65 ? 4 : q < 0.85 ? 3 : 2;
    if (Math.abs(x) > 222) continue;
    if (size > 2) chip(F, x, y, a + q * 6, size * (1 - q * 0.8), [C[c], C[c - 1], C[Math.max(1, c - 2)]]); else { F.px(x, y, C[c]); if (q < 0.7) F.px(x, y - 1, C[c - 1]); }
  }
  if (o.part !== "front") G.flush(p, C[3], 0.36 * (1 - f / N));
  if (o.part !== "ground") F.flush(p, C[3], f < 3 ? 0.55 : 0.34 * (1 - f / N));
}
