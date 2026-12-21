namespace CBuilding.Heroes
{
    /// <summary>
    /// Implemented by a hero's kit component whose Passive has a visible "proc" moment
    /// (Gobluna's Siphoner heal). The HUD's passive icon (AbilityBarController) flashes on it.
    /// Raised OWNER-SIDE only: the HUD belongs to the local player, so implementers send
    /// the server-side proc to the owner (throttled) and invoke the event there.
    /// </summary>
    public interface IPassiveProcSource
    {
        event System.Action OnPassiveProc;
    }
}
