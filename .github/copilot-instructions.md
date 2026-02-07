# Space Invaders Turret Defense - TopDown Engine Architecture

## Overview
A grid-based turret defense game built on TopDown Engine v4.5, featuring:
- **Grid deployment system** with queue mechanics (Firing/Active/Passive grids)
- **Auto-targeting turrets** with range-based enemy detection
- **2D sprites** with barrel rotation (base fixed, barrel rotates)
- **Space Invaders/Galaga-style enemy formations** (planned)
- **3D-ready architecture** via visual abstraction layer

**Platform:** PC & Mobile (mouse + touch input)  
**View:** 2D orthographic camera (side view)

---

## Core Architecture Patterns

### 1. Grid System (Custom - Not in TopDown Engine)

**Three Independent Grids:**
- **Firing Grid** - Turrets auto-fire at enemies (1 row × 5 columns = 5 slots)
- **Active Grid** - Player taps to deploy turrets (1 row × 5 columns = 5 slots)
- **Passive Grid** - Auto-backfills Active Grid (3 rows × 5 columns = 15 slots)

**Key Pattern:**
```csharp
public class TurretGridManager : MMSingleton<TurretGridManager> {
    [Header("Grid Configurations")]
    public GridConfig FiringGridConfig = new GridConfig(1, 5);   // 1×5
    public GridConfig ActiveGridConfig = new GridConfig(1, 5);   // 1×5
    public GridConfig PassiveGridConfig = new GridConfig(3, 5);  // 3×5 (rows match Passive col count)
    
    [Header("Spacing")]
    public float SlotSpacing = 1.5f;
    public float GridVerticalGap = 2f; // Distance between grids
    
    public TurretSlot[,] FiringSlots;
    public TurretSlot[,] ActiveSlots;
    public TurretSlot[,] PassiveSlots;
}

[System.Serializable]
public class GridConfig {
    public int Rows;
    public int Columns;
}
```

**Spatial Layout (2D - Y-axis):**
```
Y = +15:  Enemy Spawn Zone
          ↓ (enemies move down)
Y = +10:  Enemy Battlefield
Y = +5:   Firing Grid (turrets auto-fire upward ↑)
Y = 0:    Active Grid (tap to deploy)
Y = -5:   Passive Grid (auto-backfills Active)
Y = -8:   Player Base
```

**TurretSlot Component:**
```csharp
public class TurretSlot : TopDownMonoBehaviour {
    public int Row;
    public int Column;
    public GridType GridType; // Firing, Active, Passive
    public Turret OccupiedTurret;
    public bool IsEmpty => OccupiedTurret == null;
    
    public void PlaceTurret(Turret turret) { /* set turret position, parent, enable */ }
    public Turret RemoveTurret() { /* detach turret, return reference */ }
}
```

---

### 2. Queue/Deployment System (Custom)

**Flow: Passive → Active → Firing**

**Deployment Logic:**
```csharp
public class TurretDeploymentController : TopDownMonoBehaviour {
    // Player taps Active Grid slot
    public void OnActiveSlotTapped(TurretSlot activeSlot) {
        if (activeSlot.IsEmpty) return;
        
        // 1. Find first empty slot in Firing Grid (scan left-to-right, top-to-bottom)
        TurretSlot emptyFiringSlot = FindFirstEmptyFiringSlot();
        if (emptyFiringSlot == null) {
            Debug.Log("Firing Grid full!");
            return;
        }
        
        // 2. Move: Active → Firing
        Turret turret = activeSlot.RemoveTurret();
        emptyFiringSlot.PlaceTurret(turret);
        AnimateTurretDeployment(turret, emptyFiringSlot.transform.position);
        turret.ActivateCombat(); // Enable targeting & firing
        
        // 3. Backfill: Passive → Active
        TurretSlot passiveSlot = FindAnyOccupiedPassiveSlot();
        if (passiveSlot != null) {
            Turret passiveTurret = passiveSlot.RemoveTurret();
            activeSlot.PlaceTurret(passiveTurret);
            AnimateTurretMovement(passiveTurret, activeSlot.transform.position);
            
            // 4. Spawn new in Passive
            SpawnNewTurretInPassive(passiveSlot);
        }
        
        // 5. Trigger events
        TurretDeployedEvent.Trigger(turret, emptyFiringSlot);
    }
}
```

