# TopDown Engine & Feel - Framework Guide

## Overview
Comprehensive guide for developing games with **TopDown Engine v4.5** and **Feel v5.9.1**.

**TopDown Engine** provides:
- Complete 2D/3D character controllers
- Weapon systems with projectiles
- Health/damage management
- AI and character abilities
- Camera systems and level management

**Feel** provides:
- MMFeedbacks system (VFX, sound, camera shake, haptics)
- MMTools (singletons, events, pooling, state machines)
- NiceVibrations haptic feedback

---

## Engine Foundation: Critical Base Classes

### 1. Base Inheritance Chain
```csharp
// ALL scripts inherit from this base hierarchy:
MMMonoBehaviour (Feel/MMTools)
  ↓
TopDownMonoBehaviour (TopDown Engine)
  ↓
Your Custom Scripts

// Controllers for movement
TopDownController (abstract)
  ↓ 
TopDownController2D (for 2D games - use this)
TopDownController3D (for 3D games)

// Player/Enemy core
Character (TopDownMonoBehaviour)
  ├─ Attached: TopDownController2D/3D
  ├─ Attached: Health component
  ├─ Attached: CharacterAbility[] (movement, shooting, etc.)
  └─ CharacterAnimator (Mecanim integration)
```

**Why This Matters:**
- `TopDownMonoBehaviour` ensures compatibility with engine lifecycle
- Always extend `TopDownMonoBehaviour` for custom game logic
- `Character` is the hub for all abilities (use for players and AI-controlled entities)

---

## Core Architecture Patterns

### 1. Singleton Pattern (MMSingleton vs MMPersistentSingleton)

**MMSingleton** - Destroyed on scene change
```csharp
public class TurretGridManager : MMSingleton<TurretGridManager> {
    // Use for scene-specific managers
}
```

**MMPersistentSingleton** - Survives scene changes (DontDestroyOnLoad)
```csharp
public class GameManager : MMPersistentSingleton<GameManager> {
    // Use for cross-scene managers (sound, settings, progress)
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    protected static void InitializeStatics() {
        _instance = null; // Required for Unity's Enter Play Mode optimization
    }
}
```

**Critical Pattern:** Always override `Awake()` and call `base.Awake()` first:
```csharp
protected override void Awake() {
    base.Awake(); // Initializes singleton pattern
    // Your initialization here
}
```

---

### 2. Event System (MMEventManager)

**Decoupled communication** - No direct references needed between scripts.

**Define Custom Event:**
```csharp
public struct TurretDeployedEvent {
    public Turret Turret;
    public TurretSlot TargetSlot;
    
    static TurretDeployedEvent e;
    public static void Trigger(Turret turret, TurretSlot slot) {
        e.Turret = turret;
        e.TargetSlot = slot;
        MMEventManager.TriggerEvent(e);
    }
}
```

**Listen to Events:**
```csharp
public class WaveSpawner : TopDownMonoBehaviour, 
    MMEventListener<TurretDeployedEvent>,
    MMEventListener<EnemyKilledEvent> {
    
    void OnEnable() {
        this.MMEventStartListening<TurretDeployedEvent>();
        this.MMEventStartListening<EnemyKilledEvent>();
    }
    
    void OnDisable() {
        this.MMEventStopListening<TurretDeployedEvent>();
        this.MMEventStopListening<EnemyKilledEvent>();
    }
    
    public void OnMMEvent(TurretDeployedEvent e) {
        // Handle event
    }
    
    public void OnMMEvent(EnemyKilledEvent e) {
        // Handle event
    }
}
```

**Built-in Events to Use:**
- `MMGameEvent` - Generic events ("Save", "Load", "GameOver")
- `TopDownEngineEvent` - Engine lifecycle (LevelStart, SpawnCharacterStarts, Pause, UnPause)
- `MMCameraEvent` - Camera control (SetTargetCharacter, StartFollowing, SetConfiner)

---

### 3. MMFeedbacks System (Feel - Juice & Polish)

**The "Feel" in Feel** - Procedural animation, VFX, sound, camera shake, haptics.

**Setup Pattern:**
```csharp
public class Turret : TopDownMonoBehaviour {
    [Header("Feedbacks")]
    public MMFeedbacks DeployFeedbacks;
    public MMFeedbacks FireFeedbacks;
    
    public void ActivateCombat() {
        // Trigger multiple effects at once (particles, sound, camera shake)
        DeployFeedbacks?.PlayFeedbacks();
    }
    
    void Fire() {
        FireFeedbacks?.PlayFeedbacks();
    }
}
```

