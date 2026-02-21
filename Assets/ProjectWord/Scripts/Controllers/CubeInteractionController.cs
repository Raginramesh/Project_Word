using UnityEngine;
using ProjectWord.Core;

namespace ProjectWord.Controllers
{
    /// <summary>
    /// Handles cube interaction via raycasting
    /// Detects clicks and activates cubes
    /// </summary>
    public class CubeInteractionController : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("Camera used for raycasting")]
        [SerializeField] private Camera mainCamera;
        
        [Tooltip("Input handler component")]
        [SerializeField] private InputHandler inputHandler;
        
        [Header("Raycast Settings")]
        [Tooltip("Layer mask for cube raycasting")]
        [SerializeField] private LayerMask cubeLayerMask;
        
        [Tooltip("Maximum raycast distance")]
        [SerializeField] private float maxRaycastDistance = 100f;
        
        [Header("Click Detection")]
        [Tooltip("Use input handler's click detection")]
        [SerializeField] private bool useInputHandlerClickDetection = true;
        
        [Header("Debug")]
        [Tooltip("Show raycast visualization in Scene view")]
        [SerializeField] private bool showDebugRay = true;
        
        [Tooltip("Ray visualization color")]
        [SerializeField] private Color debugRayColor = Color.red;
        
        [Tooltip("Log interaction events")]
        [SerializeField] private bool debugMode = false;
        
        #region Unity Lifecycle
        
        private void Awake()
        {
            // Auto-find camera if not assigned
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
                
                if (mainCamera == null)
                {
                    Debug.LogError("CubeInteractionController: No camera found! Interaction disabled.");
                    enabled = false;
                    return;
                }
            }
            
            // Auto-find input handler if not assigned
            if (inputHandler == null && useInputHandlerClickDetection)
            {
                inputHandler = GetComponent<InputHandler>();
                if (inputHandler == null)
                {
                    inputHandler = FindObjectOfType<InputHandler>();
                }
            }
            
            // Validate layer mask
            if (cubeLayerMask == 0)
            {
                Debug.LogWarning("CubeInteractionController: Layer mask is not set! Defaulting to 'WordCube' layer.");
                cubeLayerMask = LayerMask.GetMask("WordCube");
            }
        }
        
        private void OnEnable()
        {
            // Subscribe to input events if using InputHandler
            if (useInputHandlerClickDetection && inputHandler != null)
            {
                inputHandler.OnInputEnd += HandleInputEnd;
            }
        }
        
        private void OnDisable()
        {
            // Unsubscribe from input events
            if (useInputHandlerClickDetection && inputHandler != null)
            {
                inputHandler.OnInputEnd -= HandleInputEnd;
            }
        }
        
        private void Update()
        {
            // Fallback: Manual click detection if not using InputHandler
            if (!useInputHandlerClickDetection)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    RaycastForCube(Input.mousePosition);
                }
            }
        }
        
        #endregion
        
        #region Input Handling
        
        /// <summary>
        /// Handle input end event from InputHandler
        /// Only raycast if it was a click (not a drag)
        /// </summary>
        private void HandleInputEnd(bool wasClick, Vector2 position)
        {
            if (wasClick)
            {
                RaycastForCube(position);
            }
        }
        
        #endregion
        
        #region Raycasting
        
        /// <summary>
        /// Perform raycast from screen position to detect cube
        /// </summary>
        private void RaycastForCube(Vector2 screenPosition)
        {
            // Create ray from camera through screen position
            Ray ray = mainCamera.ScreenPointToRay(screenPosition);
            
            // Visualize ray in Scene view
            if (showDebugRay)
            {
                Debug.DrawRay(ray.origin, ray.direction * maxRaycastDistance, debugRayColor, 1f);
            }
            
            // Perform raycast
            if (Physics.Raycast(ray, out RaycastHit hit, maxRaycastDistance, cubeLayerMask))
            {
                // Get WordCube component
                WordCube cube = hit.collider.GetComponent<WordCube>();
                
                if (cube != null)
                {
                    OnCubeClicked(cube, hit);
                }
                else
                {
                    if (debugMode)
                    {
                        Debug.LogWarning($"Hit object '{hit.collider.gameObject.name}' but no WordCube component found!");
                    }
                }
            }
            else
            {
                if (debugMode)
                {
                    Debug.Log("Raycast hit nothing");
                }
            }
        }
        
        /// <summary>
        /// Handle cube click
        /// </summary>
        private void OnCubeClicked(WordCube cube, RaycastHit hit)
        {
            if (cube.data == null)
            {
                Debug.LogWarning("Cube data is null! Cube may not be initialized.");
                return;
            }
            
            // Check if cube is already active
            if (cube.data.isActive)
            {
                if (debugMode)
                {
                    Debug.Log($"Cube at {cube.data.gridPosition} is already active - ignoring click");
                }
                return;
            }
            
            // Activate the cube
            if (debugMode)
            {
                Debug.Log($"Activating cube at {cube.data.gridPosition}");
            }
            
            cube.Activate();
            
            // Optional: Add feedback here (sound, particles, etc.)
            // PlayClickFeedback(hit.point);
        }
        
        #endregion
        
        #region Public API
        
        /// <summary>
        /// Get camera used for raycasting
        /// </summary>
        public Camera GetCamera()
        {
            return mainCamera;
        }
        
        /// <summary>
        /// Get cube layer mask
        /// </summary>
        public LayerMask GetCubeLayerMask()
        {
            return cubeLayerMask;
        }
        
        /// <summary>
        /// Manually trigger raycast at position (for testing)
        /// </summary>
        public void TriggerRaycast(Vector2 screenPosition)
        {
            RaycastForCube(screenPosition);
        }
        
        #endregion
        
        #region Debug Visualization
        
        private void OnDrawGizmos()
        {
            if (!showDebugRay || mainCamera == null) return;
            
            // Draw camera frustum
            Gizmos.color = Color.cyan;
            Gizmos.matrix = mainCamera.transform.localToWorldMatrix;
            Gizmos.DrawFrustum(Vector3.zero, mainCamera.fieldOfView, maxRaycastDistance, mainCamera.nearClipPlane, mainCamera.aspect);
            Gizmos.matrix = Matrix4x4.identity;
        }
        
        #endregion
        
        #region Context Menu (Editor Testing)
        
        [ContextMenu("Test Raycast at Screen Center")]
        private void TestRaycastCenter()
        {
            Vector2 screenCenter = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            RaycastForCube(screenCenter);
        }
        
        #endregion
    }
}
