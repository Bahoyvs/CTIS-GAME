// Kerem, primary attack held, K09: one ring left hanging in the air as a seized enemy is dragged. Spawn a row of them.
import { AQUA, ramp, Ink, TAU } from "./_kit.js";

const FPS = 30, N = 12;

export const meta = {
  name: "Kerem seize drag",
  desc: "A thin tilted ring that shrinks, breaks into arcs and fades. Dropped every few steps it makes a trail.",
  tags: ["kerem", "trail"],
  size: [72, 40],
  origin: [36, 20],
  duration: N / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, seed: 1 },
};

const BAYER = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5];

export function draw(p, t, o) {
  const C = ramp(o), f = Math.floor(t * FPS + 1e-6), u = f / N, ink = new Ink();
  if (f >= N) return;
  const rx = 27 * (1 - u * 0.45), ry = 9 * (1 - u * 0.45), open = 1 - u * 0.75, keep = f < 9 ? 1 : 1 - (f - 8) * 0.25;
  ink.path((v) => {
    const a = v * TAU, x = Math.cos(a) * rx, y = Math.sin(a) * ry;
    return [x * 0.985 + y * 0.17, y * 0.985 - x * 0.17];
  }, 300, (v) => ((v * 3 + u * 0.6) % 1 < open ? (f < 2 ? C[4] : f < 6 ? C[3] : C[2]) : 0));
  if (keep < 1) for (const k of [...ink.m.keys()]) { // dither, on the last frames of the fade only
    const [x, y] = k.split(",").map(Number);
    if ((BAYER[((y & 3) << 2) | (x & 3)] + 0.5) / 16 >= keep) ink.m.delete(k);
  }
  ink.flush(p, C[3], 0.24 * (1 - u));
}
