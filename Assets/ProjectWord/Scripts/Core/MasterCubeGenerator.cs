using UnityEngine;
using System.Collections.Generic;

namespace ProjectWord.Core
{
    /// <summary>
    /// Generates and manages a 3D grid of Word Cubes
    /// Configurable dimensions, spacing, and materials
    /// </summary>
    public class MasterCubeGenerator : MonoBehaviour
    {
        [Header("Grid Configuration")]
        [Tooltip("Number of cubes along X axis (width)")]
        [Range(1, 30)]
        public int sizeX = 5;
        
        [Tooltip("Number of cubes along Y axis (height)")]
        [Range(1, 30)]
        public int sizeY = 5;
        
        [Tooltip("Number of cubes along Z axis (depth)")]
        [Range(1, 30)]
        public int sizeZ = 5;
        
        [Tooltip("Size of each individual cube (scale)")]
        [Range(0.1f, 5f)]
        public float cubeSize = 1f;
        
        [Tooltip("Spacing between cubes (0 = touching, 0.1 = small gap)")]
        [Range(0f, 1f)]
        public float spacing = 0.1f;
        
        [Header("References")]
        [Tooltip("Prefab to instantiate for each cube")]
        [SerializeField] private GameObject wordCubePrefab;
        
        [Tooltip("Parent transform to hold all generated cubes")]
        [SerializeField] private Transform masterCubeParent;
        
        [Header("Materials")]
        [Tooltip("Material for inactive cubes (wireframe)")]
        [SerializeField] private Material wireframeMaterial;
        
        [Tooltip("Material for active cubes (solid)")]
        [SerializeField] private Material solidMaterial;
        
        [Header("Runtime Options")]
        [Tooltip("Automatically generate grid on Start()")]
        [SerializeField] private bool autoGenerateOnStart = false;
        
        [Tooltip("Assign random letters to all cubes on generation")]
        [SerializeField] private bool assignRandomLetters = false;
        
        [Header("Performance")]
        [Tooltip("Use object pooling for large grids (10x10x10+)")]
        [SerializeField] private bool useObjectPooling = false;
        
        [Header("Debug")]
        [Tooltip("Show grid bounds in Scene view")]
        [SerializeField] private bool showGridBounds = true;
        
        [Tooltip("Log generation statistics to Console")]
        [SerializeField] private bool logGenerationStats = true;
        
        // Internal data structures
        private WordCube[,,] cubeGrid;
        private List<WordCube> allCubes = new List<WordCube>();
        private Queue<GameObject> cubePool = new Queue<GameObject>();
        
        // Grid bounds for visualization
        private Bounds gridBounds;
        
        #region Unity Lifecycle
        
        private void Start()
        {
            if (autoGenerateOnStart)
            {
                GenerateGrid();
            }
        }
        
        #endregion
        
        #region Public Methods - Grid Generation
        
        /// <summary>
        /// Generate the complete 3D grid of Word Cubes
        /// Clears any existing grid first
        /// </summary>
        [ContextMenu("Generate Grid")]
        public void GenerateGrid()
        {
            // Validation
            if (wordCubePrefab == null)
            {
                Debug.LogError("MasterCubeGenerator: WordCube prefab is not assigned!");
                return;
            }
            
            float startTime = Time.realtimeSinceStartup;
            
            // Clear existing grid
            ClearGrid();
            
            // Create parent if needed
            CreateMasterCubeParent();
            
            // Generate all cubes
            GenerateCubes();
            
            // Center the grid for proper rotation
            CenterGrid();
            
            // Calculate grid bounds for visualization
            CalculateGridBounds();
            
            // Optional: Assign random letters for testing
            if (assignRandomLetters)
            {
                AssignRandomLettersToAll();
            }
            
            // Log statistics
            if (logGenerationStats)
            {
                float elapsedTime = (Time.realtimeSinceStartup - startTime) * 1000f;
                Debug.Log($"<color=green>Grid Generated Successfully!</color>\n" +
                         $"Dimensions: {sizeX}×{sizeY}×{sizeZ}\n" +
                         $"Total Cubes: {allCubes.Count}\n" +
                         $"Generation Time: {elapsedTime:F2}ms");
            }
        }
        