**Common Feedbacks for This Game:**
- `MMF_Scale` - Scale turret on spawn (juice)
- `MMF_Particles` - Muzzle flash, deploy burst
- `MMF_CameraShake` - Weapon impact feel
- `MMF_Sound` - Audio playback via MMSoundManager
- `MMF_Flicker` - Hit/damage feedback
- `MMF_Pause` - Timing control between feedbacks

**Inspector Pattern:**
1. Add `MMF_Player` component to GameObject
2. Click "Add new feedback" → Choose type (Sound, Particles, etc.)
3. Configure timing, intensity, randomness
4. Call `PlayFeedbacks()` from code

---

### 4. Object Pooling (MMSimpleObjectPooler / MMMultipleObjectPooler)

**NEVER use Instantiate() for projectiles/VFX** - Use pooling to avoid GC spikes.

**Simple Pooler (one prefab type):**
```csharp
public class ProjectileWeapon : Weapon {
    public MMSimpleObjectPooler ObjectPooler; // Assign in inspector or GetComponent
    
    void Fire() {
        GameObject projectile = ObjectPooler.GetPooledGameObject();
        if (projectile != null) {
            projectile.transform.position = SpawnPosition;
            projectile.SetActive(true);
        }
    }
}

// Pooled objects should use:
public class Projectile : MMPoolableObject { // NOT MonoBehaviour
    public override void OnDisable() {
        base.OnDisable(); // Returns to pool
    }
}
```

**Multiple Pooler (multiple prefab types):**
```csharp
public MMMultipleObjectPooler EnemyPooler;
GameObject enemy = EnemyPooler.GetPooledGameObjectOfType("Enemy_Basic");
```

---

### 5. Weapon System Integration

**TopDown Engine provides a complete weapon framework** - Use it for turrets!

**ProjectileWeapon Inheritance Chain:**
```csharp
Weapon (base class - rate of fire, ammo, states)
  ↓
ProjectileWeapon (spawns projectiles, spread, pooling)
  ↓
Your Custom Turret Weapon (if needed - likely not)
```

**Turret as Weapon Example:**
```csharp
public class Turret : TopDownMonoBehaviour {
    public ProjectileWeapon Weapon; // TopDown Engine component
    public TurretAimController Aimer;
    
    void Start() {
        // Configure weapon
        Weapon.TimeBetweenUses = Data.FireRate;
        Weapon.ProjectilesPerShot = 1;
        Weapon.ObjectPooler = GetComponent<MMSimpleObjectPooler>();
    }
    
    void Update() {
        if (Aimer.HasTarget && Weapon.WeaponState.CurrentState == Weapon.WeaponStates.WeaponIdle) {
            Weapon.WeaponInputStart(); // TopDown Engine handles the rest!
        }
    }
}
```

**Key Weapon Properties:**
- `TimeBetweenUses` - Fire rate
- `ProjectilesPerShot` - Shotgun-style spread
- `Spread` - Random/sequential bullet spread
- `ObjectPooler` - Auto-pooling integration
- `WeaponState` - State machine (Idle, Use, Reload, etc.)
- `SpawnPosition` / `SpawnTransforms` - Projectile spawn points

**Projectile Setup:**
```csharp
public class Projectile : MMPoolableObject {
    public float Speed = 10f;
    protected Rigidbody2D _rigidBody2D;
    protected GameObject _owner;
    
    // TopDown Engine auto-calls this
    public virtual void SetDirection(Vector3 direction, Quaternion rotation, bool spawnerIsFacingRight) {
        _rigidBody2D.velocity = direction.normalized * Speed;
        transform.rotation = rotation;
    }
    
    public virtual void SetOwner(GameObject owner) {
        _owner = owner; // Prevents self-damage
    }
}
```

---

### 6. Health & Damage System

**All damageable entities use the `Health` component:**
```csharp
public class Enemy : TopDownMonoBehaviour {
    public Health EnemyHealth; // TopDown Engine component
    
    void Start() {
        EnemyHealth.OnDeath += OnDeath;
        EnemyHealth.OnHit += OnHit;
    }
    
    void OnDeath() {
        EnemyKilledEvent.Trigger(this);
        MMSimpleObjectPooler.Destroy(gameObject); // Return to pool
    }
    
    void OnHit() {
        // Play hit feedback
    }
}
```

**Damage Dealers:**
- `DamageOnTouch` - Projectiles, melee, collisions
- `DamageOverTime` - Fire, poison, area effects

