// Kerem, skill 2, K29: the thread goes off and a crystal wave front runs along the aim. Ported to KeremGroundFx.
// Option `travel`: how far past the line it runs. In the game it follows the enemies much further than this canvas can show.
import { AQUA, ramp, Ink, outCubic, rnd, clamp01, chip } from "./_kit.js";
import { ground, LEN, BODY, tri } from "./_ground.js";

const FPS = 30, N = 14, RUN = 10, ECHO = 2;

export const meta = {
  name: "Kerem converge push",
  desc: "The thread detonates forward: a layered crystal wave front with a bright leading edge, a teal echo two frames behind and triangular shards flying ahead.",
  tags: ["kerem", "wave", "ground", "blast"],
  size: [480, 236],
  origin: [190, 138],
  duration: N / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, seed: 8, dir: 0, travel: 56 },
};

/** The wave k frames after it set off: where its crest is, how wide and how tall. */
function wave(k, travel) {
  const u = clamp01((k + 1) / RUN);
  return { a: -LEN / 2 - 10 + (LEN + travel) * outCubic(u), half: 30 + 56 * outCubic(u * 1.2), tall: [34, 54, 66, 72, 72, 68, 60, 50, 39, 28, 18, 11, 6, 3][k] };
}

export function draw(p, t, o) {
  const C = ramp(o), f = Math.floor(t * FPS + 1e-6), ink = new Ink(), G = ground(o.dir), R = rnd(o.seed), E = LEN / 2;
  if (f >= N) return;
  const now = wave(f, o.travel), stretch = (LEN + o.travel) / (LEN + 56);

  // scars: thin straight lines the wave leaves on the floor
  for (let i = 0; i < 11; i++) {
    const s = (i - 5) * 13 + R(-4, 4), a0 = -E + R(0, 90), L = R(120, 230) * stretch, end = Math.min(a0 + L, now.a - 14), eaten = clamp01((f - 4 - R(0, 2)) / 7), from = a0 + (end - a0) * eaten;
    if (end > from + 4) ink.path((v) => G(from + (end - from) * v, s * (0.5 + 0.5 * clamp01((f + 1) / 5))), 260, (v) => (v > 0.75 ? C[f < 6 ? 4 : 3] : v > 0.3 ? C[3] : C[2]), 0.75);
  }

  // the thread goes off: a lens of light along the whole line, with rays thrown to both sides
  if (f < 3) {
    for (let s = -14; s <= 14; s++) {
      const w = [13, 8, 3][f], r = Math.abs(s) / w;
      if (r > 1) continue;
      const reach = E * (1 - r ** 1.5 * 0.55);
      ink.path((v) => { const [x, y] = G(-reach + v * 2 * reach, 0, BODY); return [x, y + s * 0.8]; }, 420, () => (r < 0.35 ? C[6] : r < 0.7 ? C[5] : C[4]), r > 0.7 ? 0.8 : 1);
    }
    for (let i = 0; i < 14; i++) {
      const a = -E + ((i + 0.5) / 14) * LEN, L = R(14, 34) * [0.8, 1, 0.5][f], s = i % 2 ? 1 : -1, from = [4, 14, 24][f];
      ink.path((v) => { const [x, y] = G(a + (from + v * L) * 0.8, s * (from + v * L), BODY); return [x, y]; }, 40, (v) => (v < 0.4 ? C[f < 2 ? 5 : 4] : C[f < 2 ? 4 : 3]));
    }
  }

  // two fronts of leaning crystals: the echo first, so the leading one is on top
  const M = 11, rough = Array.from({ length: M }, (_, i) => (i % 2 ? 0.66 : 1) * R(0.88, 1.14));
  for (const lag of [ECHO, 0]) {
    const k = f - lag;
    if (k < 0) continue;
    const w = wave(k, o.travel), foot = (e) => [w.a - 40 * e * e, e * w.half], late = k < 7 ? 0 : k < 10 ? 1 : 2;
    const [edge, lit, body, dark] = lag ? [C[3], C[3], C[2], C[1]] : [[C[6], C[5], C[4], C[2]], [C[5], C[4], C[3], C[2]], [C[4], C[3], C[2], C[1]]][late];
    const see = lag ? 0.5 : [0.72, 0.6, 0.5][late], torn = clamp01((k - 7) / 7);
    // the swell behind the crest: arcs on the floor, closer and brighter towards the front
    if (!lag) for (const [d, c, a] of [[7, lit, 0.9], [15, body, 0.8], [25, body, 0.6], [38, dark, 0.6]])
      ink.path((v) => { const e = (v * 2 - 1) * (1 - d * 0.008), [x, y] = foot(e); return G(x - d * (0.5 + 0.5 * clamp01(k / 4)), y); }, 420, (v) => ((v * 9 + d) % 1 < torn ? 0 : c), a);
    // back to front on screen, so nearer crystals cover the ones behind
    const order = Array.from({ length: M }, (_, i) => i).sort((i, j) => G(...foot(((i + 0.5) / M) * 2 - 1))[1] - G(...foot(((j + 0.5) / M) * 2 - 1))[1]);
    for (const i of order) {
      const e = ((i + 0.5) / M) * 2 - 1, h = w.tall * rough[i] * (lag ? 0.8 : 1) * (1 - 0.55 * e * e), wd = (1.25 / M) * (1 - torn * 0.5);
      if (h < 4) continue;
      const [a, s] = foot(e), [aL, sL] = foot(e - wd), [aR, sR] = foot(e + wd), L = G(aL, sL), Q = G(aR, sR), F = G(a + 7, s), T = G(a + h * 0.62, s * 1.04, h);
      const one = L[0] + L[1] * 0.3 < Q[0] + Q[1] * 0.3 ? [L, Q] : [Q, L]; // the light is top-left
      tri(ink, one[0], F, T, lit, see); tri(ink, one[1], F, T, dark, see);
      const line = (A, B, c, al = 1) => ink.path((v) => [A[0] + (B[0] - A[0]) * v, A[1] + (B[1] - A[1]) * v], 70, () => c, al);
      line(F, T, body); line(one[1], T, lag ? edge : lit); line(one[0], T, edge);
    }
    // the leading edge on the floor: a hard line, doubled while it is fresh
    for (const d of lag ? [0] : k < 6 ? [0, 1, 2] : [0]) ink.path((v) => { const [a, s] = foot((v * 2 - 1) * 1.06); return G(a + 8 - d, s); }, 460, (v) => ((v * 8 + 0.4) % 1 < torn * 1.05 ? 0 : d < 2 ? edge : lit));
  }

  // shards: torn off the crest and thrown ahead of it, spinning, dropping
  const [x0, y0] = G(0, 0), [x1, y1] = G(1, 0), aim = Math.atan2(y1 - y0, x1 - x0);
  for (let i = 0; i < 18; i++) {
    const born = Math.floor(R(0, 4)), q = (f - born + 1) / (N - born), far = R(26, 72), e = R(-0.8, 0.8), up = R(20, 52), size = R(3.4, 6), spin = R(-2, 2);
    if (q <= 0) continue;
    const w = wave(born, o.travel), a = w.a - 30 * e * e + 14 + (now.a - w.a) + far * outCubic(q), h = Math.max(0, up * (0.6 + 1.6 * q - 2.3 * q * q)), z = size * (1 - q ** 2.4);
    if (z < 0.8) continue;
    const [x, y] = G(a, e * w.half * (1 + q * 0.6), h);
    if (q < 0.7) ink.path((v) => [x - (x1 - x0) * v * 13 * (1 - q), y - (y1 - y0) * v * 13 * (1 - q)], 14, (v) => (v < 0.5 ? C[4] : C[3]));
    chip(ink, x, y, aim + spin * q, z, q < 0.45 ? [C[6], C[5], C[3]] : q < 0.75 ? [C[5], C[4], C[2]] : [C[4], C[3], C[2]]);
  }
  ink.flush(p, C[3], [0.5, 0.46, 0.4, 0.36, 0.32, 0.28, 0.24, 0.2, 0.16, 0.12, 0.09, 0.06, 0.04, 0.02][f]);
}