        /// <summary>
        /// Clear all cubes from the grid
        /// Destroys GameObjects and resets data structures
        /// </summary>
        [ContextMenu("Clear Grid")]
        public void ClearGrid()
        {
            allCubes.Clear();
            
            if (masterCubeParent != null)
            {
                // Destroy all children
                for (int i = masterCubeParent.childCount - 1; i >= 0; i--)
                {
                    Transform child = masterCubeParent.GetChild(i);
                    
                    if (useObjectPooling)
                    {
                        ReturnToPool(child.gameObject);
                    }
                    else
                    {
                        if (Application.isPlaying)
                        {
                            Destroy(child.gameObject);
                        }
                        else
                        {
                            DestroyImmediate(child.gameObject);
                        }
                    }
                }
            }
            
            if (logGenerationStats)
            {
                Debug.Log("Grid cleared successfully");
            }
        }
        
        #endregion
        
        #region Public Methods - Cube Access
        
        /// <summary>
        /// Get a specific cube by its grid position
        /// </summary>
        /// <param name="gridPos">Grid position (X, Y, Z indices)</param>
        /// <returns>WordCube at that position, or null if out of bounds</returns>
        public WordCube GetCube(Vector3Int gridPos)
        {
            if (!IsValidGridPosition(gridPos))
            {
                return null;
            }
            
            return cubeGrid[gridPos.x, gridPos.y, gridPos.z];
        }
        
        /// <summary>
        /// Get a cube at integer coordinates
        /// </summary>
        public WordCube GetCube(int x, int y, int z)
        {
            return GetCube(new Vector3Int(x, y, z));
        }
        
        /// <summary>
        /// Get all cubes in the grid as a flat list
        /// </summary>
        /// <returns>List of all WordCube instances</returns>
        public List<WordCube> GetAllCubes()
        {
            return allCubes;
        }
        
        /// <summary>
        /// Get all active (solid) cubes
        /// </summary>
        public List<WordCube> GetActiveCubes()
        {
            return allCubes.FindAll(cube => cube.data != null && cube.data.isActive);
        }
        
        /// <summary>
        /// Get all inactive (wireframe) cubes
        /// </summary>
        public List<WordCube> GetInactiveCubes()
        {
            return allCubes.FindAll(cube => cube.data != null && !cube.data.isActive);
        }
        
        /// <summary>
        /// Get the MasterCube parent transform (for rotation)
        /// </summary>
        public Transform GetMasterCubeParent()
        {
            return masterCubeParent;
        }
        
        /// <summary>
        /// Get the calculated center position of the grid in world space
        /// </summary>
        public Vector3 GetGridCenter()
        {
            return masterCubeParent != null ? masterCubeParent.position : transform.position;
        }
        
        /// <summary>
        /// Get total cube count
        /// </summary>
        public int GetTotalCubeCount()
        {
            return allCubes.Count;
        }
        
        #endregion
        
        #region Public Methods - Grid Utilities
        
        /// <summary>
        /// Assign random letters to all cubes in the grid
        /// Useful for testing and prototyping
        /// </summary>
        [ContextMenu("Assign Random Letters to All")]
        public void AssignRandomLettersToAll()
        {
            foreach (WordCube cube in allCubes)
            {
                if (cube != null)
                {
                    cube.AssignRandomLetters();
                }
            }
            
            Debug.Log($"Assigned random letters to {allCubes.Count} cubes");
        }
        
        /// <summary>
        /// Activate all cubes in the grid
        /// </summary>
        [ContextMenu("Activate All Cubes")]
        public void ActivateAllCubes()
        {
            foreach (WordCube cube in allCubes)
            {
                if (cube != null && cube.data != null && !cube.data.isActive)
                {
                    cube.Activate();
                }
            }
        }
        
        /// <summary>
        /// Deactivate all cubes in the grid
        /// </summary>
        [ContextMenu("Deactivate All Cubes")]
        public void DeactivateAllCubes()
        {
            foreach (WordCube cube in allCubes)
            {
                if (cube != null && cube.data != null && cube.data.isActive)
                {
                    cube.Deactivate();
                }
            }
        }
        
        /// <summary>
        /// Check if a grid position is valid (within bounds)
        /// </summary>
        public bool IsValidGridPosition(Vector3Int pos)
        {
            return pos.x >= 0 && pos.x < sizeX &&
                   pos.y >= 0 && pos.y < sizeY &&
                   pos.z >= 0 && pos.z < sizeZ;
        }
        
        #endregion
        
        #region Private Methods - Generation
        
