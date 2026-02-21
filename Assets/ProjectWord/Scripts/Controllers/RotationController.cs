using UnityEngine;
using System.Collections;

namespace ProjectWord.Controllers
{
    /// <summary>
    /// Controls rotation of the Master Cube based on input
    /// Supports free rotation during drag and configurable snap angles on release
    /// </summary>
    public class RotationController : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("The transform to rotate (MasterCube parent)")]
        [SerializeField] private Transform targetTransform;
        
        [Tooltip("Input handler component")]
        [SerializeField] private InputHandler inputHandler;
        
        [Header("Rotation Settings")]
        [Tooltip("Rotation speed multiplier")]
        [Range(0.1f, 2f)]
        [SerializeField] private float rotationSpeed = 0.5f;
        
        [Tooltip("Invert rotation direction")]
        [SerializeField] private bool invertRotation = false;
        
        [Header("Snap Settings")]
        [Tooltip("Enable snapping when drag ends")]
        [SerializeField] private bool enableSnapping = true;
        
        [Tooltip("Angle to snap to (90 = quarter turns, 45 = eighth turns, 30 = twelfth turns)")]
        [SerializeField] private float snapAngle = 90f;
        
        [Tooltip("Speed of snap animation (higher = faster)")]
        [Range(1f, 20f)]
        [SerializeField] private float snapSpeed = 8f;
        
        [Tooltip("Snap animation mode")]
        [SerializeField] private SnapMode snapMode = SnapMode.Smooth;
        
        [Header("Axis Lock")]
        [Tooltip("Only rotate on Y axis (recommended for isometric view)")]
        [SerializeField] private bool lockToYAxis = true;
        
        [Header("Debug")]
        [Tooltip("Show snap indicators in Scene view")]
        [SerializeField] private bool showSnapIndicators = true;
        
        [Tooltip("Color of snap indicators")]
        [SerializeField] private Color snapIndicatorColor = Color.yellow;
        
        [Tooltip("Log rotation events")]
        [SerializeField] private bool debugMode = false;
        
        // State
        private bool isSnapping = false;
        private Quaternion targetSnapRotation;
        private Coroutine snapCoroutine;
        
        public enum SnapMode
        {
            Immediate,  // Instant snap
            Smooth,     // Smooth lerp
            Elastic     // Bounce effect
        }
        
        #region Unity Lifecycle
        
        private void Awake()
        {
            // Auto-find input handler if not assigned
            if (inputHandler == null)
            {
                inputHandler = GetComponent<InputHandler>();
                if (inputHandler == null)
                {
                    inputHandler = FindObjectOfType<InputHandler>();
                }
            }
            
            // Validate target transform
            if (targetTransform == null)
            {
                Debug.LogError("RotationController: Target Transform is not assigned!");
                enabled = false;
            }
        }
        
        private void OnEnable()
        {
            // Subscribe to input events
            if (inputHandler != null)
            {
                inputHandler.OnInputDrag += HandleDrag;
                inputHandler.OnInputEnd += HandleRelease;
            }
        }
        
        private void OnDisable()
        {
            // Unsubscribe from input events
            if (inputHandler != null)
            {
                inputHandler.OnInputDrag -= HandleDrag;
                inputHandler.OnInputEnd -= HandleRelease;
            }
        }
        
        #endregion
        
        #region Input Handling
        
        /// <summary>
        /// Handle drag input - apply free rotation
        /// </summary>
        private void HandleDrag(Vector2 delta, Vector2 position)
        {
            // Stop snapping if dragging starts
            if (isSnapping)
            {
                StopSnapping();
            }
            
            // Calculate rotation amount from horizontal drag
            float rotationAmount = delta.x * rotationSpeed;
            
            // Invert if needed
            if (invertRotation)
            {
                rotationAmount = -rotationAmount;
            }
            
            // Apply rotation
            if (lockToYAxis)
            {
                // Rotate only on Y axis (world space)
                targetTransform.Rotate(0, rotationAmount, 0, Space.World);
            }
            else
            {
                // Free rotation based on drag direction
                Vector3 rotationAxis = new Vector3(-delta.y, delta.x, 0);
                targetTransform.Rotate(rotationAxis, rotationAmount, Space.World);
            }
            
            if (debugMode && delta.magnitude > 0.1f)
            {
                Debug.Log($"Rotation Applied: {rotationAmount:F2}°");
            }
        }
        
        /// <summary>
        /// Handle release - snap to nearest angle
        /// </summary>
        private void HandleRelease(bool wasClick, Vector2 position)
        {
            // Only snap if dragging occurred (not a click)
            if (!wasClick && enableSnapping && !isSnapping)
            {
                StartSnapping();
            }
        }
        
        #endregion
        
        #region Snapping System
        
        /// <summary>
        /// Start snapping to nearest angle
        /// </summary>
        private void StartSnapping()
        {
            // Calculate nearest snap angle
            float currentY = targetTransform.eulerAngles.y;
            float targetY = GetNearestSnapAngle(currentY);
            
            targetSnapRotation = Quaternion.Euler(0, targetY, 0);
            isSnapping = true;
            
            if (debugMode)
            {
                Debug.Log($"Snapping from {currentY:F1}° to {targetY:F1}°");
            }
            
            // Start appropriate snap animation
            switch (snapMode)
            {
                case SnapMode.Immediate:
                    SnapImmediate();
                    break;
                    
                case SnapMode.Smooth:
                    snapCoroutine = StartCoroutine(SnapSmoothCoroutine());
                    break;
                    
                case SnapMode.Elastic:
                    snapCoroutine = StartCoroutine(SnapElasticCoroutine());
                    break;
            }
        }
        
        /// <summary>
        /// Stop current snapping animation
        /// </summary>
        private void StopSnapping()
        {
            if (snapCoroutine != null)
            {
                StopCoroutine(snapCoroutine);
                snapCoroutine = null;
            }
            isSnapping = false;
        }
        
        /// <summary>
        /// Calculate nearest snap angle from current angle
        /// </summary>
        private float GetNearestSnapAngle(float currentAngle)
        {
            // Normalize to 0-360 range
            currentAngle = NormalizeAngle(currentAngle);
            
            // Calculate how many snap increments we're at
            float snapIncrements = currentAngle / snapAngle;
            
            // Round to nearest increment
            float nearestIncrement = Mathf.Round(snapIncrements);
            
            // Calculate target angle
            float targetAngle = nearestIncrement * snapAngle;
            
            // Normalize again
            return NormalizeAngle(targetAngle);
        }
        
        /// <summary>
        /// Normalize angle to 0-360 range
        /// </summary>
        private float NormalizeAngle(float angle)
        {
            angle = angle % 360f;
            if (angle < 0) angle += 360f;
            return angle;
        }
        
        #endregion
        
        #region Snap Animations
        
        /// <summary>
        /// Immediate snap (no animation)
        /// </summary>
        private void SnapImmediate()
        {
            targetTransform.rotation = targetSnapRotation;
            isSnapping = false;
            
            if (debugMode)
            {
                Debug.Log("Snap Complete (Immediate)");
            }
        }
        
        /// <summary>
        /// Smooth snap animation using Slerp
        /// </summary>
        private IEnumerator SnapSmoothCoroutine()
        {
            while (Quaternion.Angle(targetTransform.rotation, targetSnapRotation) > 0.1f)
            {
                targetTransform.rotation = Quaternion.Slerp(
                    targetTransform.rotation,
                    targetSnapRotation,
                    snapSpeed * Time.deltaTime
                );
                
                yield return null;
            }
            
            // Ensure exact final rotation
            targetTransform.rotation = targetSnapRotation;
            isSnapping = false;
            
            if (debugMode)
            {
                Debug.Log("Snap Complete (Smooth)");
            }
        }
        
        /// <summary>
        /// Elastic snap animation with bounce effect
        /// </summary>
        private IEnumerator SnapElasticCoroutine()
        {
            Quaternion startRotation = targetTransform.rotation;
            float elapsed = 0f;
            float duration = 1f / snapSpeed;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                
                // Elastic ease out function
                float easedT = ElasticEaseOut(t);
                
                targetTransform.rotation = Quaternion.Slerp(startRotation, targetSnapRotation, easedT);
                
                yield return null;
            }
            
            // Ensure exact final rotation
            targetTransform.rotation = targetSnapRotation;
            isSnapping = false;
            
            if (debugMode)
            {
                Debug.Log("Snap Complete (Elastic)");
            }
        }
        
        /// <summary>
        /// Elastic ease out easing function
        /// </summary>
        private float ElasticEaseOut(float t)
        {
            if (t == 0 || t == 1) return t;
            
            float p = 0.3f;
            return Mathf.Pow(2f, -10f * t) * Mathf.Sin((t - p / 4f) * (2f * Mathf.PI) / p) + 1f;
        }
        
        #endregion
        
        #region Public API
        
        /// <summary>
        /// Get target transform being rotated
        /// </summary>
        public Transform GetTargetTransform()
        {
            return targetTransform;
        }
        
        /// <summary>
        /// Check if currently snapping
        /// </summary>
        public bool IsSnapping()
        {
            return isSnapping;
        }
        
        /// <summary>
        /// Get current snap angle setting
        /// </summary>
        public float GetSnapAngle()
        {
            return snapAngle;
        }
        
        /// <summary>
        /// Set snap angle at runtime
        /// </summary>
        public void SetSnapAngle(float angle)
        {
            snapAngle = Mathf.Clamp(angle, 1f, 180f);
        }
        
        #endregion
        
        #region Debug Visualization
        
        private void OnDrawGizmos()
        {
            if (!showSnapIndicators || targetTransform == null) return;
            
            // Draw snap angle indicators
            Vector3 center = targetTransform.position;
            float radius = 3f;
            
            int snapCount = Mathf.RoundToInt(360f / snapAngle);
            
            for (int i = 0; i < snapCount; i++)
            {
                float angle = i * snapAngle;
                Vector3 direction = Quaternion.Euler(0, angle, 0) * Vector3.forward;
                Vector3 point = center + direction * radius;
                
                Gizmos.color = snapIndicatorColor;
                Gizmos.DrawLine(center, point);
                Gizmos.DrawWireSphere(point, 0.15f);
            }
            
            // Draw current rotation direction
            Gizmos.color = Color.cyan;
            Vector3 currentDir = targetTransform.forward;
            Gizmos.DrawLine(center, center + currentDir * radius * 1.2f);
            
            // Draw snap target if snapping
            if (isSnapping)
            {
                Gizmos.color = Color.green;
                Vector3 targetDir = targetSnapRotation * Vector3.forward;
                Gizmos.DrawLine(center, center + targetDir * radius * 1.5f);
            }
        }
        
        #endregion
        
        #region Context Menu (Editor Testing)
        
        [ContextMenu("Snap to 0°")]
        private void SnapTo0()
        {
            targetTransform.rotation = Quaternion.Euler(0, 0, 0);
        }
        
        [ContextMenu("Snap to 90°")]
        private void SnapTo90()
        {
            targetTransform.rotation = Quaternion.Euler(0, 90, 0);
        }
        
        [ContextMenu("Test Snap to Nearest")]
        private void TestSnap()
        {
            StartSnapping();
        }
        
        #endregion
    }
}
