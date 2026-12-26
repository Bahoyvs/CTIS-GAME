// U01: one charge of a skill, a 10x10 pip in a 14x14 cell (room for its flash). Frames: 0 empty socket, 1-8 filling, 9 full,
// 10-17 the flash when it is gained (8 frames, about 0.25 s). Option `shape`: orb (Arcane) or diamond (Convergence).
import { AQUA, VIOLET, ramp, TAU } from "./_kit.js";
import { fit, hex } from "../../core/index.js";

const FPS = 30, N = 18;

export const meta = {
  name: "Kerem charge pip",
  desc: "A small socket that fills with aquamarine light in eight steps, closes into a mini orb or a cut diamond, and flashes when the charge is gained.",
  tags: ["kerem", "ui", "charge", "pip"],
  size: [14, 14],
  origin: [7, 7],
  duration: N / FPS,
  loop: true,
  fps: FPS,
  bg: "dark",
  options: { palette: AQUA, violet: VIOLET, shape: "orb" },
};

export function draw(p, t, o) {
  const C = ramp(o), V = fit([o.violet], 1)[0], dark = hex("#030B16"), f = Math.floor(t * FPS + 1e-6) % N, orb = o.shape === "orb";
  const deep = (x, y) => (orb ? 5.15 - Math.hypot(x, y) : 5.6 - Math.abs(x) - Math.abs(y)); // how far inside its edge
  const each = (fn) => { for (let j = -7; j < 7; j++) for (let i = -7; i < 7; i++) fn(i + 0.5, j + 0.5, i, j); };
  const rim = orb ? 0.95 : 1, body = orb ? 2 : 2.1;
  const full = f >= 9, b = f - 10; // b: frame of the flash
  each((x, y, i, j) => {
    const d = deep(x, y), lit = -(x * 0.5 + y * 0.85);
    if (d <= 0) return;
    if (d < rim) return p.px(i, j, dark);
    if (b >= 0 && b < 2) return p.px(i, j, C[6]);
    if (full) {
      if (d < body) return p.px(i, j, lit > 1.6 ? C[6] : lit > -1.6 ? C[5] : C[4]);
      if (b >= 2 && b < 4) return p.px(i, j, C[5]);
      if (orb) return p.px(i, j, Math.hypot(x + 1, y + 1.1) < 1.2 ? C[6] : lit > -0.4 ? C[4] : C[3]);
      return p.px(i, j, x < 0 ? (y < 0 ? C[6] : C[4]) : y < 0 ? C[4] : C[2]);
    }
    const level = 4 - f, inside = f > 0 && j >= level; // the light rises one row a step
    if (d < body) return p.px(i, j, inside ? C[3] : C[1]);
    p.px(i, j, inside ? (j === level ? C[5] : C[3]) : V);
  });
  if (b < 0) return;
  // the flash: four points shoot out, then a thin ring lets go of it
  if (b < 5) for (const [sx, sy] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) for (let r = 4 + Math.max(0, b - 1); r < Math.min(7, 5 + b); r++) for (const q of [-1, 0])
    p.px(sx ? (sx > 0 ? r : -r - 1) : q, sy ? (sy > 0 ? r : -r - 1) : q, b < 3 ? C[6] : C[4]);
  if (b >= 1 && b < 6) { const R = 4.8 + b * 0.55; each((x, y, i, j) => { const d = orb ? Math.hypot(x, y) : (Math.abs(x) + Math.abs(y)) * 0.92; if (Math.abs(d - R) < 0.5) p.light(i, j, C[4], 0.9 - b * 0.14); }); }
}
