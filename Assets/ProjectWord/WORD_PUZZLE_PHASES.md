# 3D Word Puzzle Prototype - Development Phases

**Project:** Master Cube Word Puzzle  
**Unity Version:** 2022+ (URP)  
**Date:** February 14, 2026

---

## 📋 Overview

Building a 3D word puzzle game where players interact with a configurable Master Cube made of Word Cubes. Each cube can be activated to reveal letters on its faces.

**Core Mechanic:** Click cubes → Reveal letters → Rotate view → Form words

---

## 🎯 Phase 0: Project Setup & Scene Foundation

**Goal:** Establish Unity project structure and scene basics

### Tasks:
1. ✅ **Scene Setup**
   - Create new scene: `Scenes/WordPuzzlePrototype.unity`
   - Set rendering pipeline to URP
   - Configure lighting for isometric view

2. ✅ **Folder Structure**
   ```
   Assets/ProjectWord/
   ├── Scripts/
   │   ├── Core/
   │   │   ├── MasterCubeGenerator.cs
   │   │   ├── WordCube.cs
   │   │   └── CubeData.cs
   │   ├── Controllers/
   │   │   ├── RotationController.cs
   │   │   └── CubeInteractionController.cs
   │   ├── UI/
   │   │   └── UIRotationControls.cs
   │   └── Managers/
   │       └── GameManager.cs
   ├── Materials/
   │   ├── WireframeCube.mat
   │   ├── SolidCube.mat
   │   └── LetterMaterial.mat
   ├── Prefabs/
   │   └── WordCube.prefab
   ├── Shaders/
   │   └── WireframeShader.shader
   └── Data/
       └── CubeGridConfig.asset
   ```

3. ✅ **Materials Creation**
   - **WireframeCube.mat:** Transparent/wireframe shader (inactive state)
   - **SolidCube.mat:** Opaque material (active state)
   - **LetterMaterial.mat:** For text rendering (Phase 6)

4. ✅ **Camera Setup**
   - Create Camera GameObject: `IsometricCamera`
   - Position: `(10, 15, -10)` (adjust based on grid size)
   - Rotation: `(35, -45, 0)` (isometric angle)
   - Projection: Perspective
   - Field of View: 60
   - Clear Flags: Skybox or Solid Color
   - Add tag: "MainCamera"

5. ✅ **Lighting**
   - Directional Light: Simulate sun at isometric angle
   - Ambient lighting: Moderate for visibility
   - Post-processing: Minimal (add bloom/color grading if needed)

### Deliverables:
- Clean scene hierarchy
- Folder structure ready
- Camera positioned correctly
- Basic materials created

**Estimated Time:** 30 minutes

---

## 🎯 Phase 1: Word Cube Foundation

**Goal:** Create individual Word Cube with data structure and basic rendering

### Tasks:

1. ✅ **Create CubeData.cs** (Data structure)
   ```csharp
   using UnityEngine;
   
   [System.Serializable]
   public class CubeData {
       public Vector3Int gridPosition;
       public char[] faceLetters = new char[6]; // Order: Front, Back, Left, Right, Top, Bottom
       public bool isActive;
       
       public CubeData(Vector3Int position) {
           gridPosition = position;
           isActive = false;
           // Initialize with empty letters
           for (int i = 0; i < 6; i++) {
               faceLetters[i] = ' ';
           }
       }
       
       public void SetLetter(CubeFace face, char letter) {
           faceLetters[(int)face] = letter;
       }
       
       public char GetLetter(CubeFace face) {
           return faceLetters[(int)face];
       }
   }
   
   public enum CubeFace {
       Front = 0,   // Forward (Z+)
       Back = 1,    // Back (Z-)
       Left = 2,    // Left (X-)
       Right = 3,   // Right (X+)
       Top = 4,     // Up (Y+)
       Bottom = 5   // Down (Y-)
   }
   ```

