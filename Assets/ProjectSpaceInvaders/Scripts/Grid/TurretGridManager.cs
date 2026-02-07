using UnityEngine;
using MoreMountains.Tools;
using System.Collections.Generic;

namespace MoreMountains.TopDownEngine
{
    /// <summary>
    /// Manages the three grids (Firing, Active, Passive) for turret placement
    /// </summary>
    [AddComponentMenu("TopDown Engine/Managers/Turret Grid Manager")]
    public class TurretGridManager : MMSingleton<TurretGridManager>
    {
        [Header("Grid Configurations")]
        [MMInformation("Configure the size of each grid. Firing Grid: turrets auto-fire. Active Grid: tap to deploy. Passive Grid: auto-backfills Active.", MMInformationAttribute.InformationType.Info, false)]
        
        [Tooltip("Firing Grid configuration (turrets auto-fire at enemies)")]
        public GridConfig FiringGridConfig = new GridConfig(1, 5);
        
        [Tooltip("Active Grid configuration (player taps to deploy)")]
        public GridConfig ActiveGridConfig = new GridConfig(1, 5);
        
        [Tooltip("Passive Grid configuration (auto-backfills Active Grid)")]
        public GridConfig PassiveGridConfig = new GridConfig(3, 5);
        
        [Header("Spacing")]
        [Tooltip("Distance between slot centers (in world units)")]
        public float SlotSpacing = 1.5f;
        
        [Tooltip("Vertical distance between grids (in world units)")]
        public float GridVerticalGap = 2f;
        
        [Header("Grid Positions (2D)")]
        [Tooltip("Y position of the Firing Grid (top)")]
        public float FiringGridY = 5f;
        
        [Tooltip("Y position of the Active Grid (middle)")]
        public float ActiveGridY = 0f;
        
        [Tooltip("Y position of the Passive Grid (bottom)")]
        public float PassiveGridY = -5f;
        
        [Header("Scene References")]
        [Tooltip("Container for Firing Grid slots (create manually in scene)")]
        public Transform FiringGridContainer;
        
        [Tooltip("Container for Active Grid slots (create manually in scene)")]
        public Transform ActiveGridContainer;
        
        [Tooltip("Container for Passive Grid slots (create manually in scene)")]
        public Transform PassiveGridContainer;
        
        [Header("Designer Tools")]
        [MMInspectorButton("GenerateSlotGameObjects")]
        public bool GenerateSlotsButton;
        
        [Tooltip("Prefab for slot GameObject (used by generation tool)")]
        public GameObject SlotPrefab;
        
        [Header("Debug")]
        [MMInspectorButton("InitializeExistingSlots")]
        public bool InitializeSlotsButton;
        
        [MMInspectorButton("LogGridState")]
        public bool LogGridStateButton;
        
        /// <summary>
        /// 2D array of slots for Firing Grid
        /// </summary>
        public TurretSlot[,] FiringSlots { get; protected set; }
        
        /// <summary>
        /// 2D array of slots for Active Grid
        /// </summary>
        public TurretSlot[,] ActiveSlots { get; protected set; }
        
        /// <summary>
        /// 2D array of slots for Passive Grid
        /// </summary>
        public TurretSlot[,] PassiveSlots { get; protected set; }
        
        /// <summary>
        /// Static initialization for Enter Play Mode support
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        protected static void InitializeStatics()
        {
            _instance = null;
        }
        
        /// <summary>
        /// On Awake, initialize existing slots from scene
        /// </summary>
        protected override void Awake()
        {
            base.Awake();
            InitializeExistingSlots();
        }
        
        /// <summary>
        /// Initializes pre-placed slots from the scene
        /// </summary>
        public virtual void InitializeExistingSlots()
        {
            if (FiringGridContainer == null || ActiveGridContainer == null || PassiveGridContainer == null)
            {
                Debug.LogError("Grid containers not assigned! Please assign FiringGridContainer, ActiveGridContainer, and PassiveGridContainer in the Inspector.");
                return;
            }
            
            // Initialize each grid from existing slots in scene
            FiringSlots = InitializeGridFromContainer(FiringGridContainer, FiringGridConfig, GridType.Firing);
            ActiveSlots = InitializeGridFromContainer(ActiveGridContainer, ActiveGridConfig, GridType.Active);
            PassiveSlots = InitializeGridFromContainer(PassiveGridContainer, PassiveGridConfig, GridType.Passive);
            
            Debug.Log($"Grids initialized - Firing: {CountTotalSlots(FiringSlots)}, Active: {CountTotalSlots(ActiveSlots)}, Passive: {CountTotalSlots(PassiveSlots)}");
        }
        
        /// <summary>
        /// Initializes a grid from existing slot GameObjects in a container
        /// </summary>
        protected virtual TurretSlot[,] InitializeGridFromContainer(Transform container, GridConfig config, GridType gridType)
        {
            TurretSlot[,] slots = new TurretSlot[config.Rows, config.Columns];
            
            // Find all TurretSlot components in children
            TurretSlot[] foundSlots = container.GetComponentsInChildren<TurretSlot>();
            
            if (foundSlots.Length == 0)
            {
                Debug.LogWarning($"{gridType} grid has no slots! Use 'Generate Slot GameObjects' button to create them.");
                return slots;
            }
            
            // Organize slots by row/column (assumes slots are named properly or will be auto-assigned)
            int index = 0;
            for (int row = 0; row < config.Rows; row++)
            {
                for (int col = 0; col < config.Columns; col++)
                {
                    if (index < foundSlots.Length)
                    {
                        TurretSlot slot = foundSlots[index];
                        slot.Initialize(gridType, row, col);
                        slots[row, col] = slot;
                        index++;
                    }
                    else
                    {
                        Debug.LogWarning($"{gridType} grid expected {config.TotalSlots} slots but only found {foundSlots.Length}");
                    }
                }
            }
            
            return slots;
        }
        