        /// <summary>
        /// Create or ensure the MasterCube parent exists
        /// </summary>
        private void CreateMasterCubeParent()
        {
            if (masterCubeParent == null)
            {
                GameObject parentObj = new GameObject("MasterCube");
                parentObj.transform.SetParent(transform);
                parentObj.transform.localPosition = Vector3.zero;
                parentObj.transform.localRotation = Quaternion.identity;
                parentObj.transform.localScale = Vector3.one;
                masterCubeParent = parentObj.transform;
            }
        }
        
        /// <summary>
        /// Generate all cubes in the 3D grid
        /// </summary>
        private void GenerateCubes()
        {
            // Initialize 3D array
            cubeGrid = new WordCube[sizeX, sizeY, sizeZ];
            
            // Calculate spacing between cube centers
            float totalSpacing = cubeSize + spacing;
            
            // Generate cubes at each grid position
            for (int x = 0; x < sizeX; x++)
            {
                for (int y = 0; y < sizeY; y++)
                {
                    for (int z = 0; z < sizeZ; z++)
                    {
                        // Calculate world position
                        Vector3 localPosition = new Vector3(
                            x * totalSpacing,
                            y * totalSpacing,
                            z * totalSpacing
                        );
                        
                        // Create cube at this position
                        Vector3Int gridPosition = new Vector3Int(x, y, z);
                        WordCube cube = CreateCube(localPosition, gridPosition);
                        
                        // Store in data structures
                        cubeGrid[x, y, z] = cube;
                        allCubes.Add(cube);
                    }
                }
            }
        }
        
        /// <summary>
        /// Create a single cube at the specified position
        /// </summary>
        private WordCube CreateCube(Vector3 localPosition, Vector3Int gridPosition)
        {
            // Get cube GameObject (from pool or instantiate new)
            GameObject cubeObj;
            
            if (useObjectPooling && cubePool.Count > 0)
            {
                cubeObj = cubePool.Dequeue();
                cubeObj.SetActive(true);
            }
            else
            {
                cubeObj = Instantiate(wordCubePrefab, masterCubeParent);
            }
            
            // Set name and transform
            cubeObj.name = $"Cube_{gridPosition.x}_{gridPosition.y}_{gridPosition.z}";
            cubeObj.transform.localPosition = localPosition;
            cubeObj.transform.localRotation = Quaternion.identity;
            cubeObj.transform.localScale = Vector3.one * cubeSize;
            
            // Get WordCube component and initialize
            WordCube cube = cubeObj.GetComponent<WordCube>();
            if (cube != null)
            {
                cube.Initialize(gridPosition, cubeSize);
            }
            else
            {
                Debug.LogError($"WordCube component not found on prefab! Position: {gridPosition}");
            }
            
            return cube;
        }
        
        /// <summary>
        /// Center the grid so it rotates around its center point
        /// Moves each cube relative to the calculated center
        /// </summary>
        private void CenterGrid()
        {
            if (masterCubeParent == null) return;
            
            float totalSpacing = cubeSize + spacing;
            
            // Calculate the center offset
            // For a grid of N cubes, the center is at (N-1)/2 * spacing
            Vector3 centerOffset = new Vector3(
                (sizeX - 1) * totalSpacing * 0.5f,
                (sizeY - 1) * totalSpacing * 0.5f,
                (sizeZ - 1) * totalSpacing * 0.5f
            );
            
            // Offset all child cubes to center the grid at MasterCube's origin
            foreach (Transform child in masterCubeParent)
            {
                child.localPosition -= centerOffset;
            }
            
            // Ensure MasterCube parent is at origin for proper rotation
            masterCubeParent.localPosition = Vector3.zero;
            
            if (logGenerationStats)
            {
                Debug.Log($"Grid centered at origin. Center offset: {centerOffset}");
            }
        }
        
        /// <summary>
        /// Calculate bounds of the entire grid for visualization
        /// </summary>
        private void CalculateGridBounds()
        {
            float totalSpacing = cubeSize + spacing;
            
            // Grid size calculation
            Vector3 gridSize = new Vector3(
                sizeX * totalSpacing,
                sizeY * totalSpacing,
                sizeZ * totalSpacing
            );
            
            // Center is now at the MasterCube parent position (world space)
            Vector3 worldCenter = masterCubeParent != null ? masterCubeParent.position : transform.position;
            gridBounds = new Bounds(worldCenter, gridSize);
        }
        
        #endregion
        
        #region Private Methods - Object Pooling
        
