namespace CBuilding.Enemies
{
    /// <summary>
    /// SERVER: replaces an enemy's whole brain (targeting, chasing, attacking) while it is set
    /// through <see cref="BaseEnemy.ServerSetBrainOverride"/>. First user: Bahadır's Bodyguard.
    /// Stun still pauses the enemy before the override runs.
    /// </summary>
    public interface IEnemyBrainOverride
    {
        void ServerTick(BaseEnemy enemy);
    }
}
