// Kerem, primary attack held, K11: an elite tears free after 2 s. No white hit flash: this is not damage.
import { AQUA, ramp, Ink, TAU, outCubic, rnd, chip } from "./_kit.js";

const FPS = 30, N = 11, SNAP = 4;

export const meta = {
  name: "Kerem seize break",
  desc: "The cage strains and shivers, cracks into glowing arcs and bursts apart sideways, with a dim fizzle falling below.",
  tags: ["kerem", "cage", "break"],
  size: [152, 104],
  origin: [76, 48],
  duration: N / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, seed: 6 },
};

export function draw(p, t, o) {
  const C = ramp(o), f = Math.floor(t * FPS + 1e-6), ink = new Ink(), R = rnd(o.seed);
  if (f >= N) return;
  const RINGS = [[-17, 0.24, 29, 8], [15, -0.24, 31, 9]];

  if (f < SNAP) {
    // strain: the rings are pushed wide, shake, and gaps open up in them
    const wide = [1, 1.08, 1.05, 1.2][f], jig = [0, 1, -1, 1][f];
    for (const [cy, tilt, rx, ry] of RINGS) ink.path((v) => {
      const a = v * TAU, dent = 1 + 0.05 * f * Math.sin(a * 3 + f * 2), x = Math.cos(a) * rx * wide * dent, y = Math.sin(a) * ry * wide * dent;
      return [jig + x * Math.cos(tilt) - y * Math.sin(tilt), cy + x * Math.sin(tilt) + y * Math.cos(tilt)];
    }, 460, (v) => {
      const g = (v * 6 + 0.2) % 1;
      if (g < 0.05 * f) return 0;
      return g < 0.05 * f + 0.12 ? C[6] : f === 3 ? C[5] : C[4];
    });
  } else {
    // free: arcs fly off to the sides, turning and burning down
    const q = (f - SNAP + 1) / (N - SNAP + 1), k = outCubic(q);
    for (const [cy, , rx, ry] of RINGS) for (let i = 0; i < 6; i++) {
      const a0 = ((i + 0.5) / 6) * TAU, side = Math.cos(a0) >= 0 ? 1 : -1, len = (0.36 + R(0, 0.1)) * (1 - q * 0.8), turn = side * R(0.5, 1.3) * k;
      const X = Math.cos(a0) * rx * 1.15 + side * R(14, 27) * k, Y = cy + Math.sin(a0) * ry * 1.2 + R(-5, 5) * k + 5 * q * q;
      const col = [C[6], C[5], C[4], C[4], C[3], C[2], C[2]][f - SNAP];
      ink.path((v) => {
        const a = a0 + (v - 0.5) * 2 * len, x = (Math.cos(a) - Math.cos(a0)) * rx, y = (Math.sin(a) - Math.sin(a0)) * ry * 1.5;
        return [X + x * Math.cos(turn) - y * Math.sin(turn), Y + x * Math.sin(turn) + y * Math.cos(turn)];
      }, 60, (v) => (Math.abs(v - 0.5) < 0.22 && f < SNAP + 4 ? col : f < SNAP + 3 ? C[3] : C[2]));
    }
    // the fizzle: dim slivers dropping straight down
    for (let i = 0; i < 7; i++) {
      const x = R(-24, 24), y = R(-6, 18) + (6 + R(8, 18)) * q ** 1.6, L = Math.round(R(3, 6) * (1 - q));
      for (let j = 0; j < L; j++) ink.px(x, y - j, j === 0 ? C[3] : C[2]);
    }
  }
  ink.flush(p, C[3], [0.3, 0.36, 0.42, 0.5, 0.45, 0.36, 0.28, 0.2, 0.14, 0.1, 0.06][f]);
}