        /// <summary>
        /// Generates slot GameObjects for a single grid (designer tool)
        /// </summary>
        protected virtual void GenerateSlotGameObjectsForGrid(Transform container, GridConfig config, GridType gridType)
        {
            // Clear existing slots first
            while (container.childCount > 0)
            {
                Transform child = container.GetChild(0);
                if (Application.isPlaying)
                    Destroy(child.gameObject);
                else
                    DestroyImmediate(child.gameObject);
            }
            
            // Calculate starting position to center the grid (2D: X = horizontal, Y = vertical)
            float totalWidth = (config.Columns - 1) * SlotSpacing;
            float totalHeight = (config.Rows - 1) * SlotSpacing;
            Vector3 startOffset = new Vector3(-totalWidth / 2f, totalHeight / 2f, 0);
            
            // Create slots (2D grid in XY plane)
            for (int row = 0; row < config.Rows; row++)
            {
                for (int col = 0; col < config.Columns; col++)
                {
                    Vector3 slotPosition = startOffset + new Vector3(
                        col * SlotSpacing,
                        -row * SlotSpacing,
                        0
                    );
                    
                    CreateSlot(slotPosition, container, gridType, row, col);
                }
            }
        }
        
        /// <summary>
        /// Designer tool: Generates slot GameObjects in the scene for manual placement
        /// </summary>
        public virtual void GenerateSlotGameObjects()
        {
            if (FiringGridContainer == null || ActiveGridContainer == null || PassiveGridContainer == null)
            {
                Debug.LogError("Please assign grid containers first!");
                return;
            }
            
            // Generate slots for each grid
            GenerateSlotGameObjectsForGrid(FiringGridContainer, FiringGridConfig, GridType.Firing);
            GenerateSlotGameObjectsForGrid(ActiveGridContainer, ActiveGridConfig, GridType.Active);
            GenerateSlotGameObjectsForGrid(PassiveGridContainer, PassiveGridConfig, GridType.Passive);
            
            Debug.Log("Slot GameObjects generated! You can now move them in the Scene view.");
        }
        
        /// <summary>
        /// Creates a single slot GameObject
        /// </summary>
        protected virtual void CreateSlot(Vector3 localPosition, Transform parent, GridType gridType, int row, int col)
        {
            GameObject slotObject;
            
            if (SlotPrefab != null)
            {
                slotObject = Instantiate(SlotPrefab, parent);
            }
            else
            {
                // Create basic slot if no prefab provided
                slotObject = new GameObject();
                slotObject.AddComponent<TurretSlot>();
            }
            
            slotObject.transform.SetParent(parent);
            slotObject.transform.localPosition = localPosition;
            
            // Initialize slot
            TurretSlot slot = slotObject.GetComponent<TurretSlot>();
            if (slot != null)
            {
                slot.Initialize(gridType, row, col);
            }
        }
        
        /// <summary>
        /// Counts total slots in a 2D array
        /// </summary>
        protected virtual int CountTotalSlots(TurretSlot[,] slots)
        {
            if (slots == null) return 0;
            int count = 0;
            foreach (var slot in slots)
            {
                if (slot != null) count++;
            }
            return count;
        }
        
        /// <summary>
        /// Logs current grid state (for debugging)
        /// </summary>
        protected virtual void LogGridState()
        {
            Debug.Log($"=== Grid State ===");
            Debug.Log($"Firing: {CountOccupiedSlots(FiringSlots)}/{FiringGridConfig.TotalSlots} occupied");
            Debug.Log($"Active: {CountOccupiedSlots(ActiveSlots)}/{ActiveGridConfig.TotalSlots} occupied");
            Debug.Log($"Passive: {CountOccupiedSlots(PassiveSlots)}/{PassiveGridConfig.TotalSlots} occupied");
        }
        
        /// <summary>
        /// Counts occupied slots in a grid
        /// </summary>
        protected virtual int CountOccupiedSlots(TurretSlot[,] slots)
        {
            int count = 0;
            foreach (TurretSlot slot in slots)
            {
                if (slot != null && !slot.IsEmpty)
                    count++;
            }
            return count;
        }
        
        /// <summary>
        /// Gets a slot by grid type and indices
        /// </summary>
        public virtual TurretSlot GetSlot(GridType gridType, int row, int col)
        {
            switch (gridType)
            {
                case GridType.Firing:
                    if (row >= 0 && row < FiringGridConfig.Rows && col >= 0 && col < FiringGridConfig.Columns)
                        return FiringSlots[row, col];
                    break;
                case GridType.Active:
                    if (row >= 0 && row < ActiveGridConfig.Rows && col >= 0 && col < ActiveGridConfig.Columns)
                        return ActiveSlots[row, col];
                    break;
                case GridType.Passive:
                    if (row >= 0 && row < PassiveGridConfig.Rows && col >= 0 && col < PassiveGridConfig.Columns)
                        return PassiveSlots[row, col];
                    break;
            }
            return null;
        }
    }
}
