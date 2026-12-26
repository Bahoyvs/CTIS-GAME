using CBuilding.Abilities;
using CBuilding.Abilities.Delivery;
using UnityEngine;

namespace CBuilding.Heroes.Bahadir
{
    /// <summary>
    /// Skill1: two-form weapon. Each press fires whichever form is currently active
    /// (Form0 = penetrating "0", Form1 = single-target "1") and then flips to the other
    /// form for next time — plain auto-alternation, no toggle input. Pressing again while
    /// the 0 flies rides it (BahadirZeroRide). Form1's Spyware chain is an effect in CA_Bahadir_Form1's own list
    /// (SpywareChainStabEffectSO): it fires only when the "1" stabs a Spyware carrier.
    /// </summary>
    [CreateAssetMenu(menuName = "CBuilding/Abilities/Heroes/Bahadir/Skill1", fileName = "Ability_Bahadir_Skill1")]
    public class BahadirSkill1DataSO : AbilityDataSO
    {
        [Header("Composable forms (Delivery + Effects + TeamFilter, built in the Inspector)")]
        [Tooltip("CA_Bahadir_Form0 — Projectile(pierce), Stun + Bugged, TeamFilter = Enemies.")]
        public ComposedAbilitySO form0Ability;
        [Tooltip("CA_Bahadir_Form1 — Projectile(single), Damage + Slow, TeamFilter = Enemies.")]
        public ComposedAbilitySO form1Ability;

        [Header("Form 0 ride (double-press)")]
        [Tooltip("After the 0 stops, a second press still rides to where it stopped for this long.")]
        [Min(0f)] public float rideRecastGrace = 0.3f;

        [Header("HUD (B-13)")]
        [Tooltip("Split-flap frames played when the slot flips from the \"0\" form to the \"1\" form.")]
        public Sprite[] flipTo1Frames;
        [Tooltip("Split-flap frames played when the slot flips back to the \"0\" form.")]
        public Sprite[] flipTo0Frames;

        public override AbilityRuntime CreateRuntime() => new BahadirSkill1Runtime();

        public override Sprite[] GetIconTransition(int toVariant) => toVariant == 1 ? flipTo1Frames : flipTo0Frames;

        /// <summary>HUD icon per form: Form0's icon (falls back to <see cref="AbilityDataSO.icon"/>) or Form1's.</summary>
        public override Sprite GetIcon(int variant)
        {
            var form = variant == 1 ? form1Ability : form0Ability;
            return form != null && form.icon != null ? form.icon : icon;
        }

        protected override void OnValidate()
        {
            base.OnValidate();
            mode = AbilityMode.Instant;
        }
    }
}