2. ✅ **Create WordCube.cs** (Component)
   ```csharp
   using UnityEngine;
   
   [RequireComponent(typeof(BoxCollider))]
   [RequireComponent(typeof(MeshRenderer))]
   [RequireComponent(typeof(MeshFilter))]
   public class WordCube : MonoBehaviour {
       [Header("Data")]
       public CubeData data;
       
       [Header("References")]
       [SerializeField] private MeshRenderer meshRenderer;
       [SerializeField] private BoxCollider boxCollider;
       
       [Header("Materials")]
       [SerializeField] private Material wireframeMaterial;
       [SerializeField] private Material solidMaterial;
       
       [Header("Debug")]
       [SerializeField] private bool showGizmos = true;
       
       private void Awake() {
           // Cache components
           if (meshRenderer == null) meshRenderer = GetComponent<MeshRenderer>();
           if (boxCollider == null) boxCollider = GetComponent<BoxCollider>();
       }
       
       public void Initialize(Vector3Int gridPos, float size) {
           data = new CubeData(gridPos);
           
           // Set collider size
           boxCollider.size = Vector3.one * size;
           
           // Start in wireframe state
           SetWireframeState();
       }
       
       public void Activate() {
           if (data.isActive) return;
           
           data.isActive = true;
           SetSolidState();
           
           // TODO: Show letters (Phase 6)
       }
       
       private void SetWireframeState() {
           meshRenderer.material = wireframeMaterial;
       }
       
       private void SetSolidState() {
           meshRenderer.material = solidMaterial;
       }
       
       private void OnDrawGizmos() {
           if (!showGizmos || data == null) return;
           
           // Draw grid position text
           Gizmos.color = data.isActive ? Color.green : Color.gray;
           Gizmos.DrawWireCube(transform.position, Vector3.one * 0.9f);
       }
   }
   ```

