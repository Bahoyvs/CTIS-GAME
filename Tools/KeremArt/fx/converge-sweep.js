// Kerem, skill 2, added to K27 from the owner's sketch: arcs on the floor round Kerem, open towards the aim, with light
// running round both sides from behind him to the front. It shows the area he sweeps together. Ported to KeremGroundFx.
// Its origin is Kerem himself. Option `radius`: the skill's pullRadius in px (6 units = 384 in the game).
import { AQUA, ramp, Ink, clamp01, outCubic } from "./_kit.js";
import { ground, smooth, tri } from "./_ground.js";

const FPS = 30, N = 18, SHUT = 7.5;

export const meta = {
  name: "Kerem converge sweep",
  desc: "Arcs open towards the aim draw themselves round Kerem from back to front while crystal-headed streams race along the lanes between them.",
  tags: ["kerem", "pull", "ground", "arcane"],
  size: [480, 344],
  origin: [240, 172],
  duration: N / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, seed: 1, dir: 0, radius: 230 },
};

const OPEN = 0.62; // the arcs stop this many radians short of the aim, on both sides

export function draw(p, t, o) {
  const C = ramp(o), f = Math.floor(t * FPS + 1e-6), ink = new Ink(), G = ground(o.dir), T = o.radius;
  if (f >= N) return;
  const fold = clamp01((f + 1) / (SHUT + 1)) ** 1.6, late = Math.max(0, f - 7);
  const on = outCubic((f + 1) / 6), off = smooth(clamp01((f - 6) / (N - 7))); // drawn from the back to the front, then wiped the same way
  for (const s of [-1, 1]) {
    // v 0 = straight behind him, 1 = the end next to the opening
    const P = (r, v) => { const a = Math.PI - v * (Math.PI - OPEN); return G(Math.cos(a) * r, s * Math.sin(a) * r); };
    // the arcs: the outer one is the reach of the skill, squeezed in as the enemies come
    for (const [r0, r1, col, wide, a] of [[0.985, 0.86, 4, 3, 0.9], [0.66, 0.57, 3, 2, 0.75], [0.32, 0.27, 4, 2, 0.85]]) {
      const r = T * (r0 + (r1 - r0) * fold), c = Math.max(2, col + (f > 1 && f < 8 ? 1 : 0) - (late > 6 ? 1 : 0));
      for (let d = 0; d < wide; d++) ink.path((v) => P(r - d * 1.3, v), 900, (v) => (v < off * 1.04 || v > on ? 0 : v > on - 0.05 && on < 1 ? C[6] : d === wide - 1 ? C[c - 1] : C[c]), a);
    }
    // the lanes between them: streams, one after another
    for (const [r0, r1, ph] of [[0.82, 0.71, 0], [0.49, 0.42, 0.13]]) {
      const r = T * (r0 + (r1 - r0) * fold);
      for (let i = 0; i < 4; i++) {
        const q = (f + 1.5) / (N - 3) * 1.25 - i * 0.27 + 0.36 - ph, head = 1.02 * smooth(clamp01(q)), tail = Math.max(0, head - 0.2 - 0.06 * i);
        if (q <= 0.02 || q >= 1.12) continue;
        const gone = clamp01((q - 0.94) / 0.18), from = tail + (head - tail) * gone;
        for (const d of [0, 1.3]) ink.path((v) => P(r + d, from + (head - from) * v), 260, (v) => (v > 0.86 ? C[6] : v > 0.6 ? C[5] : v > 0.3 ? C[4] : C[3]), (v) => (v > 0.3 ? 0.95 : 0.65));
        if (gone < 0.6) { // a crystal head, lying on the floor
          const at = (r + 0.6), k = (v) => v / (at * (Math.PI - OPEN)), tip = P(at, head + k(15)), back = P(at, head - k(3));
          tri(ink, tip, back, P(at + 7, head - k(9)), C[6]); tri(ink, tip, back, P(at - 7, head - k(9)), C[4]);
        }
      }
    }
  }
  ink.flush(p, C[3], [0.16, 0.24, 0.3, 0.32, 0.32, 0.32, 0.3, 0.28, 0.25, 0.22, 0.19, 0.16, 0.13, 0.1, 0.08, 0.06, 0.04, 0.02][f]);
}