**Key Rules:**
- Active Grid is player-controlled (tap to deploy)
- Passive Grid auto-shifts when Active emptied
- Firing Grid slots filled in order (first-empty algorithm)
- All movements animated with MMTween or DOTween
- MMFeedbacks for deploy VFX (particle burst, camera shake, sound)

---

### 3. Turret System (Hybrid: Custom + TopDown Engine)

**Component Structure:**
```csharp
// Core turret logic (2D/3D agnostic)
public class Turret : TopDownMonoBehaviour {
    [Header("Data")]
    public TurretData Data; // ScriptableObject (damage, range, fire rate)
    
    [Header("Combat")]
    public TurretAimController Aimer;
    public ProjectileWeapon Weapon; // TopDown Engine component
    
    [Header("Visuals")]
    public ITurretVisuals Visuals; // Interface for 2D or 3D
    
    public void ActivateCombat() {
        Aimer.enabled = true;
        Weapon.enabled = true;
    }
    
    public void DeactivateCombat() {
        Aimer.enabled = false;
        Weapon.enabled = false;
    }
}
```

**2D Sprite Implementation:**
```csharp
public interface ITurretVisuals {
    void RotateBarrel(Vector3 targetDirection);
    void PlayFireAnimation();
    void PlayIdleAnimation();
}

public class TurretVisuals2D : MonoBehaviour, ITurretVisuals {
    [Header("Sprites")]
    public Transform Base;      // Fixed, doesn't rotate
    public Transform Barrel;    // Rotates via Z-axis
    public Transform FirePoint; // Projectile spawn point
    
    public void RotateBarrel(Vector3 targetDirection) {
        // Convert world direction to 2D angle
        float angle = Mathf.Atan2(targetDirection.y, targetDirection.x) * Mathf.Rad2Deg;
        Barrel.rotation = Quaternion.Euler(0, 0, angle - 90f); // -90 offset for upward sprite
    }
}

// Future: TurretVisuals3D (just swap this component)
public class TurretVisuals3D : MonoBehaviour, ITurretVisuals {
    public Transform BarrelModel;
    
    public void RotateBarrel(Vector3 targetDirection) {
        BarrelModel.LookAt(targetDirection); // 3D rotation
    }
}
```

**Aiming System (Custom - Range-Based):**
```csharp
public class TurretAimController : TopDownMonoBehaviour {
    [Header("Targeting")]
    public float Range = 10f;
    public LayerMask EnemyLayer;
    public TargetPriority Priority = TargetPriority.Closest;
    
    protected Transform _currentTarget;
    protected Turret _turret;
    
    void Update() {
        FindBestTarget();
        
        if (_currentTarget != null) {
            RotateToTarget();
            TryFire();
        }
    }
    
    void FindBestTarget() {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(
            transform.position, Range, EnemyLayer);
        
        if (enemies.Length == 0) {
            _currentTarget = null;
            return;
        }
        
        // Sort by priority (closest, lowest HP, etc.)
        _currentTarget = GetTargetByPriority(enemies);
    }
    
    void RotateToTarget() {
        Vector3 direction = _currentTarget.position - transform.position;
        _turret.Visuals.RotateBarrel(direction);
    }
    
    void TryFire() {
        // Use TopDown Engine's weapon system
        if (_turret.Weapon.WeaponState.CurrentState == Weapon.WeaponStates.WeaponIdle) {
            _turret.Weapon.WeaponInputStart(); // Fire!
        }
    }
}

public enum TargetPriority {
    Closest,     // Nearest enemy
    LowestHP,    // Weakest enemy
    Fastest,     // Highest speed
    NearestToBase // Most dangerous
}
```

---

### 4. TopDown Engine Integration Points

**What We USE From Engine:**

| Component | Usage | Notes |
|-----------|-------|-------|
| `ProjectileWeapon` | Turret shooting | Handles fire rate, projectile spawning, ammo |
| `Projectile` | Bullets | Auto-movement, collision, damage on hit |
| `Health` | Enemies, Base | Built-in damage/death system |
| `MMFeedbacks` | VFX | Muzzle flash, hit effects, deploy effects, death |
| `MMEventManager` | Events | Enemy killed, wave complete, turret deployed |
| `MMSimpleObjectPooler` | Pooling | Reuse projectiles, enemies, VFX |
| `GameManager` | Persistence | Score, waves, game state (use `MMPersistentSingleton`) |
| `MMTween` | Animation | Grid slot animations, turret movement |