3. ✅ **Create WordCube Prefab**
   - Create empty GameObject: "WordCube"
   - Add components:
     - MeshFilter (assign Unity's default Cube mesh)
     - MeshRenderer
     - BoxCollider
     - WordCube.cs script
   - Set layer: "WordCube" (create new layer)
   - Save as prefab: `Prefabs/WordCube.prefab`

### Deliverables:
- CubeData.cs with 6-face letter storage
- WordCube.cs with activation logic
- WordCube.prefab ready for instantiation

**Estimated Time:** 45 minutes

---

## 🎯 Phase 2: Master Cube Generator

**Goal:** Generate configurable grid of Word Cubes

### Tasks:

1. ✅ **Create MasterCubeGenerator.cs**
   ```csharp
   using UnityEngine;
   using System.Collections.Generic;
   
   public class MasterCubeGenerator : MonoBehaviour {
       [Header("Grid Configuration")]
       [Tooltip("Number of cubes along X axis")]
       public int sizeX = 5;
       
       [Tooltip("Number of cubes along Y axis")]
       public int sizeY = 5;
       
       [Tooltip("Number of cubes along Z axis")]
       public int sizeZ = 5;
       
       [Tooltip("Size of each individual cube")]
       public float cubeSize = 1f;
       
       [Tooltip("Spacing between cubes (0 = touching)")]
       public float spacing = 0.1f;
       
       [Header("References")]
       [SerializeField] private GameObject wordCubePrefab;
       [SerializeField] private Transform masterCubeParent;
       
       [Header("Materials")]
       [SerializeField] private Material wireframeMaterial;
       [SerializeField] private Material solidMaterial;
       
       [Header("Debug")]
       [SerializeField] private bool autoGenerate = false;
       
       // Store all cubes for easy access
       private WordCube[,,] cubeGrid;
       private List<WordCube> allCubes = new List<WordCube>();
       
       private void Start() {
           if (autoGenerate) {
               GenerateGrid();
           }
       }
       
       [ContextMenu("Generate Grid")]
       public void GenerateGrid() {
           ClearGrid();
           CreateMasterCubeParent();
           GenerateCubes();
           CenterGrid();
       }
       
       [ContextMenu("Clear Grid")]
       public void ClearGrid() {
           allCubes.Clear();
           
           if (masterCubeParent != null) {
               // Destroy all children
               for (int i = masterCubeParent.childCount - 1; i >= 0; i--) {
                   if (Application.isPlaying) {
                       Destroy(masterCubeParent.GetChild(i).gameObject);
                   } else {
                       DestroyImmediate(masterCubeParent.GetChild(i).gameObject);
                   }
               }
           }
       }
       
       private void CreateMasterCubeParent() {
           if (masterCubeParent == null) {
               GameObject parent = new GameObject("MasterCube");
               parent.transform.SetParent(transform);
               parent.transform.localPosition = Vector3.zero;
               parent.transform.localRotation = Quaternion.identity;
               masterCubeParent = parent.transform;
           }
       }
       
       private void GenerateCubes() {
           cubeGrid = new WordCube[sizeX, sizeY, sizeZ];
           float totalSpacing = cubeSize + spacing;
           
           for (int x = 0; x < sizeX; x++) {
               for (int y = 0; y < sizeY; y++) {
                   for (int z = 0; z < sizeZ; z++) {
                       Vector3 position = new Vector3(
                           x * totalSpacing,
                           y * totalSpacing,
                           z * totalSpacing
                       );
                       
                       WordCube cube = CreateCube(position, new Vector3Int(x, y, z));
                       cubeGrid[x, y, z] = cube;
                       allCubes.Add(cube);
                   }
               }
           }
           
           Debug.Log($"Generated {allCubes.Count} cubes ({sizeX}×{sizeY}×{sizeZ})");
       }
       
       private WordCube CreateCube(Vector3 localPosition, Vector3Int gridPos) {
           GameObject cubeObj = Instantiate(wordCubePrefab, masterCubeParent);
           cubeObj.name = $"Cube_{gridPos.x}_{gridPos.y}_{gridPos.z}";
           cubeObj.transform.localPosition = localPosition;
           cubeObj.transform.localScale = Vector3.one * cubeSize;
           
           WordCube cube = cubeObj.GetComponent<WordCube>();
           cube.Initialize(gridPos, cubeSize);
           
           return cube;
       }
       
       private void CenterGrid() {
           // Center the grid so it rotates around its center point
           float totalSpacing = cubeSize + spacing;
           Vector3 offset = new Vector3(
               (sizeX - 1) * totalSpacing * 0.5f,
               (sizeY - 1) * totalSpacing * 0.5f,
               (sizeZ - 1) * totalSpacing * 0.5f
           );
           
           masterCubeParent.localPosition = -offset;
       }
       
       public WordCube GetCube(Vector3Int gridPos) {
           if (gridPos.x < 0 || gridPos.x >= sizeX ||
               gridPos.y < 0 || gridPos.y >= sizeY ||
               gridPos.z < 0 || gridPos.z >= sizeZ) {
               return null;
           }
           
           return cubeGrid[gridPos.x, gridPos.y, gridPos.z];
       }
       
       public List<WordCube> GetAllCubes() {
           return allCubes;
       }
       
       public Transform GetMasterCubeParent() {
           return masterCubeParent;
       }
   }
   ```

2. ✅ **Scene Setup**
   - Create empty GameObject: "MasterCubeGenerator"
   - Add MasterCubeGenerator.cs component
   - Assign WordCube prefab
   - Set initial values (e.g., 5×5×5 for testing)
   - Right-click component → "Generate Grid"

3. ✅ **Test Grid Generation**
   - Generate small grid (3×3×3)
   - Verify cubes are positioned correctly
   - Verify all cubes are parented under MasterCube
   - Test Clear Grid function

### Deliverables:
- Fully functional grid generator
- Configurable dimensions via Inspector
- Proper parent hierarchy
- Centered grid for rotation

**Estimated Time:** 1 hour

---

## 🎯 Phase 3: Cube Interaction System

**Goal:** Implement click detection and cube activation

### Tasks:

1. ✅ **Create CubeInteractionController.cs**
   ```csharp
   using UnityEngine;
   
   public class CubeInteractionController : MonoBehaviour {
       [Header("Raycast Settings")]
       [SerializeField] private Camera mainCamera;
       [SerializeField] private LayerMask cubeLayerMask;
       [SerializeField] private float maxRaycastDistance = 100f;
       
       [Header("Debug")]
       [SerializeField] private bool showDebugRay = true;
       
       private void Awake() {
           if (mainCamera == null) {
               mainCamera = Camera.main;
           }
       }
       
       private void Update() {
           HandleCubeClick();
       }
       
       private void HandleCubeClick() {
           // Check for mouse click or touch
           if (Input.GetMouseButtonDown(0)) {
               RaycastForCube(Input.mousePosition);
           }
       }
       
       private void RaycastForCube(Vector3 screenPosition) {
           Ray ray = mainCamera.ScreenPointToRay(screenPosition);
           
           if (showDebugRay) {
               Debug.DrawRay(ray.origin, ray.direction * maxRaycastDistance, Color.red, 1f);
           }
           
           if (Physics.Raycast(ray, out RaycastHit hit, maxRaycastDistance, cubeLayerMask)) {
               WordCube cube = hit.collider.GetComponent<WordCube>();
               
               if (cube != null) {
                   OnCubeClicked(cube);
               }
           }
       }
       
       private void OnCubeClicked(WordCube cube) {
           if (cube.data.isActive) {
               Debug.Log($"Cube {cube.data.gridPosition} is already active");
               return;
           }
           
           Debug.Log($"Activating cube at {cube.data.gridPosition}");
           cube.Activate();
       }
   }
   ```

2. ✅ **Setup Interaction in Scene**
   - Create empty GameObject: "InteractionController"
   - Add CubeInteractionController.cs
   - Assign Main Camera reference
   - Set Layer Mask to "WordCube" layer
   - Verify WordCube prefab has "WordCube" layer assigned

3. ✅ **Update WordCube Layer**
   - Select WordCube prefab
   - Set Layer: "WordCube" (create if doesn't exist)
   - Apply to prefab

4. ✅ **Test Interaction**
   - Play scene
   - Click on cubes
   - Verify wireframe → solid transition
   - Check console logs for feedback

### Deliverables:
- Working click detection system
- Cube activation on click
- Visual feedback (wireframe → solid)
- Layer-based filtering

**Estimated Time:** 45 minutes

---

## 🎯 Phase 4: Master Cube Rotation System

**Goal:** Implement smooth rotation controls for the entire Master Cube

### Tasks:

1. ✅ **Create RotationController.cs**
   ```csharp
   using UnityEngine;
   using System.Collections;
   
   public class RotationController : MonoBehaviour {
       [Header("Rotation Settings")]
       [SerializeField] private Transform targetToRotate;
       [SerializeField] private float rotationSpeed = 2f;
       [SerializeField] private float rotationAngle = 90f;
       
       [Header("State")]
       [SerializeField] private bool isRotating = false;
       
       private float currentRotation = 0f;
       
       public bool IsRotating => isRotating;
       
       private void Awake() {
           if (targetToRotate == null) {
               Debug.LogError("RotationController: targetToRotate is not assigned!");
           }
       }
       
       public void RotateLeft() {
           if (isRotating) return;
           StartCoroutine(RotateRoutine(-rotationAngle));
       }
       
       public void RotateRight() {
           if (isRotating) return;
           StartCoroutine(RotateRoutine(rotationAngle));
       }
       
       private IEnumerator RotateRoutine(float angle) {
           isRotating = true;
           
           float targetRotation = currentRotation + angle;
           float elapsed = 0f;
           float duration = Mathf.Abs(angle) / (rotationSpeed * 90f); // Normalize based on 90° rotation
           
           Quaternion startRotation = targetToRotate.localRotation;
           Quaternion endRotation = Quaternion.Euler(0, targetRotation, 0);
           
           while (elapsed < duration) {
               elapsed += Time.deltaTime;
               float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
               
               targetToRotate.localRotation = Quaternion.Lerp(startRotation, endRotation, t);
               
               yield return null;
           }
           
           // Ensure final rotation is exact
           targetToRotate.localRotation = endRotation;
           currentRotation = targetRotation;
           
           // Normalize rotation to 0-360 range
           currentRotation = Mathf.Repeat(currentRotation, 360f);
           
           isRotating = false;
       }
       
       [ContextMenu("Test Rotate Left")]
       private void TestRotateLeft() {
           RotateLeft();
       }
       
       [ContextMenu("Test Rotate Right")]
       private void TestRotateRight() {
           RotateRight();
       }
   }
   ```

2. ✅ **Create UIRotationControls.cs**
   ```csharp
   using UnityEngine;
   using UnityEngine.UI;
   
   public class UIRotationControls : MonoBehaviour {
       [Header("References")]
       [SerializeField] private RotationController rotationController;
       [SerializeField] private Button leftButton;
       [SerializeField] private Button rightButton;
       
       private void Awake() {
           if (rotationController == null) {
               rotationController = FindObjectOfType<RotationController>();
           }
           
           // Hook up button events
           if (leftButton != null) {
               leftButton.onClick.AddListener(OnLeftButtonClicked);
           }
           
           if (rightButton != null) {
               rightButton.onClick.AddListener(OnRightButtonClicked);
           }
       }
       
       private void Update() {
           // Disable buttons during rotation
           bool isRotating = rotationController != null && rotationController.IsRotating;
           
           if (leftButton != null) {
               leftButton.interactable = !isRotating;
           }
           
           if (rightButton != null) {
               rightButton.interactable = !isRotating;
           }
       }
       
       private void OnLeftButtonClicked() {
           rotationController?.RotateLeft();
       }
       
       private void OnRightButtonClicked() {
           rotationController?.RotateRight();
       }
       
       private void OnDestroy() {
           // Clean up listeners
           if (leftButton != null) {
               leftButton.onClick.RemoveListener(OnLeftButtonClicked);
           }
           
           if (rightButton != null) {
               rightButton.onClick.RemoveListener(OnRightButtonClicked);
           }
       }
   }
   ```

3. ✅ **Setup UI Canvas**
   - Create UI Canvas (Screen Space - Overlay)
   - Add two buttons:
     - "LeftRotateButton" (position: bottom-left)
     - "RightRotateButton" (position: bottom-right)
   - Add text labels: "← Rotate" and "Rotate →"
   - Style buttons (size, color, font)

4. ✅ **Setup Rotation in Scene**
   - Create empty GameObject: "RotationController"
   - Add RotationController.cs
   - Assign Target To Rotate: MasterCube parent from MasterCubeGenerator
   - Set rotation speed (e.g., 2.0)
   
5. ✅ **Connect UI to Controller**
   - Select Canvas
   - Add UIRotationControls.cs component
   - Assign RotationController reference
   - Assign Left/Right button references

6. ✅ **Test Rotation**
   - Play scene
   - Click left/right buttons
   - Verify smooth 90° rotation
   - Verify buttons disabled during rotation
   - Test multiple rotations

### Deliverables:
- Smooth rotation system (coroutine-based)
- UI buttons with proper feedback
- Button state management (disable during rotation)
- 90° step rotation with easing

**Estimated Time:** 1 hour

---

## 🎯 Phase 5: Wireframe Shader & Visual Polish

**Goal:** Implement proper wireframe rendering for inactive cubes

### Tasks:

1. ✅ **Create WireframeShader.shader** (URP)
   ```glsl
   Shader "Custom/WireframeShader" {
       Properties {
           _Color ("Wireframe Color", Color) = (0.5, 0.5, 0.5, 1)
           _LineWidth ("Line Width", Range(0, 0.1)) = 0.05
       }
       
       SubShader {
           Tags { 
               "RenderType"="Transparent" 
               "Queue"="Transparent"
               "RenderPipeline"="UniversalRenderPipeline"
           }
           
           Pass {
               Name "Wireframe"
               
               Blend SrcAlpha OneMinusSrcAlpha
               ZWrite On
               Cull Back
               
               HLSLPROGRAM
               #pragma vertex vert
               #pragma fragment frag
               #pragma target 3.0
               
               #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
               
               struct Attributes {
                   float4 positionOS : POSITION;
                   float3 normalOS : NORMAL;
                   float2 uv : TEXCOORD0;
               };
               
               struct Varyings {
                   float4 positionHCS : SV_POSITION;
                   float3 barycentric : TEXCOORD0;
               };
               
               CBUFFER_START(UnityPerMaterial)
                   float4 _Color;
                   float _LineWidth;
               CBUFFER_END
               
               Varyings vert(Attributes IN, uint vid : SV_VertexID) {
                   Varyings OUT;
                   
                   OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                   
                   // Generate barycentric coordinates
                   uint idx = vid % 3;
                   OUT.barycentric = float3(idx == 0, idx == 1, idx == 2);
                   
                   return OUT;
               }
               
               half4 frag(Varyings IN) : SV_Target {
                   // Calculate wireframe effect
                   float3 deltas = fwidth(IN.barycentric);
                   float3 smoothing = deltas * _LineWidth;
                   float3 thickness = smoothstep(float3(0.0, 0.0, 0.0), smoothing, IN.barycentric);
                   float minThickness = min(thickness.x, min(thickness.y, thickness.z));
                   
                   // Create wireframe pattern
                   float wireframe = 1.0 - minThickness;
                   
                   half4 color = _Color;
                   color.a *= wireframe;
                   
                   return color;
               }
               ENDHLSL
           }
       }
   }
   ```

2. ✅ **Alternative: Simple Transparent Material** (If shader is too complex)
   - Create material: `WireframeCube.mat`
   - Shader: URP/Lit or Universal Render Pipeline/Lit
   - Rendering Mode: Transparent
   - Base Color: Light gray with low alpha (0.3)
   - Smoothness: 0.5
   - Emission: Slight blue tint for glow effect

3. ✅ **Create Solid Material**
   - Create material: `SolidCube.mat`
   - Shader: URP/Lit
   - Base Color: White or vibrant color
   - Smoothness: 0.7
   - Metallic: 0.2

4. ✅ **Apply Materials to Prefab**
   - Open WordCube prefab
   - Assign WireframeCube.mat to MeshRenderer
   - Update WordCube.cs to reference both materials
   - Test material swap on activation

### Deliverables:
- Wireframe shader (or transparent material fallback)
- Solid material for active cubes
- Visual distinction between states
- URP-compatible rendering

**Estimated Time:** 45 minutes (shader) or 20 minutes (material fallback)

---

## 🎯 Phase 6: Letter Display System (Bonus)

**Goal:** Add letter display on cube faces using TextMeshPro

### Tasks:

1. ✅ **Install TextMeshPro**
   - Window → TextMeshPro → Import TMP Essential Resources
   - Wait for import to complete

2. ✅ **Create LetterDisplay.cs**
   ```csharp
   using UnityEngine;
   using TMPro;
   
   public class LetterDisplay : MonoBehaviour {
       [Header("Letter Configuration")]
       [SerializeField] private TMP_Text[] faceTexts = new TMP_Text[6];
       
       [Header("Visibility")]
       [SerializeField] private bool lettersVisible = false;
       
       public void SetLetter(CubeFace face, char letter) {
           int index = (int)face;
           if (faceTexts[index] != null) {
               faceTexts[index].text = letter.ToString();
           }
       }
       
       public void SetAllLetters(char[] letters) {
           for (int i = 0; i < 6 && i < letters.Length; i++) {
               if (faceTexts[i] != null) {
                   faceTexts[i].text = letters[i].ToString();
               }
           }
       }
       
       public void ShowLetters() {
           lettersVisible = true;
           foreach (var text in faceTexts) {
               if (text != null) {
                   text.gameObject.SetActive(true);
               }
           }
       }
       
       public void HideLetters() {
           lettersVisible = false;
           foreach (var text in faceTexts) {
               if (text != null) {
                   text.gameObject.SetActive(false);
               }
           }
       }
   }
   ```

3. ✅ **Add TMP_Text to Cube Faces**
   - Open WordCube prefab
   - For each face (6 total):
     - Create child GameObject: "LetterFront", "LetterBack", etc.
     - Add TextMeshPro - Text (UI) component
     - Set Rect Transform:
       - Front: Position (0, 0, 0.51), Rotation (0, 0, 0)
       - Back: Position (0, 0, -0.51), Rotation (0, 180, 0)
       - Left: Position (-0.51, 0, 0), Rotation (0, -90, 0)
       - Right: Position (0.51, 0, 0), Rotation (0, 90, 0)
       - Top: Position (0, 0.51, 0), Rotation (90, 0, 0)
       - Bottom: Position (0, -0.51, 0), Rotation (-90, 0, 0)
     - Set Font Size: 0.5 (adjust for visibility)
     - Set Alignment: Center & Middle
     - Set Default Text: "A"
     - Initially disable GameObject

4. ✅ **Update WordCube.cs**
   ```csharp
   // Add to WordCube class
   [Header("Letter Display")]
   [SerializeField] private LetterDisplay letterDisplay;
   
   public void Activate() {
       if (data.isActive) return;
       
       data.isActive = true;
       SetSolidState();
       
       // Show letters when activated
       if (letterDisplay != null) {
           letterDisplay.SetAllLetters(data.faceLetters);
           letterDisplay.ShowLetters();
       }
   }
   
   public void SetFaceLetter(CubeFace face, char letter) {
       data.SetLetter(face, letter);
       
       if (letterDisplay != null && data.isActive) {
           letterDisplay.SetLetter(face, letter);
       }
   }
   ```

5. ✅ **Test Letter Display**
   - Generate grid
   - Manually set some letters in Inspector or via script
   - Click cubes
   - Verify letters appear on all 6 faces

### Deliverables:
- TextMeshPro integration
- 6 letters per cube (one per face)
- Letters visible only when cube activated
- Proper face orientation

**Estimated Time:** 1.5 hours

---

## 🎯 Phase 7: Performance Optimization

**Goal:** Optimize for large grids (10×10×10 = 1000 cubes, 20×20×20 = 8000 cubes)

### Performance Strategies:

#### 1. **Object Pooling**
   ```csharp
   // Add to MasterCubeGenerator.cs
   [Header("Performance")]
   [SerializeField] private bool useObjectPooling = true;
   private Queue<GameObject> cubePool = new Queue<GameObject>();
   
   private GameObject GetPooledCube() {
       if (cubePool.Count > 0) {
           return cubePool.Dequeue();
       }
       return Instantiate(wordCubePrefab);
   }
   
   private void ReturnToPool(GameObject cube) {
       cube.SetActive(false);
       cubePool.Enqueue(cube);
   }
   ```

#### 2. **LOD (Level of Detail)**
   - For distant cubes: Reduce mesh complexity
   - For very far cubes: Disable mesh renderer entirely
   - Implement distance-based culling

#### 3. **GPU Instancing**
   ```csharp
   // Enable GPU Instancing on materials
   // In material shader: #pragma multi_compile_instancing
   // Reduces draw calls significantly
   ```

#### 4. **Occlusion Culling**
   - Window → Rendering → Occlusion Culling
   - Bake occlusion data
   - Unity automatically hides cubes not visible to camera

#### 5. **Static Batching**
   ```csharp
   // Mark inactive cubes as static
   void OptimizeCube(GameObject cubeObj, bool isActive) {
       if (!isActive) {
           cubeObj.isStatic = true; // Enable static batching
       } else {
           cubeObj.isStatic = false;
       }
   }
   ```

#### 6. **Mesh Combining**
   ```csharp
   // Combine inactive cubes into single mesh
   public class MeshCombiner : MonoBehaviour {
       public void CombineInactiveCubes(List<WordCube> cubes) {
           List<CombineInstance> combines = new List<CombineInstance>();
           
           foreach (var cube in cubes) {
               if (!cube.data.isActive) {
                   MeshFilter mf = cube.GetComponent<MeshFilter>();
                   if (mf != null) {
                       CombineInstance ci = new CombineInstance();
                       ci.mesh = mf.sharedMesh;
                       ci.transform = mf.transform.localToWorldMatrix;
                       combines.Add(ci);
                   }
                   
                   // Disable original
                   cube.gameObject.SetActive(false);
               }
           }
           
           Mesh combinedMesh = new Mesh();
           combinedMesh.CombineMeshes(combines.ToArray(), true, true);
           
           // Create combined object
           GameObject combined = new GameObject("CombinedInactiveCubes");
           MeshFilter cmf = combined.AddComponent<MeshFilter>();
           MeshRenderer cmr = combined.AddComponent<MeshRenderer>();
           cmf.mesh = combinedMesh;
           // Assign wireframe material
       }
   }
   ```

#### 7. **Lazy Letter Rendering**
   ```csharp
   // Only create TMP_Text when cube is activated
   // Instead of pre-creating 6 TMP objects per cube (6000 for 1000 cubes)
   public void CreateLettersOnDemand() {
       if (letterDisplay == null) {
           letterDisplay = gameObject.AddComponent<LetterDisplay>();
           letterDisplay.Initialize(); // Create TMP objects here
       }
   }
   ```

#### 8. **Frustum Culling Enhancement**
   ```csharp
   // Manually disable cubes outside camera view
   void Update() {
       Plane[] planes = GeometryUtility.CalculateFrustumPlanes(Camera.main);
       
       foreach (var cube in allCubes) {
           bool isVisible = GeometryUtility.TestPlanesAABB(planes, cube.GetComponent<Collider>().bounds);
           cube.GetComponent<MeshRenderer>().enabled = isVisible;
       }
   }
   ```

### Optimization Checklist:

- [ ] Enable GPU Instancing on all materials
- [ ] Use single material for all inactive cubes (batching)
- [ ] Implement object pooling for frequent activation/deactivation
- [ ] Bake occlusion culling data
- [ ] Combine inactive cube meshes (10×10×10+)
- [ ] Lazy-load letter TMP components
- [ ] Reduce collider complexity (use simplified box colliders)
- [ ] Disable shadows on inactive cubes
- [ ] Use Quality Settings to scale for mobile

### Performance Targets:

| Grid Size | Target FPS | Draw Calls | Notes |
|-----------|------------|------------|-------|
| 5×5×5 | 60+ | < 10 | No optimization needed |
| 10×10×10 | 60+ | < 20 | Enable GPU instancing |
| 15×15×15 | 45+ | < 30 | Add mesh combining |
| 20×20×20 | 30+ | < 50 | Full optimization stack |

**Estimated Time:** 2-3 hours (iterative optimization)

---

## 🎯 Phase 8: Advanced Features (Future)

### 1. **Face Orientation Detection**
```csharp
public class FaceVisibilityDetector : MonoBehaviour {
    public CubeFace GetVisibleFaces(Transform cubeTransform, Camera camera) {
        Vector3 toCam = (camera.transform.position - cubeTransform.position).normalized;
        
        // Check each face normal against camera direction
        // Return list of visible faces
    }
}
```

### 2. **Word Validation System**
```csharp
public class WordValidator : MonoBehaviour {
    private HashSet<string> dictionary;
    
    public bool IsValidWord(string word) {
        return dictionary.Contains(word.ToLower());
    }
    
    public List<string> FindWords(List<WordCube> activeCubes) {
        // Scan for word patterns in visible faces
    }
}
```

### 3. **Dynamic Camera Movement**
```csharp
// Add camera orbit for better viewing angles
public class CameraOrbitController : MonoBehaviour {
    public void OrbitAroundTarget(float angle) {
        // Smooth camera orbit
    }
}
```

### 4. **Procedural Letter Assignment**
```csharp
public class LetterAssigner : MonoBehaviour {
    public void AssignRandomLetters(WordCube cube) {
        for (int i = 0; i < 6; i++) {
            char letter = (char)Random.Range('A', 'Z' + 1);
            cube.data.SetLetter((CubeFace)i, letter);
        }
    }
    
    public void AssignWordToCubes(string word, List<WordCube> cubes) {
        // Distribute word letters across cube faces
    }
}
```

### 5. **Save/Load System**
```csharp
[System.Serializable]
public class GridSaveData {
    public int sizeX, sizeY, sizeZ;
    public List<CubeData> cubes;
}

public class SaveLoadManager : MonoBehaviour {
    public void SaveGrid(string filename) {
        // Serialize grid to JSON
    }
    
    public void LoadGrid(string filename) {
        // Deserialize and rebuild grid
    }
}
```

---

## 📊 Complete Development Timeline

| Phase | Duration | Dependencies |
|-------|----------|--------------|
| Phase 0: Setup | 30 min | None |
| Phase 1: Word Cube | 45 min | Phase 0 |
| Phase 2: Generator | 1 hour | Phase 1 |
| Phase 3: Interaction | 45 min | Phase 2 |
| Phase 4: Rotation | 1 hour | Phase 2 |
| Phase 5: Visuals | 45 min | Phase 1 |
| Phase 6: Letters | 1.5 hours | Phase 3, 5 |
| Phase 7: Optimization | 2-3 hours | All previous |
| Phase 8: Advanced | Variable | All previous |

**Total Core Prototype:** ~6-7 hours  
**With Optimization:** ~9-10 hours  
**Full Feature Set:** ~15-20 hours

---

## 🎮 Testing Checklist

### Core Functionality:
- [ ] Grid generates at various sizes (3×3×3, 5×5×5, 10×10×10)
- [ ] Cubes start in wireframe state
- [ ] Clicking cubes activates them (wireframe → solid)
- [ ] Active cubes cannot be re-activated
- [ ] Left rotation button works (90° CCW)
- [ ] Right rotation button works (90° CW)
- [ ] Rotation is smooth and blocks during animation
- [ ] Buttons disable during rotation
- [ ] Grid remains centered during rotation

### Visual Quality:
- [ ] Wireframe material is distinct from solid
- [ ] Letters are visible on all 6 faces when active
- [ ] Letters face correct direction per face
- [ ] Camera angle provides good isometric view
- [ ] No Z-fighting or visual artifacts

### Performance:
- [ ] 5×5×5 grid runs at 60 FPS
- [ ] 10×10×10 grid runs at 45+ FPS
- [ ] 20×20×20 grid runs at 30+ FPS (with optimizations)
- [ ] No memory leaks after multiple grid generations
- [ ] Draw calls remain reasonable

### Edge Cases:
- [ ] Clicking empty space does nothing
- [ ] Rapid button clicking doesn't break rotation
- [ ] Regenerating grid properly clears old cubes
- [ ] Works with non-cubic dimensions (4×6×8)
- [ ] Camera doesn't clip through cubes

---

## 🚀 Next Steps After Prototype

1. **Puzzle Design**
   - Create word database
   - Design level progression
   - Implement word validation

2. **UI/UX Polish**
   - Add score counter
   - Add level selector
   - Add tutorial/instructions
   - Add settings menu

3. **Audio**
   - Cube activation sound
   - Rotation whoosh sound
   - Word formation success sound
   - Background music

4. **Advanced Mechanics**
   - Timed challenges
   - Hint system
   - Multi-word combinations
   - Bonus letter faces

5. **Mobile Optimization**
   - Touch controls
   - Responsive UI
   - Performance profiling
   - Battery optimization

---

## 📝 Inspector Quick Reference

### MasterCubeGenerator:
- Size X/Y/Z: Grid dimensions
- Cube Size: Individual cube scale
- Spacing: Gap between cubes
- Word Cube Prefab: Assign prefab
- Auto Generate: Check for runtime generation

### RotationController:
- Target To Rotate: MasterCube parent
- Rotation Speed: Rotation duration multiplier
- Rotation Angle: 90 for 90° steps

### CubeInteractionController:
- Main Camera: Auto-assigned
- Cube Layer Mask: Set to "WordCube" layer
- Max Raycast Distance: 100

### WordCube:
- Wireframe Material: Assign WireframeCube.mat
- Solid Material: Assign SolidCube.mat
- Show Gizmos: Enable for debug visualization

---

## 🛠 Troubleshooting

### Issue: Cubes not clickable
- **Solution:** Verify "WordCube" layer exists and is assigned
- Check Layer Mask on CubeInteractionController
- Ensure BoxCollider is present on prefab

### Issue: Rotation stutters
- **Solution:** Increase rotation speed value
- Check for other coroutines interfering
- Verify Time.timeScale = 1

### Issue: Letters not visible
- **Solution:** Check TMP_Text GameObjects are active when cube activated
- Verify font asset is assigned in TMP component
- Check face positioning (should be just outside cube bounds)

### Issue: Poor performance on large grids
- **Solution:** Apply Phase 7 optimizations
- Enable GPU Instancing
- Combine inactive cube meshes
- Reduce draw calls via batching

### Issue: Grid not centered
- **Solution:** Ensure CenterGrid() is called after generation
- Verify MasterCube parent localPosition offset calculation

---

**End of Phased Development Plan**

Ready to start implementation? Begin with Phase 0 and work sequentially.
