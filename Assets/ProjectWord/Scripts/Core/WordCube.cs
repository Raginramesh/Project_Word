using UnityEngine;

namespace ProjectWord.Core
{
    /// <summary>
    /// Component attached to each individual Word Cube in the grid
    /// Handles cube state, rendering, and activation
    /// </summary>
    [RequireComponent(typeof(BoxCollider))]
    [RequireComponent(typeof(MeshRenderer))]
    [RequireComponent(typeof(MeshFilter))]
    public class WordCube : MonoBehaviour
    {
        [Header("Data")]
        [Tooltip("Stores grid position, letters, and active state")]
        public CubeData data;
        
        [Header("Component References")]
        [SerializeField] private MeshRenderer meshRenderer;
        [SerializeField] private BoxCollider boxCollider;
        [SerializeField] private MeshFilter meshFilter;
        
        [Header("Materials")]
        [Tooltip("Material used when cube is inactive (wireframe)")]
        [SerializeField] private Material wireframeMaterial;
        
        [Tooltip("Material used when cube is activated (solid)")]
        [SerializeField] private Material solidMaterial;
        
        [Header("Visual Settings")]
        [Tooltip("Color tint for this cube (multiplied with material color)")]
        [SerializeField] private Color cubeColor = Color.white;
        
        [Header("Debug")]
        [Tooltip("Show debug gizmos in Scene view")]
        [SerializeField] private bool showGizmos = true;
        
        [Tooltip("Show grid position label in Scene view")]
        [SerializeField] private bool showGridLabel = false;
        
        // Cached material property block for efficient per-instance rendering
        private MaterialPropertyBlock propertyBlock;
        private static readonly int ColorProperty = Shader.PropertyToID("_Color");
        private static readonly int BaseColorProperty = Shader.PropertyToID("_BaseColor");
        
        #region Unity Lifecycle
        
        private void Awake()
        {
            // Cache component references if not already assigned
            if (meshRenderer == null)
                meshRenderer = GetComponent<MeshRenderer>();
            
            if (boxCollider == null)
                boxCollider = GetComponent<BoxCollider>();
            
            if (meshFilter == null)
                meshFilter = GetComponent<MeshFilter>();
            
            // Initialize material property block for per-instance properties
            propertyBlock = new MaterialPropertyBlock();
        }
        
        #endregion
        
        #region Public Methods
        
        /// <summary>
        /// Initialize this cube with grid position and size
        /// Called by MasterCubeGenerator when creating the grid
        /// </summary>
        /// <param name="gridPos">Position in the grid (X, Y, Z indices)</param>
        /// <param name="size">Physical size of the cube</param>
        public void Initialize(Vector3Int gridPos, float size)
        {
            // Create data structure
            data = new CubeData(gridPos);
            
            // Set collider size to match cube size
            if (boxCollider != null)
            {
                boxCollider.size = Vector3.one * size;
            }
            
            // Start in wireframe state (inactive)
            SetWireframeState();
            
            // Apply cube color
            ApplyCubeColor();
        }
        
        /// <summary>
        /// Activate this cube (changes from wireframe to solid)
        /// Called when player clicks on the cube
        /// </summary>
        public void Activate()
        {
            // Don't activate if already active
            if (data.isActive)
            {
                Debug.Log($"Cube at {data.gridPosition} is already active");
                return;
            }
            
            // Update state
            data.isActive = true;
            
            // Change visual appearance to solid
            SetSolidState();
            
            // TODO Phase 6: Show letters on cube faces
            Debug.Log($"Activated cube at {data.gridPosition}");
        }
        
        /// <summary>
        /// Deactivate this cube (changes from solid to wireframe)
        /// Useful for resetting the puzzle
        /// </summary>
        public void Deactivate()
        {
            if (!data.isActive) return;
            
            data.isActive = false;
            SetWireframeState();
            
            // TODO Phase 6: Hide letters
            Debug.Log($"Deactivated cube at {data.gridPosition}");
        }
        
