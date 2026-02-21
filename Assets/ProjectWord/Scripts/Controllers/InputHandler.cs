using UnityEngine;
using UnityEngine.EventSystems;

namespace ProjectWord.Controllers
{
    /// <summary>
    /// Unified input handler for mouse and touch input
    /// Provides events for drag and release interactions
    /// Platform-aware: Desktop uses mouse, mobile uses touch
    /// </summary>
    public class InputHandler : MonoBehaviour
    {
        [Header("Input Settings")]
        [Tooltip("Minimum drag distance (pixels) to distinguish from click")]
        [SerializeField] private float dragThreshold = 5f;
        
        [Tooltip("Block input when pointer is over UI elements")]
        [SerializeField] private bool blockInputOverUI = true;
        
        [Header("Debug")]
        [Tooltip("Log input events to Console")]
        [SerializeField] private bool debugMode = false;
        
        // Events
        public delegate void InputStartEvent(Vector2 position);
        public delegate void InputDragEvent(Vector2 delta, Vector2 position);
        public delegate void InputEndEvent(bool wasClick, Vector2 position);
        
        public event InputStartEvent OnInputStart;
        public event InputDragEvent OnInputDrag;
        public event InputEndEvent OnInputEnd;
        
        // Internal state
        private bool isInputActive = false;
        private Vector2 inputStartPosition;
        private Vector2 previousPosition;
        private float totalDragDistance = 0f;
        
        #region Unity Lifecycle
        
        private void Update()
        {
            // Platform-specific input handling
            #if UNITY_EDITOR || UNITY_STANDALONE || UNITY_WEBGL
            HandleMouseInput();
            #elif UNITY_IOS || UNITY_ANDROID
            HandleTouchInput();
            #else
            // Fallback to mouse for unknown platforms
            HandleMouseInput();
            #endif
        }
        
        #endregion
        
        #region Mouse Input (Desktop)
        
        private void HandleMouseInput()
        {
            // Block input if over UI
            if (blockInputOverUI && IsPointerOverUI())
            {
                // If we were dragging and moved over UI, end input
                if (isInputActive)
                {
                    EndInput(Input.mousePosition);
                }
                return;
            }
            
            // Mouse button down - start input
            if (Input.GetMouseButtonDown(0))
            {
                StartInput(Input.mousePosition);
            }
            
            // Mouse button held - drag
            if (Input.GetMouseButton(0) && isInputActive)
            {
                UpdateInput(Input.mousePosition);
            }
            
            // Mouse button up - end input
            if (Input.GetMouseButtonUp(0) && isInputActive)
            {
                EndInput(Input.mousePosition);
            }
        }
        
        #endregion
        
        #region Touch Input (Mobile)
        
        private void HandleTouchInput()
        {
            if (Input.touchCount == 0)
            {
                // No touches - end input if active
                if (isInputActive)
                {
                    EndInput(previousPosition);
                }
                return;
            }
            
            // Get first touch
            Touch touch = Input.GetTouch(0);
            
            // Block input if over UI
            if (blockInputOverUI && IsPointerOverUI(touch.fingerId))
            {
                if (isInputActive)
                {
                    EndInput(touch.position);
                }
                return;
            }
            
            // Handle touch phases
            switch (touch.phase)
            {
                case TouchPhase.Began:
                    StartInput(touch.position);
                    break;
                    
                case TouchPhase.Moved:
                case TouchPhase.Stationary:
                    if (isInputActive)
                    {
                        UpdateInput(touch.position);
                    }
                    break;
                    
                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    if (isInputActive)
                    {
                        EndInput(touch.position);
                    }
                    break;
            }
        }
        
        #endregion
        
        #region Input State Management
        
        private void StartInput(Vector2 position)
        {
            isInputActive = true;
            inputStartPosition = position;
            previousPosition = position;
            totalDragDistance = 0f;
            
            OnInputStart?.Invoke(position);
            
            if (debugMode)
            {
                Debug.Log($"Input Start at {position}");
            }
        }
        
        private void UpdateInput(Vector2 currentPosition)
        {
            // Calculate delta (movement since last frame)
            Vector2 delta = currentPosition - previousPosition;
            
            // Track total drag distance
            totalDragDistance += delta.magnitude;
            
            // Emit drag event
            OnInputDrag?.Invoke(delta, currentPosition);
            
            // Update previous position
            previousPosition = currentPosition;
            
            if (debugMode && delta.magnitude > 0.1f)
            {
                Debug.Log($"Input Drag: Delta={delta}, Total Distance={totalDragDistance:F1}");
            }
        }
        
        private void EndInput(Vector2 position)
        {
            // Determine if this was a click or drag
            bool wasClick = totalDragDistance < dragThreshold;
            
            OnInputEnd?.Invoke(wasClick, position);
            
            if (debugMode)
            {
                Debug.Log($"Input End: Was Click={wasClick}, Drag Distance={totalDragDistance:F1}");
            }
            
            // Reset state
            isInputActive = false;
            totalDragDistance = 0f;
        }
        
        #endregion
        
        #region UI Detection
        
        /// <summary>
        /// Check if pointer is over UI element (mouse)
        /// </summary>
        private bool IsPointerOverUI()
        {
            return EventSystem.current != null && 
                   EventSystem.current.IsPointerOverGameObject();
        }
        
        /// <summary>
        /// Check if touch is over UI element (mobile)
        /// </summary>
        private bool IsPointerOverUI(int touchId)
        {
            return EventSystem.current != null && 
                   EventSystem.current.IsPointerOverGameObject(touchId);
        }
        
        #endregion
        
        #region Public API
        
        /// <summary>
        /// Get current drag threshold
        /// </summary>
        public float GetDragThreshold()
        {
            return dragThreshold;
        }
        
        /// <summary>
        /// Check if input is currently active
        /// </summary>
        public bool IsActive()
        {
            return isInputActive;
        }
        
        /// <summary>
        /// Get total drag distance for current gesture
        /// </summary>
        public float GetTotalDragDistance()
        {
            return totalDragDistance;
        }
        
        #endregion
    }
}
