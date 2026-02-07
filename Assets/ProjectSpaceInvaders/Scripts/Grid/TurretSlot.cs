using UnityEngine;
using MoreMountains.Tools;
using MoreMountains.Feedbacks;

namespace MoreMountains.TopDownEngine
{
    /// <summary>
    /// Represents a single slot in a grid that can hold a turret
    /// </summary>
    public class TurretSlot : TopDownMonoBehaviour
    {
        [Header("Slot Configuration")]
        [MMReadOnly]
        [Tooltip("Which grid this slot belongs to")]
        public GridType GridType;
        
        [MMReadOnly]
        [Tooltip("Row index in the grid (0-based)")]
        public int Row;
        
        [MMReadOnly]
        [Tooltip("Column index in the grid (0-based)")]
        public int Column;
        
        [Header("Visual Feedback")]
        [Tooltip("Visual representation of the slot (optional)")]
        public SpriteRenderer SlotVisual;
        
        [Tooltip("Color when slot is empty")]
        public Color EmptyColor = new Color(1f, 1f, 1f, 0.3f);
        
        [Tooltip("Color when slot is occupied")]
        public Color OccupiedColor = new Color(0.5f, 1f, 0.5f, 0.5f);
        
        [Header("Feedbacks")]
        [Tooltip("Feedback to play when a turret is placed")]
        public MMFeedbacks PlaceFeedback;
        
        [Tooltip("Feedback to play when a turret is removed")]
        public MMFeedbacks RemoveFeedback;
        
        /// <summary>
        /// The turret currently occupying this slot
        /// </summary>
        public Turret OccupiedTurret { get; protected set; }
        
        /// <summary>
        /// Whether this slot is empty
        /// </summary>
        public bool IsEmpty => OccupiedTurret == null;
        
        /// <summary>
        /// Initializes the slot with grid information
        /// </summary>
        public virtual void Initialize(GridType gridType, int row, int column)
        {
            GridType = gridType;
            Row = row;
            Column = column;
            gameObject.name = $"{gridType}Slot_{row}_{column}";
            
            UpdateVisual();
        }
        
        /// <summary>
        /// Places a turret in this slot
        /// </summary>
        public virtual void PlaceTurret(Turret turret)
        {
            if (turret == null)
            {
                Debug.LogWarning($"Attempted to place null turret in {gameObject.name}");
                return;
            }
            
            if (!IsEmpty)
            {
                Debug.LogWarning($"Slot {gameObject.name} is already occupied by {OccupiedTurret.name}");
                return;
            }
            
            // Set turret reference
            OccupiedTurret = turret;
            
            // Parent turret to this slot
            turret.transform.SetParent(transform);
            turret.transform.localPosition = Vector3.zero;
            
            // Update turret's slot reference
            turret.CurrentSlot = this;
            
            // Play feedback
            PlaceFeedback?.PlayFeedbacks();
            
            // Update visual
            UpdateVisual();
        }
        
        /// <summary>
        /// Removes and returns the turret from this slot
        /// </summary>
        public virtual Turret RemoveTurret()
        {
            if (IsEmpty)
            {
                Debug.LogWarning($"Attempted to remove turret from empty slot {gameObject.name}");
                return null;
            }
            
            Turret turret = OccupiedTurret;
            OccupiedTurret = null;
            
            // Clear turret's slot reference
            if (turret != null)
            {
                turret.CurrentSlot = null;
            }
            
            // Play feedback
            RemoveFeedback?.PlayFeedbacks();
            
            // Update visual
            UpdateVisual();
            
            return turret;
        }
        
        /// <summary>
        /// Updates the visual representation based on occupancy
        /// </summary>
        protected virtual void UpdateVisual()
        {
            if (SlotVisual != null)
            {
                SlotVisual.color = IsEmpty ? EmptyColor : OccupiedColor;
            }
        }
        
        /// <summary>
        /// Draws gizmos in editor for debugging
        /// </summary>
        protected virtual void OnDrawGizmos()
        {
            Gizmos.color = IsEmpty ? Color.green : Color.blue;
            Gizmos.DrawWireCube(transform.position, Vector3.one * 0.8f);
            
            // Draw grid type indicator
            #if UNITY_EDITOR
            UnityEditor.Handles.Label(transform.position + Vector3.up * 0.5f, 
                $"{GridType}\n[{Row},{Column}]");
            #endif
        }
    }
}
