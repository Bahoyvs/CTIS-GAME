// Kerem, ultimate, K33: the floor burning where he took off.
import { PYRE, pyre } from "./_pyre.js";

const FPS = 30, N = 30;

export const meta = {
  name: "Kerem singularity pyre",
  desc: "Low turquoise flames licking round a scorched diamond rune, violet-navy at their base, white only on flickering tips.",
  tags: ["kerem", "ground", "fire", "loop"],
  duration: N / FPS, loop: true, fps: FPS, bg: "ground", ...PYRE,
};

export const draw = (p, t, o) => pyre(p, o, (Math.floor(t * FPS + 1e-6) % N) / N);
