namespace CBuilding.Heroes
{
    /// <summary>
    /// OWNER-side. A hero component that can take over the Primary Attack press (Bahadır's Ping).
    /// HeroController finds it with GetComponent in Awake and asks it first on every press.
    /// </summary>
    public interface IPrimaryAttackOverride
    {
        /// <summary>True = handled (the normal Primary Attack doesn't run for this press).</summary>
        bool OwnerTryHandlePress(HeroController hero);
    }
}
