using UnityEngine;

namespace MoreMountains.TopDownEngine
{
    /// <summary>
    /// Defines the three types of grids in the game
    /// </summary>
    public enum GridType
    {
        Firing,  // Top grid - turrets auto-fire at enemies
        Active,  // Middle grid - player taps to deploy
        Passive  // Bottom grid - auto-backfills Active
    }
}