**Setup on Projectile:**
```csharp
// In Inspector:
Projectile
  ├─ DamageOnTouch component
  │    ├─ MinDamageCaused: 10
  │    ├─ MaxDamageCaused: 15
  │    ├─ TargetLayerMask: "Enemy"
  │    └─ DamageCausedKnockbackForce: 5
  └─ MMSimpleObjectPooler (for pooling)
```

---

## Critical TopDown Engine Patterns

### 1. Manager Initialization Order

**GameManager → LevelManager → Character Spawn → Game Loop**

```csharp
// GameManager (MMPersistentSingleton)
// - Tracks score, lives, waves across scenes
// - NEVER destroyed

// LevelManager (MMSingleton - per scene)
protected virtual void Start() {
    StartCoroutine(InitializationCoroutine());
}

protected virtual IEnumerator InitializationCoroutine() {
    if (SpawnDelay > 0f) { yield return MMCoroutine.WaitFor(SpawnDelay); }
    
    InstantiatePlayableCharacters(); // Spawn player(s)
    Initialization(); // Setup camera, checkpoints
    
    TopDownEngineEvent.Trigger(TopDownEngineEventTypes.LevelStart, null);
    MMGameEvent.Trigger("Load"); // Persistence system
    MMCameraEvent.Trigger(MMCameraEventTypes.StartFollowing);
}
```

**Custom Manager Pattern:**
```csharp
public class TurretGridManager : MMSingleton<TurretGridManager> {
    void OnEnable() {
        this.MMEventStartListening<TopDownEngineEvent>();
    }
    
    public void OnMMEvent(TopDownEngineEvent e) {
        switch (e.EventType) {
            case TopDownEngineEventTypes.LevelStart:
                GenerateGrids();
                SpawnInitialTurrets();
                break;
        }
    }
}
```

---

### 2. Character System (For Enemies - NOT Turrets)

**Character = Player or AI-controlled entity with movement/abilities.**

```csharp
[RequireComponent(typeof(TopDownController2D))] // Or 3D
[RequireComponent(typeof(Health))]
public class Enemy : Character {
    // Inherits:
    // - MovementState, ConditionState (state machines)
    // - LinkedInputManager (for player) or CharacterBrain (for AI)
    // - CharacterAnimator (Mecanim)
    // - All CharacterAbility components
}
```

**CharacterAbility Pattern:**
```csharp
public class CharacterMovement : CharacterAbility {
    // Auto-discovered by Character on Awake()
    // Gets called every frame by Character
    
    public override void ProcessAbility() {
        // Handle movement logic
    }
}
```

