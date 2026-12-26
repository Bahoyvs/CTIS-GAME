// Kerem's ability icons, I01-I07. Option `which` picks one. 72 px is one pixel to a pixel in the HUD at 1080p; the
// passive's own is 50 px because the HUD shows it smaller.
import { AQUA, VIOLET, ramp, TAU, clamp01, rnd } from "./_kit.js";
import { fit, hex } from "../../core/index.js";
import { Icon, GOLD } from "./_icon.js";

export const meta = {
  name: "Kerem ability icon",
  desc: "One of Kerem's ability icons on a cut-corner night-blue plate: crystal arrows, a seizing hand, a bursting core, the orb, the squeeze, the singularity or its explosion.",
  tags: ["kerem", "icon", "ui"],
  size: [72, 72],
  origin: [36, 36],
  duration: 1,
  loop: true,
  fps: 1,
  bg: "dark",
  options: { palette: AQUA, violet: VIOLET, which: "primary", size: 72 },
};

const quad = (a, b, c) => (u) => [0, 1].map((i) => (1 - u) ** 2 * a[i] + 2 * u * (1 - u) * b[i] + u * u * c[i]);
const line = (a, b) => (u) => [a[0] + (b[0] - a[0]) * u, a[1] + (b[1] - a[1]) * u];
const turn = (x, y, a) => [x * Math.cos(a) - y * Math.sin(a), x * Math.sin(a) + y * Math.cos(a)];