**What We BUILD Custom:**

| Component | Purpose | Why Custom |
|-----------|---------|-----------|
| `TurretGridManager` | 3 grids with flexible row/col config | Not in engine |
| `TurretSlot` | Individual slot logic, occupancy | Not in engine |
| `TurretDeploymentController` | Tap detection, deployment flow | Game-specific |
| `TurretAimController` | Range-based targeting | Simpler than full AI system |
| `Turret` | Core turret behavior | Game-specific |
| `ITurretVisuals` | 2D/3D abstraction | Future-proofing |
| `EnemyFormationManager` | Space Invaders patterns | Game-specific (planned) |
| `WaveSpawner` | Wave configuration & spawning | Game-specific (planned) |
| `BaseHealthManager` | Base damage tracking | Game-specific (planned) |

**Integration Pattern Example:**
```csharp
// Custom turret uses TopDown Engine's weapon
public class Turret : TopDownMonoBehaviour {
    public ProjectileWeapon Weapon; // TopDown Engine component
    
    void Start() {
        // Configure weapon for upward firing
        Weapon.WeaponName = "Turret Gun";
        Weapon.ProjectilesPerShot = 1;
        Weapon.TimeBetweenUses = Data.FireRate;
        
        // Set projectile spawn point
        Weapon.SpawnPosition = Visuals.FirePoint;
    }
}

// Custom enemy uses TopDown Engine's health
public class Enemy : TopDownMonoBehaviour {
    public Health EnemyHealth; // TopDown Engine component
    
    void Start() {
        EnemyHealth.OnDeath += OnEnemyDeath;
    }
    
    void OnEnemyDeath() {
        EnemyKilledEvent.Trigger(this);
        // Use TopDown Engine's object pooler to recycle
        MMSimpleObjectPooler.Destroy(gameObject);
    }
}
```

---

### 5. Enemy Formation System (Planned)

**Space Invaders/Galaga Pattern:**
```csharp
public class EnemyFormationManager : MMSingleton<EnemyFormationManager> {
    [Header("Formation")]
    public int Rows = 3;
    public int Columns = 6;
    public float Spacing = 2f;
    public float MoveSpeed = 1f;
    
    [Header("Behavior")]
    public int BreakFormationThreshold = 5; // Enemies killed before formation breaks
    public float DiveAttackChance = 0.2f;   // Galaga-style dive probability
    
    protected List<Enemy> _enemies = new List<Enemy>();
    protected bool _formationIntact = true;
    protected float _direction = 1f; // 1 = right, -1 = left
    
    void Update() {
        if (_formationIntact) {
            MoveFormationAsGroup();
        } else {
            AllowIndividualMovement();
        }
    }
    
    void MoveFormationAsGroup() {
        // Space Invaders: move left/right, down at edges
        Vector3 movement = Vector3.right * _direction * MoveSpeed * Time.deltaTime;
        
        foreach (Enemy enemy in _enemies) {
            enemy.transform.position += movement;
        }
        
        // Check edge collision
        if (IsFormationAtScreenEdge()) {
            MoveFormationDown();
            _direction *= -1; // Reverse direction
        }
    }
    
    void AllowIndividualMovement() {
        // Galaga-style: enemies can dive toward turrets
        foreach (Enemy enemy in _enemies) {
            if (Random.value < DiveAttackChance * Time.deltaTime) {
                enemy.StartDiveAttack();
            }
        }
    }
}

public class Enemy : TopDownMonoBehaviour {
    public bool IsInFormation = true;
    public Vector3 FormationPosition;
    
    public void StartDiveAttack() {
        IsInFormation = false;
        // Move toward turrets using bezier curve or similar
        // Shoot projectiles downward during dive
    }
}
```

---

## Event-Driven Communication

**Custom Events for This Game:**

```csharp
// Turret deployed from Active → Firing
public struct TurretDeployedEvent {
    public Turret Turret;
    public TurretSlot TargetSlot;
    public static void Trigger(Turret turret, TurretSlot slot) {
        // ... MMEventManager.TriggerEvent pattern
    }
}

// Enemy killed
public struct EnemyKilledEvent {
    public Enemy Enemy;
    public int ScoreValue;
    public static void Trigger(Enemy enemy, int score) { }
}

// Wave complete
public struct WaveCompleteEvent {
    public int WaveNumber;
    public int TotalEnemiesKilled;
    public static void Trigger(int wave, int kills) { }
}

// Base damaged
public struct BaseDamagedEvent {
    public int DamageAmount;
    public int CurrentHealth;
    public static void Trigger(int damage, int health) { }
}
```

