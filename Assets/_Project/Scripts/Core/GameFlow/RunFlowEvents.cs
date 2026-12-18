using System;
using UnityEngine;

namespace CBuilding.Core
{
    /// <summary>
    /// Static, server-only event bus for the MVP run flow (08-mvp-scope.md): boss summon,
    /// boss fight, Demo Complete / Game Over and Glitch Form / revive. Raised only on the
    /// server; listeners that drive client UI replicate through their own NetworkBehaviour.
    /// Same pattern as <see cref="TeamEventBus"/>.
    /// </summary>
    public static class RunFlowEvents
    {
        /// <summary>A player started the boss summon at the Vending Machine (5 s countdown begins).</summary>
        public static event Action BossSummonStarted;
        public static void RaiseBossSummonStarted() => BossSummonStarted?.Invoke();

        /// <summary>The team is on the Roof arena and the boss fight began (horde stopped, revive disabled).</summary>
        public static event Action BossFightStarted;
        public static void RaiseBossFightStarted() => BossFightStarted?.Invoke();

        /// <summary>The Stage Boss died → Demo Complete.</summary>
        public static event Action BossDefeated;
        public static void RaiseBossDefeated() => BossDefeated?.Invoke();

        /// <summary>Every hero is Glitched → Game Over.</summary>
        public static event Action TeamWiped;
        public static void RaiseTeamWiped() => TeamWiped?.Invoke();

        /// <summary>(hero root) A hero died and entered Glitch Form.</summary>
        public static event Action<GameObject> HeroGlitched;
        public static void RaiseHeroGlitched(GameObject hero)
        {
            if (hero == null) return;
            HeroGlitched?.Invoke(hero);
        }

        /// <summary>(revived hero root, reviving ally root) A Glitched hero was revived.</summary>
        public static event Action<GameObject, GameObject> HeroRevived;
        public static void RaiseHeroRevived(GameObject hero, GameObject reviver)
        {
            if (hero == null) return;
            HeroRevived?.Invoke(hero, reviver);
        }
    }
}
