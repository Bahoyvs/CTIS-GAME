// Kerem, skill 1, K23: the volatile orb in flight, his signature: stretched by its own speed. Option `dir` 0..15 turns it
// (16 angles, clockwise). Its smoke is arcane-smoke, left behind in the world by KeremStamps.
import { AQUA, VIOLET, ramp, Ink, TAU, rnd, chip } from "./_kit.js";
import { fit } from "../../core/index.js";

const FPS = 30, N = 24;

export const meta = {
  name: "Kerem arcane orb",
  desc: "A violet-navy core stretched into a comet, aquamarine bands streaming back into torn tongues, two gapped rings standing across the flight, orbiting triangles and small arcs.",
  tags: ["kerem", "projectile", "orb", "arcane", "directional", "loop"],
  size: [100, 100],
  origin: [50, 50],
  duration: N / FPS,
  loop: true,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, violet: VIOLET, seed: 3, dir: 0 },
};

const FRONT = 17, BACK = 31, FAT = 12.5;

export function draw(p, t, o) {
  const C = ramp(o), V = fit([o.violet], 1)[0], f = Math.floor(t * FPS + 1e-6) % N, u = f / N, ink = new Ink((o.dir / 16) * TAU);
  const at = (x, y) => [x * ink.cs - y * ink.sn, x * ink.sn + y * ink.cs], face = Math.atan2(ink.sn, ink.cs);
  const beat = Math.max(0, Math.sin(u * TAU * 2)) ** 3;

  // rings stand across the flight: tall, thin, leaning back, spinning against each other. Far half first, near half last.
  const RINGS = [[1, 22, 7.5, -0.3, 1], [-13, 15, 4.5, -0.3, -1]];
  const ring = (near) => {
    for (const [cx, tall, thin, lean, way] of RINGS) ink.path((v) => {
      const a = (near ? -0.5 : 0.5) * Math.PI + v * Math.PI, X = Math.cos(a) * thin, Y = Math.sin(a) * tall;
      return at(cx + X * Math.cos(lean) - Y * Math.sin(lean), X * Math.sin(lean) + Y * Math.cos(lean));
    }, 160, (v) => {
      const g = ((((near ? 0 : 0.5) + v / 2) * 2 + way * u * 2) % 1 + 1) % 1;
      return g < 0.14 ? 0 : near ? (cx < 0 ? C[g < 0.34 ? 5 : 3] : g < 0.4 ? C[6] : C[5]) : C[g < 0.34 ? 4 : 2];
    });
  };
  const sats = [0, 1, 2].map((i) => { const a = (u + i / 3) * TAU; return { x: 1 - 9 * i + Math.cos(a) * 7, y: Math.sin(a) * (23 - i * 3), near: Math.cos(a) > 0, a }; });
  ring(false);
  for (const s of sats) if (!s.near) chip(ink, ...at(s.x, s.y), face + s.a, 2.2, [C[4], C[3], C[2]]);

  // tongues torn off its back, under the body
  for (const [y0, len, ph, w] of [[-7, 17, 0, 2.8], [0.5, 15, 0.4, 3], [7.5, 16, 0.7, 2.6]]) {
    const L = len * (0.82 + 0.18 * Math.sin((u * 3 + ph) * TAU));
    ink.fill(-22, y0 * 0.6, 28, (x, y) => {
      const v = (-14 - x) / (L + 8);
      if (v < 0 || v > 1) return 0;
      const c = y0 * (1 - v * 0.5) + Math.sin((v * 1.1 - u * 3 + ph) * TAU) * 1.8 * v, d = Math.abs(y - c), h = w * (1 - v) ** 0.75;
      return d > h ? 0 : v < 0.5 && d < h - 1.3 ? C[4] : v < 0.75 ? C[3] : C[2];
    });
  }

  // the body: round and heavy in front, drawn out behind
  const half = (x) => (x > 0 ? FAT * Math.sqrt(Math.max(0, 1 - (x / FRONT) ** 2)) : FAT * Math.max(0, 1 - (-x / BACK) ** 1.35) ** 1.05);
  const inside = (x, y) => x <= FRONT && x >= -BACK && Math.abs(y) <= half(x) + 0.2;
  ink.fill(-7, 0, 27, (x, y) => {
    if (!inside(x, y)) return 0;
    const h = half(x), nx = x > 0 ? x / FRONT : 0.16, ny = y / Math.max(1, h);
    const sx = nx * ink.cs - ny * ink.sn, sy = nx * ink.sn + ny * ink.cs, lit = -(sx * 0.5 + sy * 0.85); // the light stays top-left on screen
    const rim = !inside(x + 0.9, y) || !inside(x, y + 0.9) || !inside(x, y - 0.9) || !inside(x - 0.9, y);
    if (rim) return x > 9 ? C[lit > -0.5 ? 6 : 5] : lit > 0.25 ? C[x < -20 ? 5 : 6] : lit > -0.35 ? C[4] : C[3];
    // bands wrap round the front and stream back, faster and thinner towards the tail
    const lon = x * 0.19, v = Math.sin(ny * 8.2 + Math.sin(lon + u * TAU * 2) * 1 + Math.sin(lon * 1.9 + u * TAU * 3 + 1) * 0.55) + (x < -8 ? (-8 - x) * 0.05 : 0) + beat * 0.12;
    if (v > 0.98 && lit > -0.4) return C[5];
    if (v > 0.7) return lit < -0.45 ? C[3] : C[4];
    if (v > 0.4) return lit < -0.2 ? C[2] : C[3];
    return x > -10 && Math.abs(ny) < 0.62 ? V : v > 0 ? C[1] : C[0];
  });
  // a thin bow wave where it cuts the air
  ink.path((v) => { const a = (v - 0.5) * (1.5 + 0.3 * beat); return at((FRONT + 4) * Math.cos(a), (FAT + 5) * Math.sin(a)); }, 50, (v) => (Math.abs(v - 0.5) < 0.3 ? C[4] : C[3]));

  ring(true);
  for (const s of sats) if (s.near) chip(ink, ...at(s.x, s.y), face + s.a, 3.1, [C[6], C[5], C[3]]);

  // volatile: a small arc jumps off the rim, four times a loop, two frames each
  if (f % 6 < 2) {
    const R = rnd(o.seed + Math.floor(f / 6) * 7), s = R() < 0.5 ? -1 : 1;
    let x = R(-6, 8), y = s * half(x);
    for (let i = 1; i <= 4; i++) {
      const X = x - R(2, 5.5), Y = y + s * R(0.6, f % 6 ? 3.4 : 2.7), [a, b] = [x, y];
      ink.path((v) => at(a + (X - a) * v, b + (Y - b) * v), 8, () => (f % 6 ? C[4] : i < 4 ? C[6] : C[5]));
      x = X; y = Y;
    }
  }
  ink.flush(p, C[3], 0.3 + 0.16 * beat);
}