**Usage Pattern:**
```csharp
public class WaveSpawner : TopDownMonoBehaviour, 
    MMEventListener<EnemyKilledEvent> {
    
    void OnEnable() {
        this.MMEventStartListening<EnemyKilledEvent>();
    }
    
    void OnDisable() {
        this.MMEventStopListening<EnemyKilledEvent>();
    }
    
    public void OnMMEvent(EnemyKilledEvent e) {
        _enemiesRemaining--;
        if (_enemiesRemaining == 0) {
            WaveCompleteEvent.Trigger(_currentWave, _totalKills);
            StartNextWave();
        }
    }
}
```

---

## Project Conventions

### Namespace Structure
- All code: `namespace MoreMountains.TopDownEngine`
- Keep consistent with engine for MMTools integration

### Naming Conventions
- **Managers:** `TurretGridManager`, `EnemyFormationManager` (singular)
- **Events:** `TurretDeployedEvent` with `TurretDeployedEventTypes` enum
- **Components:** `TurretSlot`, `TurretAimController` (descriptive)
- **Prefabs:** `Turret_Warrior`, `Enemy_Basic`, `Projectile_Bullet`

### Inspector Patterns
```csharp
[Header("Grid Configuration")]
public int FiringRows = 1;
public int FiringColumns = 5;

[Tooltip("Distance between slot centers")]
public float SlotSpacing = 1.5f;

[MMInformation("Turrets in Firing Grid will auto-target enemies within range.", 
    MMInformationAttribute.InformationType.Info)]
public float TurretRange = 10f;

[MMInspectorButton("SpawnTestWave")]
public bool SpawnWaveBtn; // Editor testing
```

### ScriptableObject Pattern for Data
```csharp
[CreateAssetMenu(fileName = "TurretData", menuName = "Game/Turret Data")]
public class TurretData : ScriptableObject {
    public string TurretName;
    public int Damage = 10;
    public float Range = 10f;
    public float FireRate = 1f;
    public Sprite BaseSprite;
    public Sprite BarrelSprite;
}
```

---

## Scene Structure

```
MainGameScene/
├── Managers/
│   ├── GameManager (TopDown Engine - persistent singleton)
│   ├── LevelManager (TopDown Engine)
│   ├── InputManager (TopDown Engine)
│   ├── TurretGridManager (CUSTOM)
│   ├── TurretDeploymentController (CUSTOM)
│   ├── EnemyFormationManager (CUSTOM - planned)
│   └── WaveSpawner (CUSTOM - planned)
│
├── Camera/
│   └── Main Camera
│       Position: (0, 0, -10)
│       Rotation: (0, 0, 0) - faces XY plane
│       Orthographic: true
│       Size: 8-12 (adjust for grid coverage)
│
├── Grids/
│   ├── FiringGrid (Y: +5)
│   │   ├── Slot_0_0 (TurretSlot component)
│   │   ├── Slot_0_1
│   │   ├── ... (1 row × 5 cols = 5 slots)
│   │   └── GridVisual (SpriteRenderer, red tint)
│   │
│   ├── ActiveGrid (Y: 0)
│   │   ├── Slot_0_0 to Slot_0_4 (5 slots)
│   │   └── GridVisual (yellow tint)
│   │
│   └── PassiveGrid (Y: -5)
│       ├── Slot_0_0 to Slot_2_4 (3 rows × 5 cols = 15 slots)
│       └── GridVisual (green tint)
│
├── Battlefield/
│   ├── Background (large sprite)
│   ├── Base (Y: -8)
│   │   └── BaseHealthManager component
│   └── EnemySpawnZone (Y: +15)
│
├── Prefabs (spawned at runtime)/
│   ├── Turrets/
│   │   ├── Turret_Warrior (Turret + TurretVisuals2D + ProjectileWeapon)
│   │   ├── Turret_Archer
│   │   └── Turret_Mage
│   │
│   ├── Enemies/
│   │   ├── Enemy_Basic (Enemy + Health)
│   │   └── Enemy_Fast
│   │
│   └── Projectiles/
│       └── Projectile_Bullet (TopDown Engine Projectile component)
│
└── UI/
    ├── Canvas (Screen Space - Overlay)
    │   ├── HUD (score, wave, base health)
    │   ├── GridLabels (Firing/Active/Passive text)
    │   └── DeploymentFeedback (highlight, glow)
    └── WorldSpaceCanvas (damage numbers, health bars)
```