        /// <summary>
        /// Set a letter on a specific face of this cube
        /// </summary>
        public void SetFaceLetter(CubeFace face, char letter)
        {
            if (data != null)
            {
                data.SetLetter(face, letter);
            }
        }
        
        /// <summary>
        /// Assign random letters to all faces (useful for testing)
        /// </summary>
        public void AssignRandomLetters()
        {
            if (data != null)
            {
                data.AssignRandomLetters();
            }
        }
        
        /// <summary>
        /// Set the color tint for this cube
        /// </summary>
        public void SetColor(Color color)
        {
            cubeColor = color;
            ApplyCubeColor();
        }
        
        #endregion
        
        #region Private Methods
        
        /// <summary>
        /// Change cube appearance to wireframe (inactive state)
        /// </summary>
        private void SetWireframeState()
        {
            if (meshRenderer != null && wireframeMaterial != null)
            {
                meshRenderer.sharedMaterial = wireframeMaterial;
                ApplyCubeColor();
            }
        }
        
        /// <summary>
        /// Change cube appearance to solid (active state)
        /// </summary>
        private void SetSolidState()
        {
            if (meshRenderer != null && solidMaterial != null)
            {
                meshRenderer.sharedMaterial = solidMaterial;
                ApplyCubeColor();
            }
        }
        
        /// <summary>
        /// Apply color tint to cube using MaterialPropertyBlock for GPU instancing
        /// </summary>
        private void ApplyCubeColor()
        {
            if (meshRenderer == null || propertyBlock == null) return;
            
            // Try both common color property names for shader compatibility
            propertyBlock.SetColor(ColorProperty, cubeColor);
            propertyBlock.SetColor(BaseColorProperty, cubeColor);
            
            meshRenderer.SetPropertyBlock(propertyBlock);
        }
        
        #endregion
        
        #region Debug Visualization
        
        private void OnDrawGizmos()
        {
            if (!showGizmos || data == null) return;
            
            // Draw wireframe cube
            Gizmos.color = data.isActive ? Color.green : Color.gray;
            Gizmos.DrawWireCube(transform.position, Vector3.one * 0.95f);
            
            // Draw small sphere at cube center
            Gizmos.color = data.isActive ? Color.cyan : Color.yellow;
            Gizmos.DrawSphere(transform.position, 0.05f);
        }
        
        private void OnDrawGizmosSelected()
        {
            if (data == null) return;
            
            // Draw selection highlight
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(transform.position, Vector3.one * 1.1f);
            
            #if UNITY_EDITOR
            if (showGridLabel)
            {
                // Draw grid position label in Scene view
                UnityEditor.Handles.Label(
                    transform.position + Vector3.up * 0.6f,
                    $"[{data.gridPosition.x},{data.gridPosition.y},{data.gridPosition.z}]\n" +
                    $"{(data.isActive ? "ACTIVE" : "INACTIVE")}",
                    new GUIStyle() 
                    { 
                        normal = new GUIStyleState() { textColor = Color.white },
                        fontSize = 10,
                        alignment = TextAnchor.MiddleCenter
                    }
                );
            }
            #endif
        }
        
        #endregion
        
        #region Context Menu (Editor Testing)
        
        [ContextMenu("Activate Cube")]
        private void TestActivate()
        {
            Activate();
        }
        
        [ContextMenu("Deactivate Cube")]
        private void TestDeactivate()
        {
            Deactivate();
        }
        
        [ContextMenu("Assign Random Letters")]
        private void TestRandomLetters()
        {
            AssignRandomLetters();
            Debug.Log($"Assigned random letters to cube at {data.gridPosition}: " +
                     $"[{string.Join(",", data.faceLetters)}]");
        }
        
        [ContextMenu("Print Cube Info")]
        private void PrintInfo()
        {
            if (data != null)
            {
                Debug.Log(data.ToString());
            }
            else
            {
                Debug.LogWarning("Cube data is null. Initialize the cube first.");
            }
        }
        
        #endregion
    }
}
