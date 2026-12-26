// Kerem, ultimate, K38: what he carries during Ultimate Mode. Origin: the middle of his body. Option `part`: "back", "front" or "all".
import { AQUA, VIOLET, ramp, Ink, TAU, rnd, chip } from "./_kit.js";
import { ORBITS, DISC, orbit, disc } from "./_halo.js";
import { fit } from "../../core/index.js";

const FPS = 30, N = 60;

export const meta = {
  name: "Kerem singularity aura",
  desc: "A dark singularity disc with a bright accretion ring behind him, two tilted orbit rings and five shards round him, faint motes drawn up and in.",
  tags: ["kerem", "aura", "arcane", "loop"],
  size: [144, 144],
  origin: [72, 74],
  duration: N / FPS,
  loop: true,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, violet: VIOLET, seed: 4, part: "all" },
};

export function draw(p, t, o) {
  const C = ramp(o), V = fit([o.violet], 1)[0], u = (Math.floor(t * FPS + 1e-6) % N) / N, back = new Ink(), front = new Ink(), R = rnd(o.seed);
  // motes: from the floor round him, up and into the disc
  for (let i = 0; i < 16; i++) {
    const a = R(0, TAU), r = R(34, 62), q = (u * 2 + R(0, 1)) % 1, s = q ** 1.6, x0 = Math.cos(a) * r, y0 = 30 + Math.sin(a) * 12;
    if (q > 0.9 || q < 0.04) continue;
    const x = x0 + (DISC.x - x0) * s + Math.sin(q * 5 + i) * 3, y = y0 + (DISC.y - y0) * s;
    back.px(x, y, C[q < 0.3 ? 3 : q < 0.7 ? 4 : 5]); if (q < 0.7) back.px(x - (DISC.x - x0) * 0.02, y + 1.5, C[2]);
  }
  disc(back, C, V, u);
  // each ring turns by whole thirds, so the loop closes
  for (const k of [0, 1]) { orbit(back, C, k, u * (k ? 2 : 1) / 3 * (k ? 1 : 2), false); orbit(front, C, k, u * (k ? 2 : 1) / 3 * (k ? 1 : 2), true); }
  // five shards on a wide orbit; in front they pass below his feet
  for (let i = 0; i < 5; i++) {
    const a = ((u + i) / 5) * TAU, z = Math.sin(a), near = z > 0, x = Math.cos(a) * 60, y = 3 + z * 36 + Math.sin((u * 2 + i * 0.4) * TAU) * 2;
    chip(near ? front : back, x, y, a * 2 + i, near ? 4.6 : 3.2, near ? [C[6], C[5], C[3]] : [C[4], C[3], C[2]]);
  }
  const beat = 0.5 + 0.5 * Math.sin(u * TAU * 2);
  if (o.part !== "front") back.flush(p, C[3], 0.26 + 0.12 * beat);
  if (o.part !== "back") front.flush(p, C[3], 0.3);
}