**Turret Prefab Structure:**
```
Turret_Warrior/
├── Turret (script, collider)
│   ├── TurretAimController
│   ├── ProjectileWeapon (TopDown Engine)
│   └── TurretVisuals2D
│       ├── Base (SpriteRenderer - fixed)
│       └── Barrel (SpriteRenderer - rotates)
│           └── FirePoint (Transform - projectile spawn)
```

---

## Development Workflows

### Adding New Turret Type
1. Create ScriptableObject: `Assets/Data/Turrets/TurretData_NewType.asset`
2. Configure stats (damage, range, fire rate)
3. Create sprites (base + barrel)
4. Duplicate existing turret prefab
5. Assign new data + sprites
6. Test in Firing Grid slot

### Configuring Grid Layouts
1. Select `TurretGridManager` in scene
2. Adjust Inspector values:
   - `FiringGridConfig.Rows/Columns`
   - `SlotSpacing`
   - `GridVerticalGap`
3. Grid regenerates in editor (use `[ExecuteInEditMode]` for preview)
4. Test deployment flow in Play Mode

### Testing Deployment Flow
1. Place test turrets in Passive Grid (manually or auto-spawn)
2. Enter Play Mode
3. Click Active Grid slot → should deploy to Firing Grid
4. Verify:
   - Turret moves to Firing with animation
   - Active slot refills from Passive
   - New turret spawns in Passive
   - Deployed turret activates (starts aiming/firing)

### Creating Enemy Waves (Planned)
1. Create `WaveData` ScriptableObject
2. Define enemy types, counts, spawn delays
3. `WaveSpawner` reads data, spawns enemies in formation
4. Test wave progression

---

## Troubleshooting & Debugging

### Common Issues

**Turret Not Firing:**
```csharp
// Check these in order:
1. Is turret in Firing Grid? (Only Firing Grid turrets are active)
2. Is TurretAimController.enabled = true?
3. Is enemy in range? (Gizmos: OnDrawGizmos shows range circle)
4. Does ProjectileWeapon have ammo? (Check Magazine/Inventory settings)
5. Is enemy on correct layer? (TurretAimController.EnemyLayer matches enemy)
```

**Deployment Not Working:**
```csharp
// Debug steps:
1. Check TurretSlot.IsEmpty before tapping
2. Log FindFirstEmptyFiringSlot() result
3. Verify TurretDeploymentController is listening to input
4. Check if Animation coroutine is blocking (await completion)
5. Verify MMFeedbacks not throwing errors
```

**Grid Slots Misaligned:**
```csharp
// Fix in TurretGridManager.GenerateGrid():
void GenerateGrid(GridConfig config, Vector3 startPosition) {
    for (int row = 0; row < config.Rows; row++) {
        for (int col = 0; col < config.Columns; col++) {
            Vector3 slotPos = startPosition + 
                new Vector3(col * SlotSpacing, 0, row * SlotSpacing);
            // Spawn slot GameObject at slotPos
        }
    }
}
```

**Enemies Not Taking Damage:**
```csharp
// Check:
1. Enemy has Health component (TopDown Engine)
2. Projectile has DamageOnTouch or similar
3. Layers configured: Projectile layer != Enemy layer (for collision)
4. Projectile speed > 0
5. Health.CurrentHealth starts > 0
```

### Debugging Tools

**Visual Debugging:**
```csharp
void OnDrawGizmos() {
    // Show turret range
    Gizmos.color = Color.red;
    Gizmos.DrawWireSphere(transform.position, Range);
    
    // Show current target
    if (_currentTarget != null) {
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, _currentTarget.position);
    }
    
    // Show grid slots
    foreach (var slot in AllSlots) {
        Gizmos.color = slot.IsEmpty ? Color.green : Color.blue;
        Gizmos.DrawWireCube(slot.transform.position, Vector3.one * 0.5f);
    }
}
```

