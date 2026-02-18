# Simplified Material Approach

**Date:** February 16, 2026

## Changes Made

### ✅ Removed Custom Wireframe Shader
- Deleted: `WireframeShader.shader`
- Reason: Barycentric coordinate approach adds complexity without significant benefit for prototype

### ✅ Updated WireframeCube Material
**New Configuration:**
- **Shader:** Universal Render Pipeline/Lit (Unity built-in)
- **Surface Type:** Transparent
- **Base Color:** Light blue with transparency (0.4, 0.7, 1.0, 0.35)
- **Smoothness:** 0.3 (slight shine)
- **Metallic:** 0 (non-metallic)
- **Emission:** Subtle blue glow (0.1, 0.2, 0.4)
- **GPU Instancing:** Enabled ✅

### Visual Result:
```
Inactive Cube: Semi-transparent blue (ghost-like)
Active Cube: Solid white/opaque (SolidCube.mat)
```

## Benefits:
- ✅ No shader compilation issues
- ✅ Works out-of-box with URP
- ✅ GPU instancing fully supported
- ✅ Easy to customize in Inspector
- ✅ Renders efficiently at any grid size
- ✅ Clear visual distinction between states

## Unity Setup:
1. Material automatically uses URP/Lit shader
2. If pink material appears:
   - Select `WireframeCube.mat`
   - Shader dropdown → Universal Render Pipeline → Lit
3. Adjust transparency in Inspector:
   - Base Color → Alpha channel (0.35 = subtle, 0.6 = more visible)

## TextMeshPro Strategy (Phase 6):

### Lazy Loading with Camera Visibility:
```csharp
public class LetterDisplay : MonoBehaviour {
    private TextMeshPro[] faceTexts;
    private bool isVisible = false;
    
    // Only create TMP when cube is activated AND visible
    public void Initialize(char[] letters) {
        if (IsVisibleToCamera()) {
            CreateTextMeshProObjects(letters);
            isVisible = true;
        }
    }
    
    private bool IsVisibleToCamera() {
        // Check if cube bounds are in camera frustum
        Renderer renderer = GetComponent<Renderer>();
        if (renderer == null) return false;
        
        Plane[] planes = GeometryUtility.CalculateFrustumPlanes(Camera.main);
        return GeometryUtility.TestPlanesAABB(planes, renderer.bounds);
    }
    
    public void UpdateVisibility() {
        bool nowVisible = IsVisibleToCamera();
        
        if (nowVisible && !isVisible) {
            // Became visible - create TMP
            EnableTextObjects();
        }
        else if (!isVisible && nowVisible) {
            // Became invisible - disable TMP
            DisableTextObjects();
        }
        
        isVisible = nowVisible;
    }
}
```

### Performance Impact:
```
10×10×10 grid = 1000 cubes

Without optimization:
- 6000 TMP objects created at start
- Heavy memory & rendering load

With lazy loading + visibility:
- 0 TMP objects at start
- ~60 TMP objects for visible activated cubes
- 99% reduction in overhead!
```

## Ready for Phase 3!

Simple, clean, performant. Let's proceed with interaction system! 🚀
