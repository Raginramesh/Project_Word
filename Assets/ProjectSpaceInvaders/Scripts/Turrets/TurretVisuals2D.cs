using UnityEngine;
using MoreMountains.Tools;

namespace MoreMountains.TopDownEngine
{
    /// <summary>
    /// 2D sprite-based visual representation for turrets
    /// Base stays fixed, barrel rotates via Z-axis
    /// </summary>
    public class TurretVisuals2D : MonoBehaviour, ITurretVisuals
    {
        [Header("Sprite Components")]
        [Tooltip("Transform/SpriteRenderer for the base (doesn't rotate)")]
        public Transform Base;
        
        [Tooltip("Transform/SpriteRenderer for the barrel (rotates)")]
        public Transform Barrel;
        
        [Tooltip("Point where projectiles spawn")]
        public Transform FirePoint;
        
        [Header("Rotation")]
        [Tooltip("Speed of barrel rotation")]
        public float RotationSpeed = 10f;
        
        [Tooltip("Offset angle for sprite orientation (default sprite points up = -90)")]
        public float AngleOffset = -90f;
        
        protected Quaternion _targetRotation;
        protected bool _hasTarget = false;
        
        /// <summary>
        /// Rotates the barrel to face the target direction (2D rotation via Z-axis)
        /// </summary>
        public virtual void RotateBarrel(Vector3 targetDirection)
        {
            if (Barrel == null) return;
            
            // Convert 3D direction to 2D angle
            float angle = Mathf.Atan2(targetDirection.y, targetDirection.x) * Mathf.Rad2Deg;
            
            // Apply offset for sprite orientation
            angle += AngleOffset;
            
            // Set target rotation
            _targetRotation = Quaternion.Euler(0, 0, angle);
            _hasTarget = true;
        }
        
        /// <summary>
        /// Plays fire animation (can be extended with sprite animation)
        /// </summary>
        public virtual void PlayFireAnimation()
        {
            // TODO: Add muzzle flash, recoil, MMFeedbacks, etc.
            // Placeholder for now - can add animation later
        }
        
        /// <summary>
        /// Plays idle animation
        /// </summary>
        public virtual void PlayIdleAnimation()
        {
            // TODO: Add subtle idle animation (breathing, etc.)
        }
        
        /// <summary>
        /// Smoothly rotate barrel each frame
        /// </summary>
        protected virtual void Update()
        {
            if (_hasTarget && Barrel != null)
            {
                Barrel.rotation = Quaternion.Slerp(Barrel.rotation, _targetRotation, 
                    Time.deltaTime * RotationSpeed);
            }
        }
        
        /// <summary>
        /// Draws gizmos for fire point
        /// </summary>
        protected virtual void OnDrawGizmos()
        {
            if (FirePoint != null)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(FirePoint.position, 0.1f);
                Gizmos.DrawLine(FirePoint.position, FirePoint.position + FirePoint.up * 0.5f);
            }
        }
    }
}
