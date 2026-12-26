// Kerem, primary attack held, K09: the cage round a lifted enemy. Its origin is the enemy's middle.
// Option `part`: "back" (behind the enemy), "front" (over it), "shadow" (on the floor), or "all" for previews.
import { AQUA, ramp, Ink, TAU, chip } from "./_kit.js";

const FPS = 30, N = 24;

export const meta = {
  name: "Kerem seize grip",
  desc: "Two tilted orbit rings, one round the head and one round the shins, three small triangles circling, and a soft shadow diamond on the floor. The middle stays clear.",
  tags: ["kerem", "cage", "status", "loop"],
  size: [96, 112],
  origin: [48, 44],
  duration: N / FPS,
  loop: true,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, seed: 1, part: "all" },
};

export const FLOOR = 52; // where the shadow is in the "all" preview

export function draw(p, t, o) {
  const C = ramp(o), u = (Math.floor(t * FPS + 1e-6) % N) / N, back = new Ink(), front = new Ink();
  const has = (part) => o.part === part || o.part === "all";

  if (has("shadow")) {
    const y0 = o.part === "all" ? FLOOR : 0, r = 16 + Math.round(Math.sin(u * TAU)), s = new Ink();
    for (let y = -9; y <= 9; y++) for (let x = -18; x <= 18; x++) {
      const d = Math.abs(x) + Math.abs(y) * 2;
      if (d <= r) s.px(x, y0 + y, C[0], d > r - 3 ? 0.3 : 0.5);
      else if (d <= r + 2) s.px(x, y0 + y, C[2], 0.55);
    }
    s.flush(p, C[3], 0);
  }

  // [centre y, tilt, half width, half height, direction, which half is in front]
  // The upper ring is seen from below and the lower one from above, so neither front half crosses the body.
  for (const [cy, tilt, rx, ry, dir, near] of [[-17, 0.24, 29, 8, 1, -1], [15, -0.24, 31, 9, -1, 1]]) {
    for (const side of [0, 1]) {
      if (!has(side ? "front" : "back")) continue;
      (side ? front : back).path((v) => {
        const a = v * TAU, x = Math.cos(a) * rx, y = Math.sin(a) * ry;
        return [x * Math.cos(tilt) - y * Math.sin(tilt), cy + x * Math.sin(tilt) + y * Math.cos(tilt)];
      }, 400, (v) => {
        if (Math.sin(v * TAU) * near > 0 !== !!side) return 0;
        const g = (((v - dir * u / 2) * 2) % 1 + 1) % 1; // two runs of light per ring, each with a small gap ahead of it
        if (g < 0.07) return 0;
        const e = dir > 0 ? g : 1 - g + 0.07;
        return side ? (e > 0.86 ? C[6] : e > 0.6 ? C[5] : C[4]) : e > 0.8 ? C[4] : C[2];
      });
    }
  }

  // three triangles on a wide level orbit through the middle; in front they shrink to the edges' height only
  for (let k = 0; k < 3; k++) {
    const a = ((u + k) / 3) * TAU, z = Math.sin(a), near = z > 0;
    if (!has(near ? "front" : "back")) continue;
    chip(near ? front : back, Math.cos(a) * 34, -2 + z * 25 , a + Math.PI / 2, near ? 3 : 2.4, near ? [C[6], C[5], C[3]] : [C[4], C[3], C[2]]);
  }
  back.flush(p, C[3], 0.2);
  front.flush(p, C[3], 0.34);
}