        /// <summary>
        /// Get a cube from the pool or create new
        /// </summary>
        private GameObject GetPooledCube()
        {
            if (cubePool.Count > 0)
            {
                GameObject cube = cubePool.Dequeue();
                cube.SetActive(true);
                return cube;
            }
            
            return Instantiate(wordCubePrefab);
        }
        
        /// <summary>
        /// Return a cube to the pool for reuse
        /// </summary>
        private void ReturnToPool(GameObject cube)
        {
            if (cube == null) return;
            
            cube.SetActive(false);
            cube.transform.SetParent(transform);
            cubePool.Enqueue(cube);
        }
        
        #endregion
        
        #region Debug Visualization
        
        private void OnDrawGizmos()
        {
            if (!showGridBounds) return;
            
            // Draw grid bounds
            if (masterCubeParent != null && allCubes.Count > 0)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawWireCube(gridBounds.center, gridBounds.size);
                
                // Draw rotation pivot point at center
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(masterCubeParent.position, 0.3f);
                
                // Draw rotation axes
                float axisLength = Mathf.Max(gridBounds.size.x, gridBounds.size.y, gridBounds.size.z) * 0.6f;
                
                Gizmos.color = new Color(1f, 0f, 0f, 0.5f); // Red X
                Gizmos.DrawLine(masterCubeParent.position - Vector3.right * axisLength, 
                               masterCubeParent.position + Vector3.right * axisLength);
                
                Gizmos.color = new Color(0f, 1f, 0f, 0.5f); // Green Y (rotation axis)
                Gizmos.DrawLine(masterCubeParent.position - Vector3.up * axisLength, 
                               masterCubeParent.position + Vector3.up * axisLength);
                
                Gizmos.color = new Color(0f, 0f, 1f, 0.5f); // Blue Z
                Gizmos.DrawLine(masterCubeParent.position - Vector3.forward * axisLength, 
                               masterCubeParent.position + Vector3.forward * axisLength);
            }
        }
        
        private void OnDrawGizmosSelected()
        {
            // Draw coordinate axes at generator origin
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, transform.position + Vector3.right * 2f);
            
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, transform.position + Vector3.up * 2f);
            
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(transform.position, transform.position + Vector3.forward * 2f);
            
            // Draw grid info in scene view
            #if UNITY_EDITOR
            if (allCubes.Count > 0)
            {
                UnityEditor.Handles.Label(
                    transform.position + Vector3.up * (gridBounds.size.y * 0.5f + 1f),
                    $"Master Cube Grid\n{sizeX}×{sizeY}×{sizeZ} = {allCubes.Count} cubes",
                    new GUIStyle()
                    {
                        normal = new GUIStyleState() { textColor = Color.white },
                        fontSize = 12,
                        alignment = TextAnchor.MiddleCenter,
                        fontStyle = FontStyle.Bold
                    }
                );
            }
            #endif
        }
        
        #endregion
        
        #region Context Menu - Testing
        
        [ContextMenu("Generate Small Test Grid (3x3x3)")]
        private void GenerateSmallTestGrid()
        {
            sizeX = sizeY = sizeZ = 3;
            GenerateGrid();
        }
        
        [ContextMenu("Generate Medium Test Grid (5x5x5)")]
        private void GenerateMediumTestGrid()
        {
            sizeX = sizeY = sizeZ = 5;
            GenerateGrid();
        }
        
        [ContextMenu("Generate Large Test Grid (10x10x10)")]
        private void GenerateLargeTestGrid()
        {
            sizeX = sizeY = sizeZ = 10;
            useObjectPooling = true; // Enable pooling for large grids
            GenerateGrid();
        }
        
        [ContextMenu("Print Grid Statistics")]
        private void PrintGridStatistics()
        {
            int totalCubes = allCubes.Count;
            int activeCubes = GetActiveCubes().Count;
            int inactiveCubes = GetInactiveCubes().Count;
            
            Debug.Log($"<b>Grid Statistics:</b>\n" +
                     $"Dimensions: {sizeX}×{sizeY}×{sizeZ}\n" +
                     $"Total Cubes: {totalCubes}\n" +
                     $"Active Cubes: {activeCubes}\n" +
                     $"Inactive Cubes: {inactiveCubes}\n" +
                     $"Cube Size: {cubeSize}\n" +
                     $"Spacing: {spacing}\n" +
                     $"Object Pooling: {useObjectPooling}");
        }
        
        #endregion
    }
}