const DRAW = {
  // I01: three crystal arrowheads in a tight triangle, flying up-right
  primary(I, C) {
    const a = -Math.PI / 4;
    for (const [f, side, len, w] of [[-9, -14, 23, 17], [-8, 13, 23, 17], [16, -1, 30, 22]]) {
      const [x, y] = turn(f, side, a);
      for (const [o, l, t] of [[0, 17, 4.2], [-5, 10, 2], [5, 10, 2]]) { // its tail
        const from = turn(f - len * 0.24, side + o, a), to = turn(f - len * 0.24 - l, side + o * 0.9, a);
        I.stroke(line(from, to), (u) => t * (1 - u * 0.8), (u) => (u < 0.35 ? C[4] : u < 0.7 ? C[3] : C[2]));
      }
      I.crystal(x, y, a, len, w);
    }
  },

  // I02: an energy hand closing round a caged diamond with two orbit rings
  seize(I, C, V) {
    const D = [0, -7]; // the diamond
    const skin = (tip) => (u, s) => (u > 0.86 && s < 0.35 ? tip : s < -0.5 ? C[4] : s > 0.4 ? C[1] : s > -0.1 ? C[2] : C[3]);
    const finger = (w, ...joints) => { // three straight bones with a thicker knuckle at every bend
      const L = joints.slice(1).map((q, i) => Math.hypot(q[0] - joints[i][0], q[1] - joints[i][1])), sum = L.reduce((a, b) => a + b, 0);
      const at = (u) => { let d = u * sum; for (let i = 0; i < L.length; i++) { if (d <= L[i] || i === L.length - 1) return line(joints[i], joints[i + 1])(Math.min(1, d / L[i])); d -= L[i]; } };
      I.stroke(at, (u) => w * (u > 0.8 ? 1 - (u - 0.8) * 2.6 : 1 - 0.18 * u), skin(C[5]));
    };
    I.poly([[-15, 17], [-8, 11], [9, 11], [17, 16], [14, 25], [9, 33], [-7, 33], [-12, 27]], (x, y) => (x + y * 0.6 < -1 ? C[3] : x > 9 || y > 30 ? C[1] : C[2])); // palm and wrist
    finger(7.6, [-6, 14], [-14, -10], [-10, -24], [-3, -28]);
    finger(7.8, [3, 13], [7, -13], [6, -27], [1, -31]);
    finger(7.4, [10, 14], [20, -7], [17, -21], [10, -26]);
    finger(6.6, [14, 18], [29, 4], [28, -9], [22, -14]);
    finger(8.6, [-10, 23], [-25, 12], [-27, -3], [-21, -10]); // thumb
    I.stroke(quad([-9, 20], [1, 15], [12, 20]), 1.8, () => C[4]);
    I.stroke(quad([-6, 26], [1, 22], [9, 26]), 1.6, () => C[3]);
    I.fill((x, y) => { const d = Math.abs(x - D[0]) + Math.abs(y - D[1]); return d < 18.5 ? (d > 16 ? C[0] : V) : 0; }); // a dark well for the diamond
    for (const [sx, sy] of [[0, -1], [1, 0], [0, 1], [-1, 0]]) { // the cage: four open corners
      const tip = [D[0] + sx * 16.5, D[1] + sy * 16.5], s = 8;
      for (const q of [-1, 1]) I.stroke(line(tip, [tip[0] + (sx ? -sx * s : q * s), tip[1] + (sy ? -sy * s : q * s)]), 2.2, () => C[5]);
    }
    I.fill((x, y) => {
      const X = x - D[0], Y = y - D[1], d = Math.abs(X) * 1.15 + Math.abs(Y) * 0.9;
      if (d > 10.5) return 0;
      return Math.abs(Y) < 0.8 || Math.abs(X) < 0.8 ? C[6] : X < 0 ? (Y < 0 ? C[6] : C[5]) : Y < 0 ? C[5] : C[4];
    });
    I.orbit(D[0], D[1], 29, 7.5, -0.3, 2.4, (u) => (u > 0.1 && u < 0.26 ? C[6] : C[5]), { half: 1, gaps: [[0.33, 0.39]] });
    I.orbit(D[0], D[1] + 1, 27, 7.5, 0.34, 2, (u) => (u > 0.28 && u < 0.4 ? C[6] : C[4]), { half: 1, gaps: [[0.1, 0.16]] });
  },

  // I03: a cracked core bursting, a broken chain of light to two wisps
  passive(I, C, V) {
    const O = [-9, 7], R = 14.5;
    for (let i = 0; i < 10; i++) { // the burst behind it
      const a = i / 10 * TAU + 0.2, r = i % 2 ? 24 : 19;
      I.stroke(line([O[0] + Math.cos(a) * 11, O[1] + Math.sin(a) * 11], [O[0] + Math.cos(a) * r, O[1] + Math.sin(a) * r]), (u) => 5 * (1 - u) + 0.6, (u) => (u < 0.45 ? C[5] : u < 0.8 ? C[4] : C[3]));
    }
    const wisps = [[21, -20, -0.75], [22, 17, 0.35]];
    for (const [x, y] of wisps) { // chain links, the middle one torn open
      const dx = x - O[0], dy = y - O[1], L = Math.hypot(dx, dy), a = Math.atan2(dy, dx), n = 3;
      for (let i = 0; i < n; i++) {
        const t = (R + 4 + i * 6.2) / L;
        I.orbit(O[0] + dx * t, O[1] + dy * t + (i === 1 ? -1.5 : 0), i % 2 ? 4.4 : 4.4, i % 2 ? 2 : 3, a + (i === 1 ? 0.45 : 0), 1.9, () => (i === 1 ? C[6] : C[5]), { gaps: i === 1 ? [[0.86, 1], [0, 0.14]] : [] });
      }
    }
    const crack = (X, Y) => { // three jagged splits from the middle
      let best = 9;
      for (const [a, k] of [[-0.6, 1], [1.7, -1], [3.5, 1]]) {
        const u = X * Math.cos(a) + Y * Math.sin(a), v = -X * Math.sin(a) + Y * Math.cos(a);
        if (u < -0.05) continue;
        best = Math.min(best, Math.abs(v - k * 0.16 * (Math.abs(((u * 2.6) % 2) - 1) - 0.5)) - 0.05 - u * 0.09);
      }
      return best;
    };
    I.ball(O[0], O[1], R, (X, Y, d) => {
      const c = crack(X, Y), lit = -(X * 0.5 + Y * 0.85);
      if (c < 0 || d < 0.2) return C[6];
      if (c < 0.09) return C[5];
      if (d > 0.86) return lit > 0.3 ? C[5] : lit > -0.3 ? C[4] : C[3];
      return d > 0.7 ? C[1] : V;
    });
    for (const [a, r, s] of [[-2.45, 24, 9], [-1.5, 24, 7], [2.5, 22, 8], [1.35, 21, 6.5]]) I.crystal(O[0] + Math.cos(a) * r, O[1] + Math.sin(a) * r, a, s, s * 0.8, 0.1);
    for (const [x, y, a] of wisps) { // a head and a curling tail
      const [tx, ty] = turn(12, 0, a), [mx, my] = turn(7, -6, a);
      I.stroke(quad([x, y], [x + mx, y + my], [x + tx, y + ty]), (u) => 9 * (1 - u) + 1, (u) => (u < 0.4 ? C[4] : C[3]));
      I.ball(x, y, 6.6, (X, Y, d) => (d < 0.42 ? C[6] : d < 0.75 ? C[5] : C[4]));
    }
  },

  // I04: the volatile orb with its gapped rings, one satellite and a wake to the lower left
  arcane(I, C, V) {
    const O = [6, -5], R = 17, back = (3 * Math.PI) / 4;
    for (const [side, len, w] of [[-10, 21, 6], [0, 30, 9], [10, 23, 6], [-4, 34, 3], [6, 33, 3]]) { // the wake
      const at = (u) => { const [x, y] = turn(R * 0.6 + len * u, side * (1 - u * 0.35) + Math.sin(u * 5 + side) * 1.6 * u, back); return [O[0] + x, O[1] + y]; };
      I.stroke(at, (u) => w * (1 - u) + 1, (u) => (u < 0.38 ? C[4] : u < 0.72 ? C[3] : C[2]));
    }
    I.orbit(O[0], O[1], 27, 8.5, -0.5, 2.4, (u) => C[3], { half: -1, gaps: [[0.55, 0.64]] });
    I.orbit(O[0], O[1], 25, 7.5, 0.95, 2, (u) => C[2], { half: -1, gaps: [[0.8, 0.88]] });
    I.ball(O[0], O[1], R, (X, Y, d) => {
      const lit = -(X * 0.5 + Y * 0.85);
      if (d > 0.9) return lit > 0.25 ? C[6] : lit > -0.4 ? C[5] : C[4];
      if (d > 0.82) return lit > 0 ? C[4] : C[3];
      const q = Math.sin(Y * 5.6 + Math.sin(X * 3.1 + 0.6) * 1.5 + X * 1.2);
      if (q > 0.86 && d > 0.3) return C[4];
      if (q > 0.62 && d > 0.24) return C[3];
      if (Math.hypot(X + 0.34, Y + 0.42) < 0.13) return C[6];
      return d < 0.55 ? V : q > 0.1 ? C[1] : C[0];
    });
    I.orbit(O[0], O[1], 25, 7.5, 0.95, 2.2, (u) => (u > 0.2 && u < 0.33 ? C[5] : C[4]), { half: 1, gaps: [[0.36, 0.43]] });
    I.orbit(O[0], O[1], 27, 8.5, -0.5, 2.6, (u) => (u > 0.1 && u < 0.3 ? C[6] : C[5]), { half: 1, gaps: [[0.33, 0.4]] });
    I.crystal(-20, -16, -2.3, 15, 14, 0.08);
  },

  // I05: four chevrons squeezing into a bright line, a wave front bursting from its right end
  converge(I, C) {
    for (const x of [-21, -1]) for (const s of [1, -1]) for (const [off, w, arm, c] of [[0, 5.4, 6.5, [C[6], C[5], C[4]]], [9.5, 3, 5, [C[4], C[3], C[2]]]]) {
      const y = -s * (7 + off); // its point, towards the line; it hangs above (s = 1) or below
      I.fill((X, Y) => { const u = Math.abs(X - x), v = (y - Y) * s - u * 0.95; return u <= arm && v >= 0 && v < w * 1.35 ? (s > 0 ? (X < x ? c[0] : c[1]) : X < x ? c[1] : c[2]) : 0; });
    }
    for (const [r, w, span, c] of [[10, 5.4, 0.95, [C[6], C[5]]], [17, 4.2, 0.95, [C[5], C[4]]], [23.5, 3, 0.9, [C[4], C[3]]]]) // the wave, front after front
      I.stroke((u) => { const a = (u - 0.5) * 2 * span; return [8 + Math.cos(a) * r, Math.sin(a) * r * 1.2]; }, (u) => 0.8 + w * Math.sin(u * Math.PI) ** 0.7, (u, s) => (s > 0.1 ? c[1] : c[0]));
    I.stroke(line([-31, 0], [9, 0]), (u) => 1.8 + 3.4 * u, (u, s) => (Math.abs(s) > 0.7 ? C[5] : C[6]));
    I.fill((x, y) => (Math.abs(x - 9) + Math.abs(y) < 6.2 ? C[6] : 0)); // where it breaks
    for (const y of [-26, 26]) I.crystal(19, y, y < 0 ? -0.75 : 0.75, 10, 9, 0.1);
  },

  // I06: the singularity: black-violet, gold-white rim, a blazing tilted disc, shards bent around it
  ult(I, C, V) {
    const R = 15.5, T = -0.38;
    const disc = (u, s) => (Math.abs(s) < 0.42 ? C[6] : s > 0 ? GOLD[3] : C[5]);
    for (const [a0, r0, r1, n] of [[-2.7, 30, 25, 9], [-1.2, 29, 25, 8], [0.75, 29, 24, 8], [2.1, 30, 25, 9]]) { // shards, each dragging a bent streak
      const at = (u) => { const a = a0 - 0.75 * (1 - u), r = r0 + (r1 - r0) * u; return [Math.cos(a) * r, Math.sin(a) * r]; };
      I.stroke(at, (u) => 0.8 + 2 * u, (u) => (u < 0.4 ? C[2] : u < 0.75 ? C[3] : C[4]));
      const [x, y] = at(1);
      I.crystal(x, y, a0 + Math.PI / 2 + 0.35, n, n * 0.8, 0.1);
    }
    I.orbit(0, 0, 29, 8, T, 3.4, (u, s) => (s < 0 ? GOLD[2] : C[4]), { half: -1 });
    I.orbit(0, 0, R + 4.2, R + 5.2, T, (u) => 0.6 + 2.8 * Math.max(0, -Math.sin(u * TAU)) ** 0.6, (u, s) => (s > 0 ? GOLD[3] : GOLD[2]), { half: -1 }); // light bent over the top
    I.ball(0, 0, R, (X, Y, d) => (d > 0.93 ? GOLD[4] : d > 0.82 ? GOLD[3] : d > 0.74 ? GOLD[1] : d > 0.55 ? V : d > 0.4 ? hex("#130F2E") : hex("#05040D")));
    I.orbit(0, 0, 30, 8.5, T, (u) => 3 + 3.6 * Math.sin(Math.min(1, u * 2) * Math.PI), disc, { half: 1 });
  },

  // I07: the same sphere cracking open in a radial diamond burst
  nova(I, C, V) {
    for (let i = 0; i < 8; i++) { // long points on the axes, short ones between
      const a = (i / 8) * TAU, big = i % 2 === 0, len = big ? 33 : 25, w = big ? 12 : 8;
      const at = (r, v) => turn(r, v, a);
      I.poly([at(12, -w / 2), at(len, 0), at(12, w / 2)], (x, y) => { const v = turn(x, y, -a)[1], u = turn(x, y, -a)[0]; return Math.abs(v) < (big ? 1.6 : 1) * (1 - (u - 12) / (len - 12)) + 0.4 ? (big ? GOLD[4] : C[6]) : v < 0 ? (big ? GOLD[3] : C[5]) : big ? GOLD[2] : C[4]; });
    }
    for (const [r, w, c] of [[29, 3, C[4]]]) // the diamond shock, open where the points pass
      I.fill((x, y) => { const d = Math.abs(x) + Math.abs(y); return Math.abs(d - r) < w * 0.7 && Math.min(Math.abs(x), Math.abs(y)) > 4.2 ? (x + y < 0 ? C[6] : c) : 0; });
    const R = 17, gap = (X, Y) => { // the crack runs across it, wide in the middle
      const u = X * 0.78 - Y * 0.62, v = X * 0.62 + Y * 0.78, z = 0.2 * (Math.abs((((u + 2) * 2.4) % 2) - 1) - 0.5);
      return Math.abs(v - z) - 0.1 * (1.15 - Math.abs(u) * 0.5);
    };
    const side = (X, Y) => { // and two smaller ones off it
      let best = 9;
      for (const a of [-2.1, 1.2]) { const u = X * Math.cos(a) + Y * Math.sin(a), v = -X * Math.sin(a) + Y * Math.cos(a); if (u > 0) best = Math.min(best, Math.abs(v - 0.14 * (Math.abs(((u * 2.8) % 2) - 1) - 0.5)) + 0.02 - 0.05 * u); }
      return best;
    };
    I.ball(0, 0, R, (X, Y, d) => {
      const g = Math.min(gap(X, Y), side(X, Y));
      if (g < 0) return C[6];
      if (g < 0.07) return C[5];
      if (g < 0.13) return C[3];
      return d > 0.9 ? GOLD[4] : d > 0.8 ? GOLD[2] : d > 0.55 ? V : hex("#0B0820");
    });
    for (const [a, r, s] of [[0.42, 27, 8], [1.98, 28, 7], [3.55, 27, 8], [5.1, 28, 7]]) I.crystal(Math.cos(a) * r, Math.sin(a) * r, a, s, s * 0.75, 0.1);
  },
};

export function draw(p, t, o) {
  const C = ramp(o), V = fit([o.violet], 1)[0], I = new Icon(o.size, C, V), hot = o.which === "ult" || o.which === "nova";
  DRAW[o.which](I, C, V);
  I.flush(p, hot ? [GOLD[4], GOLD[2], GOLD[1]] : [C[4], C[3], C[2]], hot ? hex("#3A3A8C") : C[2]);
}
