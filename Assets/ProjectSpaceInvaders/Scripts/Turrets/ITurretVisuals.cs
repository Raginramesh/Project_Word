using UnityEngine;

namespace MoreMountains.TopDownEngine
{
    /// <summary>
    /// Interface for turret visual representation (allows 2D and 3D implementations)
    /// </summary>
    public interface ITurretVisuals
    {
        /// <summary>
        /// Rotates the barrel to face the target direction
        /// </summary>
        /// <param name="targetDirection">Direction to face (world space)</param>
        void RotateBarrel(Vector3 targetDirection);
        
        /// <summary>
        /// Plays the fire animation/effect
        /// </summary>
        void PlayFireAnimation();
        
        /// <summary>
        /// Plays the idle animation/effect
        /// </summary>
        void PlayIdleAnimation();
    }
}
