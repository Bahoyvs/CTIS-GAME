// U02: the Singularity bar, 96x12 in a 104x20 cell (room for its glow). Option `part`:
//   frame: the empty bar with its diamond caps (still)      fill: the energy that flows in it, up to both caps (loop; the game crops it from FROM to TO)
//   tip: the hot edge of the fill (loop)                    full: laid over a full bar: lit frame, burning caps, a glint sweeping across (loop)
import { AQUA, VIOLET, ramp, TAU } from "./_kit.js";
import { fit, hex } from "../../core/index.js";
import { GOLD } from "./_icon.js";

const FPS = 30, N = 48;
export const FROM = -38, TO = 38; // where a fill of 0 and 1 ends, from the middle

export const meta = {
  name: "Kerem singularity bar",
  desc: "A thin crystal bar with diamond caps. Turquoise energy flows slowly along it; when it is full the frame lights up in gold and a glint sweeps across.",
  tags: ["kerem", "ui", "bar", "loop"],
  size: [104, 20],
  origin: [52, 10],
  duration: N / FPS,
  loop: true,
  fps: FPS,
  bg: "dark",
  options: { palette: AQUA, violet: VIOLET, part: "full" },
};

const each = (fn) => { for (let j = -10; j < 10; j++) for (let i = -52; i < 52; i++) fn(i + 0.5, j + 0.5, i, j); };
const CAP = 42; // the caps' centres, left and right

export function draw(p, t, o) {
  const C = ramp(o), V = fit([o.violet], 1)[0], dark = hex("#030B16"), f = Math.floor(t * FPS + 1e-6) % N, u = f / N;
  const cap = (x, y) => 6 - Math.abs(Math.abs(x) - CAP) - Math.abs(y); // depth inside the nearest cap
  const rail = (x, y) => (Math.abs(x) < CAP ? 5 - Math.abs(y) : -9);

  if (o.part === "frame") return each((x, y, i, j) => {
    const c = cap(x, y), r = rail(x, y), up = y < 0;
    if (c > 0) return p.px(i, j, c < 1 ? dark : c < 2 ? (up ? C[4] : C[2]) : c < 3 ? C[0] : c < 4.1 ? V : C[2]);
    if (r <= 0) return;
    if (r < 1) return p.px(i, j, dark);
    if (r < 2) return p.px(i, j, Math.abs(x) < 1 || Math.abs(Math.abs(x) - 18.5) < 1 ? C[4] : up ? C[3] : C[2]); // ticks at the quarters
    p.blend(i, j, C[0], 0.92);
  });

  if (o.part === "fill") return each((x, y, i, j) => {
    if (Math.abs(x) > CAP || Math.abs(y) > 3 || cap(x, y) > 0) return;
    const a = (k, n, ph) => Math.sin(x * k - u * TAU * n + ph + y * 0.45);
    const v = a(0.21, 2, 0) * 0.55 + a(0.37, 3, 1.7) * 0.35 + a(0.09, 1, 4) * 0.4, thread = Math.abs(y - 1.5 * a(0.16, 2, 2.2)) < 0.75;
    let c = v > 0.55 ? 4 : v > -0.25 ? 3 : 2;
    if (thread) c = v > 0.2 ? 6 : v > -0.6 ? 5 : 4;
    p.px(i, j, C[Math.min(6, Math.max(2, c + (j === -3 ? 1 : j === 2 ? -1 : 0)))]);
  });

  if (o.part === "tip") return each((x, y, i, j) => { // its middle sits on the edge of the fill
    const beat = Math.round(Math.sin(u * TAU * 4)), d = Math.abs(x) * 1.6 + Math.abs(y);
    if (Math.abs(y) < 3 && d < 3.6 + beat * 0.5) p.px(i, j, d < 2.4 ? C[6] : C[5]);
  });

  // full
  const pulse = 0.5 - 0.5 * Math.cos(u * TAU * 2), glint = -60 + Math.min(1, f / 24) * 125; // the glint crosses in 0.8 s, then rests
  each((x, y, i, j) => {
    const c = cap(x, y), r = rail(x, y), up = y < 0, g = Math.abs(x + y * 0.9 - glint), hot = g < 3.2;
    if (c > 0) return p.px(i, j, c < 1 ? dark : c < 2 ? (hot || up ? GOLD[4] : GOLD[2]) : c < 3 ? GOLD[1] : c < 4 + pulse ? C[5] : C[6]);
    if (r > 0) {
      if (r < 1) return p.px(i, j, dark);
      if (r < 2) return p.px(i, j, hot ? GOLD[4] : up ? GOLD[3] : GOLD[2]);
      if (g < 1.6) return p.px(i, j, C[6]);
      if (hot || Math.abs(x + y * 0.9 - glint + 7) < 1) return p.blend(i, j, C[6], 0.55);
      return;
    }
    const out = Math.min(-c, Math.abs(x) < CAP ? -r : 9); // the glow round it
    if (out < 1) p.light(i, j, C[4], 0.5 + 0.35 * pulse + (hot ? 0.3 : 0));
    else if (out < 2) p.light(i, j, C[3], 0.2 + 0.25 * pulse + (hot ? 0.3 : 0));
    else if (out < 3 && hot) p.light(i, j, C[3], 0.3);
  });
  // the caps throw a small star as the glint leaves
  const s = f - 21;
  if (s >= 0 && s < 8) for (let k = 0; k < 4; k++) { const [dx, dy] = [[1, 0], [-1, 0], [0, 1], [0, -1]][k], L = s < 3 ? 5 + s : 10 - s; for (let r = 1; r <= L; r++) p.px(CAP + dx * r - (dx < 0 ? 1 : 0), dy * r - (dy < 0 ? 1 : 0), r < L * 0.6 ? C[6] : C[5]); }
}
