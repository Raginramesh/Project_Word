# Phase 1 Setup Guide - Pre-Placed Grid System

Quick guide to test the grid foundation with designer-friendly pre-placed slots.

---

## Step 1: Scene Setup

1. **Create new scene** or open `Assets/Scenes/MainGameScene`
2. **Set camera for 2D:**
   - Select Main Camera
   - Position: `(0, 0, -10)`
   - Rotation: `(0, 0, 0)` (facing XY plane)
   - Projection: `Orthographic`
   - Size: `8-12` (adjust to see all grids)

---

## Step 2: Create Grid Manager

1. **Create empty GameObject** → Name it `TurretGridManager`
2. **Add component:** `TurretGridManager.cs`
3. **Configure Inspector:**
   - **Grid Configurations:**
     - Firing: Rows = 1, Columns = 5
     - Active: Rows = 1, Columns = 5
     - Passive: Rows = 3, Columns = 5
   - **Spacing:**
     - SlotSpacing = 1.5f

---

## Step 3: Create Grid Containers

1. **Create 3 empty GameObjects as children** of TurretGridManager:
   - Right-click `TurretGridManager` → Create Empty
   - Name: `FiringGrid` - Position: `(0, 5, 0)`
   - Repeat: `ActiveGrid` - Position: `(0, 0, 0)`
   - Repeat: `PassiveGrid` - Position: `(0, -5, 0)`

2. **Assign containers** in TurretGridManager Inspector:
   - Drag `FiringGrid` → FiringGridContainer field
   - Drag `ActiveGrid` → ActiveGridContainer field
   - Drag `PassiveGrid` → PassiveGridContainer field

---

## Step 4: Generate Slots (Designer Tool)

1. **In TurretGridManager Inspector**, click button: **"Generate Slot GameObjects"**
2. **Verify slots created:**
   - Expand `FiringGrid` in Hierarchy → should have 5 child slots
   - Expand `ActiveGrid` → should have 5 child slots
   - Expand `PassiveGrid` → should have 15 child slots (3 rows × 5 columns)

3. **Manually adjust positions (Designer Freedom!):**
   - Select individual slot GameObjects in Scene view
   - Move them to perfect positions for your design
   - Adjust spacing, rotation, scale as needed
   - This is the power of pre-placement!

---

## Step 5: Add Visual Feedback (Optional)

For each slot GameObject:
1. Select slot in Hierarchy
2. Add `SpriteRenderer` component (Add Component → Rendering → Sprite Renderer)
3. Create/assign a simple square sprite
4. Tint by grid type:
   - **Firing slots:** Red tint (R:1, G:0.3, B:0.3, A:0.5)
   - **Active slots:** Yellow tint (R:1, G:1, B:0.3, A:0.5)
   - **Passive slots:** Green tint (R:0.3, G:1, B:0.3, A:0.5)

Or use the built-in TurretSlot visual:
- Assign `SlotVisual` field to the SpriteRenderer
- Set `EmptyColor` and `OccupiedColor` in Inspector

---

## Step 6: Test Grid Initialization

1. **Enter Play Mode**
2. **Check Console:**
   - Should see: `"Grids initialized - Firing: 5, Active: 5, Passive: 15"`
   - No errors about missing containers
3. **Select TurretGridManager** in Hierarchy
4. **Click Inspector button:** `"Log Grid State"`
   - Should show: `"Firing: 0/5, Active: 0/5, Passive: 0/15"` (all empty)

---

## Step 7: Verify Slot Naming

Slots auto-rename on Play:
```
FiringGrid/
  Firing_Slot_0_0
  Firing_Slot_0_1
  Firing_Slot_0_2
  Firing_Slot_0_3
  Firing_Slot_0_4

ActiveGrid/
  Active_Slot_0_0
  Active_Slot_0_1
  Active_Slot_0_2
  Active_Slot_0_3
  Active_Slot_0_4

PassiveGrid/
  Passive_Slot_0_0  (row 0, col 0)
  Passive_Slot_0_1  (row 0, col 1)
  ...
  Passive_Slot_2_4  (row 2, col 4)  ← last slot
```

---

## Troubleshooting

**"Grid containers not assigned" error:**
- Make sure you dragged the 3 container GameObjects into TurretGridManager Inspector fields
- Check that containers are children of TurretGridManager

**"No slots found" warning:**
- Click "Generate Slot GameObjects" button first
- Verify slots appear as children of grid containers

**Slots in weird positions:**
- That's intentional! You can now move them manually in Scene view
- Want to regenerate? Click "Generate Slot GameObjects" again (clears old slots first)

**Slot count mismatch:**
- Check Grid Configurations (Rows × Columns should match slot count)
- Firing: 1×5 = 5 slots
- Active: 1×5 = 5 slots
- Passive: 3×5 = 15 slots

---

## Designer Workflow

### Initial Setup
1. Create grid manager + containers
2. Click "Generate Slot GameObjects"
3. Slots appear in default grid layout

### Visual Design
1. Add sprites/visuals to individual slots
2. Customize colors, sizes per slot if needed
3. Add glow effects, borders, etc.

### Perfect Positioning
1. Select slots in Scene view
2. Move to exact positions for your design
3. Use grid snapping if desired
4. Adjust spacing between slots

### Test & Iterate
1. Enter Play Mode → verify initialization
2. Exit Play Mode → adjust positions
3. Regenerate if needed (button clears old slots)

### Save Scene
All slot positions saved with scene - no code changes needed!

---

## What's Working

✅ Three independent grids (Firing/Active/Passive)  
✅ Configurable rows/columns per grid  
✅ **Pre-placed slots in scene (designer-friendly!)**  
✅ **Manual positioning for perfect layout**  
✅ **Visual editing in Scene view**  
✅ Automatic slot initialization on Play  
✅ Grid state logging for debugging  
✅ One-click slot generation tool  
✅ Scene-saved positions (no runtime generation)

---

## What's NOT Working Yet

❌ Turret prefabs (coming in Phase 2)  
❌ Turret deployment (Active → Firing)  
❌ Touch/mouse input detection  
❌ Animation when moving turrets  
❌ Passive backfill logic  
❌ Enemy spawning/waves (Phase 4)

---

## Benefits of Pre-Placement

1. **WYSIWYG:** See exact layout in Scene view before Play Mode
2. **Designer Control:** Artists can adjust without code changes
3. **Iteration Speed:** Move slots, test instantly
4. **Custom Per-Slot:** Each slot can have unique visuals/properties
5. **No Runtime Cost:** No generation overhead, just initialization
6. **Scene Integration:** Slots respect scene layout, lighting, etc.

---

## Next Steps

Phase 2 will add:
- Turret prefabs
- Deployment logic (tap Active slot → moves to Firing)
- Backfill system (Passive → Active)
- Animation/tweening
- Input detection

But first, **perfect your grid layout** using the Scene view!