**For This Game:**
- **Enemies** → Use `Character` + `AIBrain` + `Health`
- **Turrets** → Do NOT use `Character` (they're static, use custom class)

---

### 3. State Machine (MMStateMachine)

**Used extensively by TopDown Engine for states:**
```csharp
public class Character : TopDownMonoBehaviour {
    public MMStateMachine<CharacterStates.MovementStates> MovementState;
    public MMStateMachine<CharacterStates.CharacterConditions> ConditionState;
    
    void Start() {
        MovementState = new MMStateMachine<CharacterStates.MovementStates>(gameObject, true);
        MovementState.ChangeState(CharacterStates.MovementStates.Idle);
    }
}

// Listen to state changes:
public class AnimationController : MMEventListener<MMStateChangeEvent<CharacterStates.MovementStates>> {
    public void OnMMEvent(MMStateChangeEvent<CharacterStates.MovementStates> e) {
        if (e.NewState == CharacterStates.MovementStates.Running) {
            // Play run animation
        }
    }
}
```

**Custom State Machine for Turrets:**
```csharp
public enum TurretStates { Inactive, Idle, Targeting, Firing }

public class Turret : TopDownMonoBehaviour {
    public MMStateMachine<TurretStates> TurretState;
    
    void Start() {
        TurretState = new MMStateMachine<TurretStates>(gameObject, SendEvents: true);
        TurretState.ChangeState(TurretStates.Inactive);
    }
}
```

---

## Performance Considerations

### Object Pooling
```csharp
// Use MMSimpleObjectPooler for frequently spawned objects
public class WeaponController : TopDownMonoBehaviour {
    public MMSimpleObjectPooler ProjectilePool;
    
    void Fire() {
        GameObject projectile = ProjectilePool.GetPooledGameObject();
        // Configure and activate projectile
    }
}

// Pool enemies or NPCs (spawn/despawn frequently)
public class SpawnManager : TopDownMonoBehaviour {
    public MMSimpleObjectPooler EntityPool;
    
    void SpawnEntity() {
        GameObject entity = EntityPool.GetPooledGameObject();
        entity.transform.position = spawnPoint.position;
        entity.SetActive(true);
    }
}
```

### Sprite Batching
```csharp
// Use sprite atlases for related sprites
// Unity: Assets → Create → 2D → Sprite Atlas
// Add all related sprites to single atlas → reduces draw calls

// Example organization:
- Character sprites → CharacterAtlas
- UI elements → UIAtlas
- Enemies/NPCs → EntityAtlas
- Effects/Projectiles → EffectsAtlas
```

### Update Optimization
```csharp
public class TargetingSystem : TopDownMonoBehaviour {
    [Header("Performance")]
    public float TargetUpdateInterval = 0.2f; // Don't search every frame
    protected float _lastTargetSearchTime;
    
    void Update() {
        // Rate-limit expensive searches
        if (Time.time - _lastTargetSearchTime > TargetUpdateInterval) {
            FindTarget();
            _lastTargetSearchTime = Time.time;
        }
        
        // Update visuals every frame (cheap operation)
        if (_currentTarget != null) {
            UpdateVisualDirection();
        }
    }
}
```

### Mobile Optimization
```csharp
// Adjust features based on platform
#if UNITY_ANDROID || UNITY_IOS
    public int MaxActiveEntities = 20; // Limit simultaneous entities
    public bool UseSimpleParticles = true; // Reduce VFX complexity
    public int TargetFrameRate = 60; // Lock framerate
#else
    public int MaxActiveEntities = 50;
    public bool UseSimpleParticles = false;
    public int TargetFrameRate = 120;
#endif
```

### Memory Management
```csharp
// Cache LayerMasks (don't use strings at runtime)
public class DetectionSystem : TopDownMonoBehaviour {
    protected int _targetLayerMask; // Cached int
    
    void Start() {
        _targetLayerMask = LayerMask.GetMask("Target"); // Cache once
    }
    
    void DetectTargets() {
        // Use cached mask
        Collider2D[] targets = Physics2D.OverlapCircleAll(
            transform.position, Range, _targetLayerMask);
    }
}

// Use [SerializeField] to expose in inspector but keep private
[SerializeField] protected float _range = 10f;
```

---

## Anti-Patterns to Avoid

- **Don't modify TopDown Engine Common scripts** - Extend via inheritance instead
- **Don't search for components every frame** - Cache in Start() or Awake()
- **Don't instantiate projectiles directly** - Use `MMSimpleObjectPooler`
- **Don't forget to unsubscribe from events** - Always `StopListening` in OnDisable()
- **Don't ignore proper layer setup** - Configure layers for collision detection
- **Don't skip base.Awake()** - Always call when overriding in singletons
- **Don't use string-based layer lookups at runtime** - Cache LayerMask in Start()
- **Don't couple game logic to presentation** - Use interfaces for flexibility

---

## Documentation Resources

- **TopDown Engine API:** https://topdown-engine-docs.moremountains.com/API/
- **TopDown Engine Docs:** https://topdown-engine-docs.moremountains.com/
- **Feel Docs:** https://feel-docs.moremountains.com/
- **MMTools:** Included with Feel (Feedbacks, Pooling, Events, Singletons)

---

## AI Agent Coding Guidelines

### Development Workflow
1. **Discuss First** - Before coding, discuss architecture approach and get confirmation
2. **"Let's code" Signal** - Only write code after explicit user confirmation
3. **Read Before Writing** - Always examine existing code structure before modifications
4. **Test Incrementally** - Build and test small changes rather than large rewrites

### Namespace & Imports
```csharp
using UnityEngine;
using MoreMountains.Tools;           // For MMSingleton, MMEventManager, MMFeedbacks
using MoreMountains.Feedbacks;       // For MMFeedbacks, MMF_Player
using MoreMountains.TopDownEngine;   // For TopDownMonoBehaviour, Character, Weapon

namespace MoreMountains.TopDownEngine {
    // All custom code goes in this namespace for consistency
}
```

### Code Style Standards
- **Inheritance:** Always extend `TopDownMonoBehaviour` for game logic classes
- **Events:** Use MMEventManager for decoupled communication, not direct references
- **Feedbacks:** Add MMFeedbacks for juice (sound, particles, camera shake)
- **Pooling:** Use MMSimpleObjectPooler/MMMultipleObjectPooler, NEVER Instantiate() for spawning
- **Headers:** Group inspector fields with `[Header("Section Name")]`
- **Tooltips:** Add `[Tooltip("description")]` to all public fields
- **Serialization:** Use `[SerializeField] protected` instead of public for non-config fields

### Common Pitfalls
1. **Forgetting base.Awake()** in overridden Awake methods (breaks singletons)
2. **Not unsubscribing from events** in OnDisable (causes memory leaks)
3. **Searching for components every frame** (cache in Start/Awake)
4. **Using Instantiate instead of pooling** (causes GC spikes)
5. **Not calling base methods** when overriding TopDown Engine classes
6. **Modifying engine scripts directly** (extend instead)

### Pattern Checklist
When creating a new class, verify:
- [ ] Inherits from `TopDownMonoBehaviour`
- [ ] Singleton pattern if manager (MMSingleton or MMPersistentSingleton)
- [ ] RuntimeInitializeOnLoadMethod for static initialization (persistent singletons)
- [ ] Event listeners implement MMEventListener<T> interface
- [ ] OnEnable/OnDisable call MMEventStartListening/StopListening
- [ ] Poolable objects inherit from MMPoolableObject
- [ ] MMFeedbacks added for game feel
- [ ] Inspector organization with [Header] and [Tooltip]

### File Organization Example
```
Assets/YourProject/Scripts/
├── Managers/
│   ├── GameManager.cs (MMPersistentSingleton)
│   ├── CustomLevelManager.cs (extend LevelManager)
│   └── CustomEventManager.cs
├── Characters/
│   ├── CustomCharacter.cs (extend Character)
│   ├── CustomAbility.cs (extend CharacterAbility)
│   └── CustomAI.cs (extend AIBrain)
├── Weapons/
│   ├── CustomWeapon.cs (extend ProjectileWeapon)
│   └── CustomProjectile.cs (extend Projectile)
└── Data/
    └── GameData.cs (ScriptableObject)
```

### Testing Pattern
```csharp
[MMInspectorButton("TestMethod")]
public bool TestMethodBtn; // Add test buttons in inspector

void TestMethod() {
    // Quick testing during development
    Debug.Log("Test executed");
}
```

---

## Quick Reference: What to Use When

| Need | TopDown Engine | Feel/MMTools | Custom |
|------|---------------|--------------|--------|
| Character movement | `Character` + `TopDownController` | - | - |
| Shooting | `ProjectileWeapon` | - | Extend if needed |
| Projectile movement | `Projectile` | - | Extend if needed |
| Health/Damage | `Health`, `DamageOnTouch` | - | - |
| AI behavior | `AIBrain` + `AIDecision/Action` | - | Custom decisions |
| VFX/Sound/Polish | - | `MMFeedbacks` | - |
| Object pooling | - | `MMSimpleObjectPooler` | - |
| Events | - | `MMEventManager` | Define custom events |
| Singletons | - | `MMSingleton` / `MMPersistentSingleton` | - |
| State machines | - | `MMStateMachine` | - |
| Camera control | `MMCameraEvent` | - | - |
| Level management | `LevelManager` | - | Extend if needed |

---

## Common Questions

**Q: Should I modify TopDown Engine scripts?**
A: No. Always extend via inheritance or add new components. Engine scripts are in `Assets/TopDownEngine/Common/Scripts/`.

**Q: How do I make a character shoot?**
A: Add a `ProjectileWeapon` component to your character, configure it in the inspector, and call `WeaponInputStart()` to fire. The weapon handles projectile spawning, pooling, and rate of fire automatically.

**Q: When should I use the Character component?**
A: Use `Character` for any entity that moves and has abilities (player, enemies, NPCs). For static objects like turrets or traps, create custom classes that use individual TopDown Engine components (like `ProjectileWeapon`) without the full Character system.

**Q: How do I add game feel?**
A: Add an `MMF_Player` component, configure feedbacks in inspector (particles, sound, camera shake), then call `PlayFeedbacks()` in code.

**Q: What's the difference between MMSingleton and MMPersistentSingleton?**
A: MMSingleton is destroyed on scene change (use for LevelManager, GridManager). MMPersistentSingleton survives across scenes (use for GameManager, settings).

**Q: How do I listen to events?**
A: Implement `MMEventListener<EventType>`, call `this.MMEventStartListening<EventType>()` in OnEnable, and `StopListening` in OnDisable.

**Q: Why aren't my pooled objects working?**
A: Make sure the class inherits from `MMPoolableObject` (not MonoBehaviour) and call `base.OnDisable()` to return to pool.

---

Remember: **Discuss architecture options before coding. Wait for "Let's code" signal to execute.**
