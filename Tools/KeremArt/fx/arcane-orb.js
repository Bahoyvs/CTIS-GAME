// Kerem, skill 1, K23: the volatile orb in flight, his signature. Option `part`: "orb" (has no direction), "wake" (option
// `dir` 0..15 turns it, clockwise) or "all".
import { AQUA, VIOLET, ramp, Ink, TAU, rnd, chip } from "./_kit.js";
import { sphere, ring } from "./_orb.js";
import { fit } from "../../core/index.js";

const FPS = 30, N = 24;

export const meta = {
  name: "Kerem arcane orb",
  desc: "A heavy violet-navy sphere in churning aquamarine bands, two counter-rotating gapped rings, three orbiting triangles, small arcs and a comet wake.",
  tags: ["kerem", "projectile", "orb", "arcane", "directional", "loop"],
  size: [88, 88],
  origin: [44, 44],
  duration: N / FPS,
  loop: true,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, violet: VIOLET, seed: 3, dir: 0, part: "all" },
};

export function draw(p, t, o) {
  const C = ramp(o), V = fit([o.violet], 1)[0], f = Math.floor(t * FPS + 1e-6) % N, u = f / N;

  if (o.part !== "orb") {
    // wake: three tapering tongues of different length, flickering, and triangles torn off
    const ink = new Ink((o.dir / 16) * TAU);
    for (const [y0, len, ph, w] of [[-7, 22, 0, 2.2], [1, 30, 0.33, 3.2], [8, 19, 0.66, 2]]) {
      const L = len * (0.86 + 0.14 * Math.sin((u * 3 + ph) * TAU));
      ink.fill(-22, y0 * 0.6, 24, (x, y) => {
        const v = (-6 - x) / L;
        if (v < 0 || v > 1) return 0;
        const c = y0 * (1 - v * 0.45) + Math.sin((v * 1.1 + u * 3 + ph) * TAU) * 1.4 * v, h = w * (1 - v) ** 0.8, d = Math.abs(y - c);
        return d > h ? 0 : v < 0.45 && d < h - 1.2 ? C[4] : v < 0.7 ? C[3] : C[2];
      });
    }
    for (let i = 0; i < 4; i++) {
      const q = (u * 2 + i / 4) % 1, X = -14 - q * 24, Y = [6, -8, 10, -3][i] * (1 + q * 0.2);
      if (q < 0.9) chip(ink, X * ink.cs - Y * ink.sn, X * ink.sn + Y * ink.cs, Math.atan2(ink.sn, ink.cs) + Math.PI + q * 3, 2.9 * (1 - q * 0.8), q < 0.4 ? [C[5], C[4], C[2]] : [C[4], C[3], C[2]]);
    }
    ink.flush(p, C[3], 0.28);
    if (o.part === "wake") return;
  }

  const ink = new Ink(), beat = Math.max(0, Math.sin(u * TAU * 2)) ** 3, r = 13 + (beat > 0.5 ? 1 : 0);
  const RINGS = [[20, 0.3, 0.5, u * Math.PI * 2], [18.5, 0.36, -0.62, -u * Math.PI * 2 + 1]];
  const sats = [0, 1, 2].map((i) => {
    const a = (u + i / 3) * TAU, tilt = [0.15, -1, 1.15][i], X = Math.cos(a) * 20, Y = Math.sin(a) * 6.5;
    return { x: X * Math.cos(tilt) - Y * Math.sin(tilt), y: X * Math.sin(tilt) + Y * Math.cos(tilt), near: Math.sin(a) > 0, a };
  });

  for (const [rr, flat, tilt, spin] of RINGS) ring(ink, 0, 0, rr, flat, tilt, spin, false, [C[4], C[2]]);
  for (const s of sats) if (!s.near) chip(ink, s.x, s.y, s.a * 2, 2.3, [C[4], C[3], C[2]]);
  sphere(ink, 0, 0, r, C, V, u, 0.86 + 0.14 * beat);
  for (const [rr, flat, tilt, spin] of RINGS) ring(ink, 0, 0, rr, flat, tilt, spin, true, [C[6], C[4]]);
  for (const s of sats) if (s.near) chip(ink, s.x, s.y, s.a * 2, 3.3, [C[6], C[5], C[3]]);

  // volatile: a small arc jumps off the rim, four times a loop, two frames each
  const k = Math.floor(f / 6), R = rnd(o.seed + k * 7);
  if (f % 6 < 2) {
    const a = R(0, TAU), n = 4;
    let x = Math.cos(a) * r, y = Math.sin(a) * r;
    for (let i = 1; i <= n; i++) {
      const b = a + R(-0.36, 0.36) + i * 0.1, d = r + i * (f % 6 ? 2.6 : 2.1), X = Math.cos(b) * d, Y = Math.sin(b) * d, [x0, y0] = [x, y];
      ink.path((v) => [x0 + (X - x0) * v, y0 + (Y - y0) * v], 8, () => (f % 6 ? C[4] : i < n ? C[6] : C[5]));
      x = X; y = Y;
    }
  }
  ink.flush(p, C[3], 0.3 + 0.16 * beat);
}

