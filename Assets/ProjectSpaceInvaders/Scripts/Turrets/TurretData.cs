using UnityEngine;

namespace MoreMountains.TopDownEngine
{
    /// <summary>
    /// ScriptableObject containing turret stats and configuration
    /// </summary>
    [CreateAssetMenu(fileName = "TurretData", menuName = "TopDown Engine/Turret Data", order = 1)]
    public class TurretData : ScriptableObject
    {
        [Header("Identity")]
        [Tooltip("Display name of this turret type")]
        public string TurretName = "Warrior";
        
        [Tooltip("Description of this turret")]
        [TextArea(2, 4)]
        public string Description = "Basic turret with balanced stats";
        
        [Header("Combat Stats")]
        [Tooltip("Damage dealt per hit")]
        public int Damage = 10;
        
        [Tooltip("Maximum range for targeting enemies")]
        public float Range = 10f;
        
        [Tooltip("Time between shots (in seconds)")]
        public float FireRate = 1f;
        
        [Header("Visuals")]
        [Tooltip("Sprite for the turret base (doesn't rotate)")]
        public Sprite BaseSprite;
        
        [Tooltip("Sprite for the turret barrel (rotates toward target)")]
        public Sprite BarrelSprite;
        
        [Tooltip("Color tint for this turret")]
        public Color TurretColor = Color.white;
    }
}