**Runtime Logging:**
```csharp
// TurretGridManager
[MMInspectorButton("LogGridState")]
public bool LogGridBtn;

void LogGridState() {
    Debug.Log($"Firing: {CountOccupiedSlots(FiringSlots)}/{FiringSlots.Length}");
    Debug.Log($"Active: {CountOccupiedSlots(ActiveSlots)}/{ActiveSlots.Length}");
    Debug.Log($"Passive: {CountOccupiedSlots(PassiveSlots)}/{PassiveSlots.Length}");
}
```

---

## Performance Considerations

### Object Pooling
```csharp
// Use TopDown Engine's pooler for projectiles
public class Turret : TopDownMonoBehaviour {
    public MMSimpleObjectPooler ProjectilePool;
    
    void Fire() {
        GameObject projectile = ProjectilePool.GetPooledGameObject();
        // Configure and activate projectile
    }
}

// Pool enemies (spawn/despawn frequently)
public class WaveSpawner : TopDownMonoBehaviour {
    public MMSimpleObjectPooler EnemyPool;
    
    void SpawnEnemy() {
        GameObject enemy = EnemyPool.GetPooledGameObject();
        enemy.transform.position = spawnPoint.position;
        enemy.SetActive(true);
    }
}
```

### Sprite Batching
```csharp
// Use sprite atlases for all turrets/enemies
// Unity: Assets → Create → 2D → Sprite Atlas
// Add all sprites to single atlas → reduces draw calls

// Configure:
- Turret Base sprites → TurretAtlas
- Turret Barrel sprites → TurretAtlas
- Enemy sprites → EnemyAtlas
- Projectile sprites → EffectsAtlas
```

### Update Optimization
```csharp
public class TurretAimController : TopDownMonoBehaviour {
    [Header("Performance")]
    public float TargetUpdateInterval = 0.2f; // Don't search every frame
    protected float _lastTargetSearchTime;
    
    void Update() {
        // Rate-limit expensive searches
        if (Time.time - _lastTargetSearchTime > TargetUpdateInterval) {
            FindBestTarget();
            _lastTargetSearchTime = Time.time;
        }
        
        // Rotate every frame (cheap)
        if (_currentTarget != null) {
            RotateToTarget();
            TryFire();
        }
    }
}
```

### Mobile Optimization
```csharp
// Disable expensive features on mobile
#if UNITY_ANDROID || UNITY_IOS
    public int MaxActiveEnemies = 20; // Limit simultaneous enemies
    public bool UseSimpleParticles = true; // Reduce VFX complexity
    public int TargetFrameRate = 60; // Lock framerate
#else
    public int MaxActiveEnemies = 50;
    public bool UseSimpleParticles = false;
    public int TargetFrameRate = 120;
#endif
```

### Memory Management
```csharp
// Cache LayerMasks (don't use strings at runtime)
public class TurretAimController : TopDownMonoBehaviour {
    protected int _enemyLayerMask; // Cached int
    
    void Start() {
        _enemyLayerMask = LayerMask.GetMask("Enemy"); // Cache once
    }
    
    void FindBestTarget() {
        // Use cached mask
        Collider2D[] enemies = Physics2D.OverlapCircleAll(
            transform.position, Range, _enemyLayerMask);
    }
}

// Use [SerializeField] to expose in inspector but keep private
[SerializeField] protected float _range = 10f;
```

---

## Anti-Patterns to Avoid

- **Don't modify TopDown Engine Common scripts** - Extend via inheritance instead
- **Don't use Update() for grid management** - Grids are static, use events
- **Don't search for components every frame** - Cache in Start() or Awake()
- **Don't instantiate projectiles directly** - Use `MMSimpleObjectPooler`
- **Don't hard-code grid sizes** - Use inspector-configurable `GridConfig`
- **Don't couple turret logic to visuals** - Use `ITurretVisuals` interface
- **Don't forget to unsubscribe from events** - Always `StopListening` in OnDisable()
- **Don't ignore layer setup** - Projectiles/Enemies/Turrets need distinct layers

---

## Documentation Resources

- **TopDown Engine API:** https://topdown-engine-docs.moremountains.com/API/
- **TopDown Engine Docs:** https://topdown-engine-docs.moremountains.com/
- **MMTools (Feedbacks, Pooling):** Included with TopDown Engine
- **Project-Specific:** See `GAME_LAYOUT_DESIGN.md` for visual design details
