using UnityEngine;
using MoreMountains.Tools;

namespace MoreMountains.TopDownEngine
{
    /// <summary>
    /// Handles target acquisition and aiming for turrets
    /// </summary>
    public class TurretAimController : TopDownMonoBehaviour
    {
        [Header("Targeting")]
        [Tooltip("Maximum range for detecting enemies")]
        public float Range = 10f;
        
        [Tooltip("Layer mask for enemies")]
        public LayerMask EnemyLayer = 1 << 12; // Default to layer 12
        
        [Tooltip("Target priority strategy")]
        public TargetPriority Priority = TargetPriority.Closest;
        
        [Header("Performance")]
        [Tooltip("How often to search for targets (in seconds)")]
        public float TargetUpdateInterval = 0.2f;
        
        protected Transform _currentTarget;
        protected Turret _turret;
        protected float _lastTargetSearchTime;
        protected int _enemyLayerMask;
        
        /// <summary>
        /// Current target (read-only)
        /// </summary>
        public Transform CurrentTarget => _currentTarget;
        
        /// <summary>
        /// Initialize components
        /// </summary>
        protected virtual void Start()
        {
            _turret = GetComponent<Turret>();
            _enemyLayerMask = EnemyLayer.value; // Cache layer mask
        }
        
        /// <summary>
        /// Update targeting and firing
        /// </summary>
        protected virtual void Update()
        {
            // Rate-limit expensive target searches
            if (Time.time - _lastTargetSearchTime > TargetUpdateInterval)
            {
                FindBestTarget();
                _lastTargetSearchTime = Time.time;
            }
            
            // Rotate and fire if we have a target
            if (_currentTarget != null)
            {
                RotateToTarget();
                TryFire();
            }
        }
        
        /// <summary>
        /// Finds the best target based on priority
        /// </summary>
        protected virtual void FindBestTarget()
        {
            // Find all enemies in range using 2D circle cast
            Collider2D[] enemies = Physics2D.OverlapCircleAll(
                transform.position, Range, _enemyLayerMask);
            
            if (enemies.Length == 0)
            {
                _currentTarget = null;
                return;
            }
            
            // Pick target based on priority
            _currentTarget = GetTargetByPriority(enemies);
        }
        
        /// <summary>
        /// Selects target based on configured priority
        /// </summary>
        protected virtual Transform GetTargetByPriority(Collider2D[] enemies)
        {
            if (enemies.Length == 0) return null;
            
            switch (Priority)
            {
                case TargetPriority.Closest:
                    return GetClosestEnemy(enemies);
                
                case TargetPriority.LowestHP:
                    return GetLowestHPEnemy(enemies);
                
                case TargetPriority.Fastest:
                    return GetFastestEnemy(enemies);
                
                case TargetPriority.NearestToBase:
                    return GetNearestToBase(enemies);
                
                default:
                    return GetClosestEnemy(enemies);
            }
        }
        
        /// <summary>
        /// Gets closest enemy to turret
        /// </summary>
        protected virtual Transform GetClosestEnemy(Collider2D[] enemies)
        {
            Transform closest = null;
            float closestDist = Mathf.Infinity;
            
            foreach (Collider2D enemy in enemies)
            {
                float dist = Vector3.Distance(transform.position, enemy.transform.position);
                if (dist < closestDist)
                {
                    closestDist = dist;
                    closest = enemy.transform;
                }
            }
            
            return closest;
        }
        
        /// <summary>
        /// Gets enemy with lowest health (requires Health component)
        /// </summary>
        protected virtual Transform GetLowestHPEnemy(Collider2D[] enemies)
        {
            Transform lowestHP = null;
            float lowestHealth = Mathf.Infinity;
            
            foreach (Collider2D enemy in enemies)
            {
                Health health = enemy.GetComponent<Health>();
                if (health != null && health.CurrentHealth < lowestHealth)
                {
                    lowestHealth = health.CurrentHealth;
                    lowestHP = enemy.transform;
                }
            }
            
            return lowestHP ?? GetClosestEnemy(enemies);
        }
        
        /// <summary>
        /// Gets fastest moving enemy (placeholder - requires velocity tracking)
        /// </summary>
        protected virtual Transform GetFastestEnemy(Collider2D[] enemies)
        {
            // TODO: Implement when enemy velocity is available
            return GetClosestEnemy(enemies);
        }
        
        /// <summary>
        /// Gets enemy nearest to base (placeholder - requires base reference)
        /// </summary>
        protected virtual Transform GetNearestToBase(Collider2D[] enemies)
        {
            // TODO: Implement when base position is known
            // For now, target enemies with lowest Z position (closest to bottom)
            Transform nearest = null;
            float lowestZ = Mathf.Infinity;
            
            foreach (Collider2D enemy in enemies)
            {
                if (enemy.transform.position.z < lowestZ)
                {
                    lowestZ = enemy.transform.position.z;
                    nearest = enemy.transform;
                }
            }
            
            return nearest ?? GetClosestEnemy(enemies);
        }
        
        /// <summary>
        /// Rotates barrel toward target
        /// </summary>
        protected virtual void RotateToTarget()
        {
            if (_currentTarget == null || _turret == null || _turret.Visuals == null)
                return;
            
            Vector3 direction = _currentTarget.position - transform.position;
            _turret.Visuals.RotateBarrel(direction);
        }
        
        /// <summary>
        /// Attempts to fire weapon at target
        /// </summary>
        protected virtual void TryFire()
        {
            if (_turret == null || _turret.Weapon == null || _currentTarget == null)
                return;
            
            // Only fire if weapon is idle (respects fire rate)
            if (_turret.Weapon.WeaponState.CurrentState == Weapon.WeaponStates.WeaponIdle)
            {
                _turret.Weapon.WeaponInputStart();
                _turret.Visuals?.PlayFireAnimation();
            }
        }
        
        /// <summary>
        /// Draws range gizmo
        /// </summary>
        protected virtual void OnDrawGizmos()
        {
            // Draw range circle
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, Range);
            
            // Draw line to current target
            if (_currentTarget != null)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawLine(transform.position, _currentTarget.position);
            }
        }
    }
    
    /// <summary>
    /// Target priority strategies
    /// </summary>
    public enum TargetPriority
    {
        Closest,      // Nearest enemy
        LowestHP,     // Weakest enemy
        Fastest,      // Highest speed enemy
        NearestToBase // Enemy closest to base (most dangerous)
    }
}
