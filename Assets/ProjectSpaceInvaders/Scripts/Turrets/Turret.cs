using UnityEngine;
using MoreMountains.Tools;
using MoreMountains.Feedbacks;

namespace MoreMountains.TopDownEngine
{
    /// <summary>
    /// Core turret component that handles combat and visual representation
    /// </summary>
    [AddComponentMenu("TopDown Engine/Character/Turret")]
    public class Turret : TopDownMonoBehaviour
    {
        [Header("Turret Data")]
        [Tooltip("ScriptableObject containing turret stats")]
        public TurretData Data;
        
        [Header("Components")]
        [Tooltip("Handles target acquisition and aiming")]
        public TurretAimController Aimer;
        
        [Tooltip("TopDown Engine weapon component for firing")]
        public ProjectileWeapon Weapon;
        
        [Header("Visuals")]
        [Tooltip("Visual representation (2D or 3D)")]
        public MonoBehaviour VisualsComponent;
        
        [Header("State")]
        [MMReadOnly]
        [Tooltip("Current slot this turret is in")]
        public TurretSlot CurrentSlot;
        
        [MMReadOnly]
        [Tooltip("Whether this turret is active and can fight")]
        public bool IsActive = false;
        
        /// <summary>
        /// Visual interface (cached from VisualsComponent)
        /// </summary>
        public ITurretVisuals Visuals { get; protected set; }
        
        /// <summary>
        /// On Start, initialize components
        /// </summary>
        protected virtual void Start()
        {
            Initialization();
        }
        
        /// <summary>
        /// Initialize turret components
        /// </summary>
        protected virtual void Initialization()
        {
            // Cache visuals interface
            if (VisualsComponent != null && VisualsComponent is ITurretVisuals)
            {
                Visuals = VisualsComponent as ITurretVisuals;
            }
            
            // Configure weapon if available
            if (Weapon != null && Data != null)
            {
                Weapon.TimeBetweenUses = Data.FireRate;
            }
            
            // Disable combat initially (will be enabled when placed in Firing Grid)
            if (Aimer != null)
            {
                Aimer.enabled = false;
            }
            if (Weapon != null)
            {
                Weapon.enabled = false;
            }
        }
        
        /// <summary>
        /// Activates combat capabilities (called when deployed to Firing Grid)
        /// </summary>
        public virtual void ActivateCombat()
        {
            IsActive = true;
            
            if (Aimer != null)
            {
                Aimer.enabled = true;
            }
            
            if (Weapon != null)
            {
                Weapon.enabled = true;
            }
            
            Debug.Log($"{gameObject.name} combat activated");
        }
        
        /// <summary>
        /// Deactivates combat capabilities
        /// </summary>
        public virtual void DeactivateCombat()
        {
            IsActive = false;
            
            if (Aimer != null)
            {
                Aimer.enabled = false;
            }
            
            if (Weapon != null)
            {
                Weapon.enabled = false;
            }
            
            Debug.Log($"{gameObject.name} combat deactivated");
        }
        
        /// <summary>
        /// Draws gizmos for debugging
        /// </summary>
        protected virtual void OnDrawGizmos()
        {
            if (Data != null && IsActive)
            {
                // Draw range circle
                Gizmos.color = new Color(1f, 0f, 0f, 0.3f);
                Gizmos.DrawWireSphere(transform.position, Data.Range);
            }
        }
    }
}
