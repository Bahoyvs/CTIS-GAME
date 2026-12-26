// U03: the aim cursor, 16x16, its hot spot in the middle. Option `part`: aim = three small crystal triangles round an empty
// middle; claw = the same three turned into talons that keep closing, while Seize has something to grab.
import { AQUA, VIOLET, ramp, TAU } from "./_kit.js";
import { hex } from "../../core/index.js";

const FPS = 15, N = 12;

export const meta = {
  name: "Kerem cursor",
  desc: "A crosshair of three small triangles around an empty middle; as a claw, the three bend into talons that hook shut on a point of light, over and over.",
  tags: ["kerem", "ui", "cursor"],
  size: [16, 16],
  origin: [8, 8],
  duration: N / FPS,
  loop: true,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, violet: VIOLET, part: "claw" },
};

// the crosshair's right half, row by row from the top; digits are steps of the ramp
const AIM = ["", "554", "55", "65", "6", "6", "", "", "", "0066655", "0006554", "0000554", "0000054", "000004"];

export function draw(p, t, o) {
  const C = ramp(o), dark = hex("#030B16"), f = Math.floor(t * FPS + 1e-6) % N, art = new Map();
  const put = (i, j, c) => { if (i >= -7 && i < 7 && j >= -7 && j < 7) art.set(i + "," + j, [i, j, c]); };
  // Left and right are mirrors: x runs outwards from the middle.
  // Shut: 0 open .. 1 closed. Quick to close, a short hold, slow to open.
  const shut = o.part === "aim" ? 0 : [0, 0.12, 0.4, 0.66, 0.74, 0.74, 0.74, 0.6, 0.42, 0.25, 0.12, 0.04][f];
  const mix = (a, b) => a + (b - a) * shut;
  const talon = Array.from({ length: 41 }, (_, n) => { // a hook from below, out and round to its point
    const u = n / 40, P = [[mix(4.6, 4.9), 6.3], [mix(8.6, 7.4), mix(2.4, 0.2)], [mix(4.2, 1.2), mix(-2.2, 0.6)]];
    return [(1 - u) ** 2 * P[0][0] + 2 * u * (1 - u) * P[1][0] + u * u * P[2][0], (1 - u) ** 2 * P[0][1] + 2 * u * (1 - u) * P[1][1] + u * u * P[2][1], 1.3 - u * 0.7, u];
  });
  for (let j = -8; j < 8; j++) for (let i = 0; i < 8; i++) {
    const x = i + 0.5, y = j + 0.5;
    let c = 0;
    if (o.part === "aim") { const n = +(AIM[j + 8]?.[i] ?? 0); c = n ? C[n] : 0; }
    else {
      const top = mix(-3.6, -1.2); // the third talon comes straight down
      if (y < top && x <= (top - y) * 0.36 + 0.55) c = y > top - 2 ? C[6] : C[5];
      for (const [X, Y, h, u] of talon) if (Math.hypot(x - X, y - Y) < h) c = u > 0.62 ? C[6] : u > 0.3 ? C[5] : C[4];
    }
    if (c) { put(i, j, c); put(-i - 1, j, c); }
  }
  for (const [, [i, j]] of art) for (const [a, b] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) if (!art.has(i + a + "," + (j + b))) p.px(i + a, j + b, dark);
  for (const [, [i, j, c]] of art) p.px(i, j, c);
}
