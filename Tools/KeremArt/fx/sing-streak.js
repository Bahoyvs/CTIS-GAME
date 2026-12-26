// Kerem, ultimate, K34: the ribbon of fire he leaves in the air. Ported to KeremGroundFx, which draws it along the real leap
// as he flies. `len`: the leap in px (576 at full range), `dir` in degrees, `fly` how many frames he takes, `hop` how high he goes.
import { AQUA, VIOLET, ramp, Ink, TAU, clamp01, rnd } from "./_kit.js";
import { ground } from "./_ground.js";

const FPS = 30, LIFE = 18, FLY = 13.5;

export const meta = {
  name: "Kerem singularity streak",
  desc: "A blazing ribbon along his flight: white-hot for three frames behind him, breaking into turquoise tongues, then embers. Gone within 0.6 s of his passing.",
  tags: ["kerem", "fire", "trail", "directional"],
  size: [480, 400],
  origin: [240, 260],
  duration: 32 / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, violet: VIOLET, seed: 2, dir: 0, len: 340, hop: 70 },
};

export function draw(p, t, o) {
  const C = ramp(o), f = Math.floor(t * FPS + 1e-6), ink = new Ink(), G = ground(o.dir);
  const head = clamp01((f + 1) / FLY) * o.len;
  // his middle at `s` px into the leap
  const at = (s) => { const v = s / o.len; return G(s - o.len / 2, 0, 40 + o.hop * 4 * v * (1 - v)); };
  const age = (s) => f + 1 - (s / o.len) * FLY; // frames since he passed

  // tongues: rooted along the ribbon and swept back by his speed; as they cool they straighten up and let go of it
  const [x0, y0] = G(0, 0), [x1, y1] = G(-1, 0), bl = Math.hypot(x1 - x0, y1 - y0), bx = (x1 - x0) / bl, by = (y1 - y0) / bl;
  const step = 9, n = Math.floor(o.len / step);
  for (let i = 0; i < n; i++) {
    const R = rnd(o.seed * 97 + i), s = (i + 0.5) * step, a = age(s), big = i % 3 ? R(0.45, 0.8) : R(1, 1.4), ph = R(0, 1), late = R(0, 4), side = R(-0.35, 1), curl = R(-0.5, 0.5);
    if (s > head || a < 1 || a > LIFE) continue;
    const u = a / LIFE, [x, y] = at(s), sweep = 1.15 * (1 - clamp01((a - 2) / 9)) + 0.12;
    const L = (a < 4 ? 20 + 9 * a : 56 * (1 - clamp01((u - 0.2) / 0.7)) ** 0.75) * big, w = (8.5 * (1 - u) ** 0.7 + 0.6) * (0.6 + 0.4 * big);
    if (L < 4) continue;
    let dx = bx * sweep, dy = by * sweep - (a < 6 ? side * 0.62 : 0.62 + 0.3 * u);
    const dl = Math.hypot(dx, dy); dx /= dl; dy /= dl;
    const torn = clamp01((a - 5 - late) / 7) * 0.6, rise = a > 6 ? (a - 6) * 1.1 : 0;
    for (let r = torn * L; r <= L; r += 0.5) {
      const v = r / L, half = w * Math.min(1, (v - torn) * 6 + 0.35) * (1 - v) ** 0.75, off = (curl * v * v + Math.sin((v * 0.9 - a * 0.12 + ph) * TAU) * 0.1 * v) * L * 0.5;
      const cx = x + dx * r - dy * off, cy = y + dy * r + dx * off - rise;
      for (let q = -half; q <= half; q += 0.6) {
        const e = Math.abs(q) / Math.max(1, half);
        const c = a < 4 ? (e < 0.6 && v < 0.55 ? 6 : e < 0.85 && v < 0.8 ? 5 : 4) : a < 7 ? (e < 0.4 && v < 0.3 ? 6 : e < 0.65 && v < 0.6 ? 5 : e < 0.88 ? 4 : 3) : a < 11 ? (e < 0.5 && v < 0.6 ? 4 : e < 0.85 ? 3 : 2) : e < 0.5 ? 3 : 2;
        ink.px(cx - dy * q, cy + dx * q, C[c], a > 12 ? 0.85 : 1);
      }
    }
  }
  // the white core of the ribbon itself: three frames, then a thin bright line for three more
  const m = Math.ceil(o.len * 1.4);
  for (const d of [-4, -3, -2, -1, 0, 1, 2, 3, 4]) ink.path((v) => { const [x, y] = at(v * head); return [x, y + d]; }, m, (v) => {
    const a = age(v * head);
    const w = Math.min(4.5, 1 + a * 1.5);
    if (a < 4) return Math.abs(d) > w ? 0 : Math.abs(d) > w - 1.2 ? C[5] : C[6];
    return a < 7 && Math.abs(d) < (a < 5.5 ? 2 : 1) ? C[5] : 0;
  });
  // embers
  for (let i = 0; i < o.len / 9; i++) {
    const R = rnd(o.seed * 31 + i * 5), s = R(0, o.len), a = age(s) - R(3, 8), dx = R(-9, 9), up = R(14, 38), dy = R(-8, 8);
    if (a < 0 || a > 9 || s > head) continue;
    const [x, y] = at(s), q = a / 9, c = C[q < 0.35 ? 5 : q < 0.65 ? 4 : 3];
    ink.px(x + dx * q, y + dy - up * q, c); if (q < 0.55) { ink.px(x + dx * q + 1, y + dy - up * q, c); ink.px(x + dx * q, y + dy - up * q + 1, C[3]); }
  }
  ink.flush(p, C[3], f < 14 ? 0.4 : 0.4 * (1 - (f - 13) / 18));
}
