// Kerem, ultimate, K33: the burning floor goes out. Starts on the first frame of sing-pyre.
import { PYRE, pyre } from "./_pyre.js";

const FPS = 30, N = 15;

export const meta = {
  name: "Kerem singularity pyre out",
  desc: "The flames sink one by one, the rune cools and the scorch fades.",
  tags: ["kerem", "ground", "fire"],
  duration: N / FPS, loop: false, fps: FPS, bg: "ground", ...PYRE,
};

export function draw(p, t, o) {
  const f = Math.floor(t * FPS + 1e-6);
  if (f < N) pyre(p, o, f / 30, (f + 1) / N);
}
