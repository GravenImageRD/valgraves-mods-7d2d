namespace Valgraves.Common
{
    /// <summary>
    /// Helpers for working with the local player.
    /// </summary>
    public static class Player
    {
        /// <summary>
        /// Gets the local player if available.
        /// </summary>
        public static EntityPlayer Entity => GameManager.Instance.World?.GetPrimaryPlayer();
        
        /// <summary>
        /// Gets the entity ID of the local player, or -1 if unavailable.
        /// </summary>
        public static int EntityId => Entity?.entityId ?? -1;
    }
}