# Phase 1 Setup Guide

## What Was Created

**Grid System:**
- `TurretGridManager.cs` - Main manager (creates all 3 grids)
- `TurretSlot.cs` - Individual slot component
- `GridConfig.cs` - Grid size configuration
- `GridType.cs` - Enum for Firing/Active/Passive

**Turret System:**
- `Turret.cs` - Core turret component
- `TurretData.cs` - ScriptableObject for turret stats
- `ITurretVisuals.cs` - Interface for 2D/3D abstraction
- `TurretVisuals2D.cs` - 2D sprite implementation
- `TurretAimController.cs` - Targeting and aiming logic

---

## Quick Setup (5 minutes)

### Step 1: Create the Scene

1. Open Unity
2. Create new scene: `Assets/ProjectSpaceInvaders/Scenes/MainGame.scene`
3. Save it

### Step 2: Add TurretGridManager

1. Create empty GameObject: `GameObject → Create Empty`
2. Name it: `TurretGridManager`
3. Add component: `TurretGridManager` (search in Add Component)
4. Position at origin: `(0, 0, 0)`

**You should now see:**
- Inspector shows grid configuration options
- Firing Grid: 1×5
- Active Grid: 1×5
- Passive Grid: 3×5

### Step 3: Test Grid Generation

1. Enter Play Mode
2. **Grids should automatically generate!**
3. Check Console: "Grids generated - Firing: 5, Active: 5, Passive: 15"
4. Look in Hierarchy:
   - `TurretGridManager`
     - `FiringGrid` (5 slots)
     - `ActiveGrid` (5 slots)
     - `PassiveGrid` (15 slots)

### Step 4: Adjust Camera (2D Setup)

1. Select Main Camera
2. Set Position: `(0, 0, -10)`
3. Set Rotation: `(0, 0, 0)` - faces XY plane directly
4. **Camera Settings:**
   - Projection: `Orthographic`
   - Size: `10`
   - Clear Flags: `Solid Color`
   - Background: Dark blue/black

**You should see all 3 grids vertically stacked!**
- Top: Firing Grid (red tint)
- Middle: Active Grid (yellow tint)
- Bottom: Passive Grid (green tint)

---

## Customizing Grid Appearance

### Option 1: Change Grid Colors (Code)

Edit `TurretSlot.cs` lines 33-37:
```csharp
public Color EmptyColor = new Color(1f, 1f, 1f, 0.5f);  // White
public Color OccupiedColor = new Color(0.5f, 1f, 0.5f, 0.8f);  // Green
```

### Option 2: Adjust Spacing

In `TurretGridManager` Inspector:
- **Slot Spacing:** Distance between slots (default: 1.5)
- **Grid Vertical Gap:** Distance between grids (default: 2.0)

### Option 3: Reposition Grids (2D - Y-axis)

In `TurretGridManager` Inspector:
- **Firing Grid Y:** +5 (top - where turrets fire from)
- **Active Grid Y:** 0 (middle - where player taps)
- **Passive Grid Y:** -5 (bottom - queue)

---

## Testing Grid Configuration

### Change Grid Sizes

1. Select `TurretGridManager` in Hierarchy
2. In Inspector, change:
   - `FiringGridConfig → Rows: 2`
   - `FiringGridConfig → Columns: 7`
3. **In Editor:** Click `Regenerate Grids` button
4. **Or** Enter/Exit Play Mode to regenerate

### Debug Grid State

1. While in Play Mode
2. Select `TurretGridManager`
3. Click `Log Grid State` button
4. Check Console for occupancy counts

---

## Next Steps

**Phase 1 Complete ✅** when you can:
- See all 3 grids clearly separated
- Adjust grid sizes via Inspector
- See slots in Scene view (green wireframes)

**Ready for Phase 2?**
- We'll add turret deployment (tap Active → Firing)
- Create turret prefabs
- Add movement animations

---

## Troubleshooting

**Grids Not Visible:**
- Check camera position/rotation
- Look in Scene view (not just Game view)
- Enable Gizmos in Scene view

**Grids in Wrong Position:**
- Select `TurretGridManager` in Hierarchy
- Check `Grid Positions` section in Inspector
- Adjust Z values

**Slots Overlapping:**
- Increase `Slot Spacing` in TurretGridManager
- Default: 1.5 units

**Can't See Slot Wireframes:**
- Ensure Gizmos enabled in Scene view (top-right button)
- Green cubes = empty slots
- Blue cubes = occupied slots

---

## File Structure

```
Assets/ProjectSpaceInvaders/
├── Scenes/
│   └── MainGame.scene
│
├── Scripts/
│   ├── Grid/
│   │   ├── GridType.cs
│   │   ├── GridConfig.cs
│   │   ├── TurretSlot.cs
│   │   └── TurretGridManager.cs
│   │
│   └── Turrets/
│       ├── Turret.cs
│       ├── TurretData.cs
│       ├── ITurretVisuals.cs
│       ├── TurretVisuals2D.cs
│       └── TurretAimController.cs
│
└── Data/ (create next)
    └── Turrets/ (create next)
```
