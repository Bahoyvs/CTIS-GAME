// Kerem, primary attack held, K06: power gathers at his casting hand and blinks when it is ready.
import { AQUA, VIOLET, ramp, Ink, TAU, rnd, chip, clamp01 } from "./_kit.js";
import { fit } from "../../core/index.js";

const FPS = 30, N = 9;

export const meta = {
  name: "Kerem seize charge",
  desc: "Two thin rings contract against each other, shards are sucked in along curved paths, a dark-cored bead forms and one white blink says ready.",
  tags: ["kerem", "charge", "arcane"],
  size: [72, 72],
  origin: [36, 36],
  duration: N / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, violet: VIOLET, seed: 2 },
};

export function draw(p, t, o) {
  const C = ramp(o), V = fit([o.violet], 1)[0], f = Math.floor(t * FPS + 1e-6), u = f / (N - 1), ink = new Ink(), R = rnd(o.seed);
  if (f >= N) return;

  // two rings, closing in and turning opposite ways, each with two small gaps
  if (f < N - 1) for (const s of [-1, 1]) {
    const r = 24 * (1 - u ** 1.6) + 5, flat = 0.42 + 0.3 * u, tilt = s * 0.5, spin = s * (0.6 + u * 3.6);
    ink.path((v) => {
      const a = v * TAU, x = Math.cos(a) * r, y = Math.sin(a) * r * flat;
      return [x * Math.cos(tilt) - y * Math.sin(tilt), x * Math.sin(tilt) + y * Math.cos(tilt)];
    }, 220, (v) => {
      const g = ((v * TAU + spin) / Math.PI + 10) % 1;
      return g < 0.14 ? 0 : g < 0.3 ? C[u < 0.4 ? 4 : 6] : f < 2 ? C[2] : f < 5 ? C[3] : C[4];
    });
  }

  // shards spiral in and are swallowed one after another
  if (f < N - 1) for (let i = 0; i < 7; i++) {
    const q = clamp01((u - (i % 3) * 0.1) / 0.78), a = (i / 7) * TAU + R(-0.3, 0.3) + q * q * 1.9, r = R(21, 27) * (1 - q * q);
    if (q >= 1 || r < 3) continue;
    chip(ink, Math.cos(a) * r, Math.sin(a) * r * 0.85, a + Math.PI - 0.7, 2.6 - q * 1.2, q < 0.4 ? [C[4], C[3], C[2]] : [C[6], C[5], C[3]]);
  }

  // the bead: violet core, thin bright rim
  const br = [0, 0, 1.5, 2.5, 3, 3.6, 4.2, 4.6, 4.6][f];
  if (br) for (let y = -6; y <= 6; y++) for (let x = -6; x <= 6; x++) {
    const d = Math.hypot(x, y);
    if (d <= br + 0.3) ink.px(x, y, d > br - 0.8 ? (x + y < 1 ? C[6] : C[4]) : d > br - 1.7 ? C[1] : V);
  }

  // ready: one hard white blink
  if (f === N - 1) {
    for (let i = 1; i <= 15; i++) for (const [x, y] of [[i, 0], [-i, 0], [0, i * 0.8], [0, -i * 0.8]]) ink.px(x, y, i < 10 ? C[6] : C[5]);
    for (let y = -6; y <= 6; y++) for (let x = -6; x <= 6; x++) if (Math.abs(x) + Math.abs(y) <= 6) ink.px(x, y, C[6]);
  }
  ink.flush(p, C[3], 0.2 + u * 0.35);
}
