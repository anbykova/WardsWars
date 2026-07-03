# Architecture & Technical Design

This document is a summary of the project architecture. The canonical implementation contract lives in [Docs/Technical_Architecture.md](Technical_Architecture.md), while the networking authority model lives in [Docs/Networking_Authority_Model.md](Networking_Authority_Model.md).

## Documentation contract

- Use this file for a high-level overview.
- Use the canonical architecture doc for implementation-level rules.
- Keep this file aligned with the canonical document and the current implementation status in [IMPLEMENTATION_STATUS.md](IMPLEMENTATION_STATUS.md).

## Overview

This document explains the technical architecture, design decisions, and patterns used in Wand Wars: Potion Panic.

## Design Principles

1. **No Hardcoded Magic Numbers**
   - All game parameters externalized to ScriptableObjects
   - Accessible and editable in Inspector
   - Example: Player speed is `ConfigManager.Instance.Player.MoveSpeed`, not `4f`

2. **Centralized Configuration Management**
   - Single source of truth via ConfigManager singleton
   - All configs loaded at startup
   - Fail-safe with null checks and validation

3. **Separation of Concerns**
   - Config system separate from game logic
   - Input system separate from input handlers
   - UI separate from game mechanics

4. **Reusability Through Prefabs**
   - All reusable objects as prefabs
   - Prefabs stored in structured categories
   - Easy instantiation with `Instantiate(prefab)`

5. **Event-Driven Networking**
   - Events for game state changes
   - Network events synchronized across clients
   - Deterministic spell/ingredient effects

## Architecture Layers

```
┌─────────────────────────────────────────────┐
│           UI Layer (Presentation)            │
│  (MainMenuUI, HUD, LobbyUI, PauseMenuUI)    │
└─────────────────────────────────────────────┘
                      ↓
┌─────────────────────────────────────────────┐
│       Game Logic Layer (Domain)              │
│  (PlayerController, SpellCaster, GameState) │
└─────────────────────────────────────────────┘
                      ↓
┌─────────────────────────────────────────────┐
│   Networking Layer (Synchronization)        │
│  (NetworkManager, PlayerNetworkSync, RPCs)  │
└─────────────────────────────────────────────┘
                      ↓
┌─────────────────────────────────────────────┐
│    Foundation Layer (Services)               │
│  (ConfigManager, InputManager, AudioMgr)    │
└─────────────────────────────────────────────┘
```

## Configuration System Architecture

### ScriptableObject Pattern

```csharp
[CreateAssetMenu(menuName = "Game/Spell Config")]
public class SpellConfig : ScriptableObject
{
    [System.Serializable]
    public class SpellData
    {
        [SerializeField] public string spellName;
        [SerializeField] public int spellId;
        [SerializeField] public KeyCode activationKey;
        [SerializeField] public int requiredIngredientsCount;
        [SerializeField] public int[] requiredIngredientIds;
        [SerializeField] public float castDuration;
        [SerializeField] public float cooldown;
    }
    
    [SerializeField] private SpellData[] _spells = new SpellData[4];
    
    public SpellData GetSpellByKeyCode(KeyCode key) 
        => System.Array.Find(_spells, s => s.activationKey == key);
}
```

**Benefits:**
- ✅ Easily create new configurations through "Create Asset" menu
- ✅ Modify values in Inspector without recompiling
- ✅ Type-safe access through properties
- ✅ Version control friendly (binary assets with .meta files)

### ConfigManager Pattern (Singleton)

```csharp
public class ConfigManager : MonoBehaviour
{
    private static ConfigManager _instance;
    public static ConfigManager Instance => _instance;
    
    [SerializeField] private GameConfig _gameConfig;
    [SerializeField] private PlayerConfig _playerConfig;
    // ... other configs
    
    public GameConfig Game => _gameConfig;
    public PlayerConfig Player => _playerConfig;
    
    private void Awake()
    {
        if (_instance != null && _instance != this) 
            Destroy(gameObject);
        else
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }
}
```

**Pattern:** 
1. Singleton pattern ensures only one instance exists
2. `DontDestroyOnLoad` makes ConfigManager persist across scenes
3. Lazy-loaded configs in Inspector
4. Accessible globally via `ConfigManager.Instance`

### Creating New Configs

**Step 1:** Create ScriptableObject class
```csharp
[CreateAssetMenu(menuName = "Game/My Config")]
public class MyConfig : ScriptableObject { }
```

**Step 2:** Create asset through menu
```
Right-click > Create Asset > Game > My Config
```

**Step 3:** Add field to ConfigManager
```csharp
[SerializeField] private MyConfig _myConfig;
public MyConfig My => _myConfig;
```

**Step 4:** Assign in Inspector
```
Select ConfigManager > Drag config into field
```

**Step 5:** Use in code
```csharp
MyConfig config = ConfigManager.Instance.My;
```

## Input System Architecture

### InputActions File (InputActions.inputactions)

```
Player Action Map
├── Move          (WASD → Vector2)
├── Interact      (E → bool)
├── Throw         (G → bool)
├── Lumos         (L → bool)     [Spell 1]
├── Protego       (P → bool)     [Spell 2]
├── Stupefy       (S → bool)     [Spell 3]
├── Leviosa       (V → bool)     [Spell 4]
├── QTE_Up        (↑ → bool)     [Quick-Time Event]
├── QTE_Down      (↓ → bool)
├── QTE_Left      (← → bool)
└── QTE_Right     (→ → bool)
```

**Auto-generated:** Unity creates `InputActions` C# class automatically from `.inputactions` file

### InputManager Pattern

```csharp
public class InputManager : MonoBehaviour
{
    private InputActions _inputActions;
    private InputAction _moveAction;
    // Cache all actions
    
    private void Start()
    {
        _inputActions = new InputActions();
        _moveAction = _inputActions.Player.Move;
        _inputActions.Player.Enable();
    }
    
    public Vector2 GetMovement() => _moveAction.ReadValue<Vector2>();
    public bool IsInteractPressed() => 
        _inputActions.Player.Interact.WasPressedThisFrame();
}
```

**Pattern:**
1. Wraps auto-generated InputActions class
2. Provides convenient methods for input queries
3. Caches frequently accessed actions (performance optimization)
4. Singleton pattern ensures consistent access

## Game State Management

### Event-Driven Architecture (Future Implementation)

```csharp
// Event definitions
public class GameEvents
{
    public static System.Action<Player> OnPlayerJoined;
    public static System.Action<Player> OnPlayerDied;
    public static System.Action<Spell> OnSpellCasted;
    public static System.Action<Ingredient> OnIngredientCollected;
}

// Usage in Game Logic
public class PlayerController : MonoBehaviour
{
    public void Die()
    {
        GameEvents.OnPlayerDied?.Invoke(this);
    }
}

// Usage in UI
public class HUD : MonoBehaviour
{
    private void OnEnable()
    {
        GameEvents.OnIngredientCollected += UpdateIngredientUI;
    }
}
```

**Benefits:**
- Loose coupling between systems
- Easy to add new listeners without modifying source
- Networking: Events can be converted to RPCs

## Networking Architecture (Planned)

### Multiplayer Synchronization

```
Client 1                Server              Client 2
   │                      │                    │
   ├─ Local Input ──→ Input Events ──→ RPC ──→ ├─ Update Game State
   │                      │                    │
   ├─ Cast Spell ────→ Cast Event ────→ RPC ──→ ├─ Animate Spell
   │                      │                    │
   └─ Collect Item ──→ Inventory Event ──→ RPC → └─ Sync Inventory
```

### Network Ownership

**Player Objects:**
- NetworkObject on Player prefab
- Owned by specific player client
- Local input handled on owner
- State synchronized to other clients

**Shared Objects (Ingredients, Enemies):**
- Owned by host/server
- Spawned on all clients
- Authority decides despawn

### RPC Pattern

```csharp
[Rpc(SendTo.Everyone)]
private void CastSpellRpc(int spellId)
{
    Spell spell = ConfigManager.Instance.Spells.GetSpellById(spellId);
    // Animate spell on all clients
}
```

## Scene Loading Strategy

### Scene Hierarchy

```
BootScene (persistent)
├── ConfigManager (DontDestroyOnLoad)
├── InputManager (DontDestroyOnLoad)
└── GameBootstrap (initialization script)
    └── Loads Level_01 additively

Level_01 (gameplay)
├── Player Spawns (instantiate PlayerCharacter prefabs)
├── Enemy Spawns (instantiate enemy prefabs)
├── Ingredient Spawns (IngredientSpawner places items)
├── Camera
├── Lights
└── UI Canvas
```

### Scene Loading Code

```csharp
public class GameBootstrap : MonoBehaviour
{
    private void Start()
    {
        // ConfigManager and InputManager already exist
        LoadLevel(1); // Load Level_01 additively
    }
    
    private void LoadLevel(int levelIndex)
    {
        string sceneName = $"Level_{levelIndex:D2}";
        SceneManager.LoadScene(sceneName, LoadSceneMode.Additive);
    }
}
```

## Prefab Instantiation Pattern

### Player Spawning

```csharp
// In GameManager or LevelInitializer
public void SpawnPlayers(int playerCount)
{
    Vector3[] spawnPoints = GetSpawnPoints(playerCount);
    
    for (int i = 0; i < playerCount; i++)
    {
        Vector3 spawnPos = spawnPoints[i];
        GameObject playerObj = Instantiate(
            _playerPrefab, 
            spawnPos, 
            Quaternion.identity
        );
        
        PlayerController player = playerObj.GetComponent<PlayerController>();
        player.Initialize(playerId: i);
        
        // For networking: assign ownership
        if (playerObj.TryGetComponent<NetworkObject>(out var netObj))
            netObj.SpawnAsPlayerObject(playerId: i);
    }
}
```

## Performance Considerations

### Object Pooling

```csharp
public class ProjectilePool : MonoBehaviour
{
    [SerializeField] private Projectile _projectilePrefab;
    private Queue<Projectile> _pool = new();
    
    public Projectile Get()
    {
        if (_pool.Count > 0)
            return _pool.Dequeue();
        
        return Instantiate(_projectilePrefab);
    }
    
    public void Return(Projectile projectile)
    {
        projectile.gameObject.SetActive(false);
        _pool.Enqueue(projectile);
    }
}
```

**Why:** Spell projectiles and effects spawn frequently. Pooling avoids GC allocations.

### Caching Config Values

```csharp
// GOOD: Cache in Start()
private void Start()
{
    _moveSpeed = ConfigManager.Instance.Player.MoveSpeed;
}

private void Update()
{
    transform.position += Vector3.right * _moveSpeed * Time.deltaTime;
}

// BAD: Don't access ConfigManager every frame
private void Update()
{
    float speed = ConfigManager.Instance.Player.MoveSpeed;  // ✗
    transform.position += Vector3.right * speed * Time.deltaTime;
}
```

## Testing Strategy

### Unit Tests (Assets/_Project/Tests/)

```csharp
[TestFixture]
public class ConfigManagerTests
{
    [Test]
    public void GetSpellByKeyCode_ReturnCorrectSpell()
    {
        // Arrange
        var config = ScriptableObject.CreateInstance<SpellConfig>();
        
        // Act
        var spell = config.GetSpellByKeyCode(KeyCode.L);
        
        // Assert
        Assert.That(spell.spellName, Is.EqualTo("Lumos"));
    }
}
```

### Play Mode Testing

```csharp
[UnityTest]
public IEnumerator PlayerMovement_UpdatesPosition()
{
    // Arrange
    var player = Instantiate(_playerPrefab);
    var controller = player.GetComponent<PlayerController>();
    var startPos = player.transform.position;
    
    // Act
    yield return new WaitForSeconds(1f);
    
    // Assert
    Assert.That(player.transform.position, Is.Not.EqualTo(startPos));
}
```

## Code Style Guidelines

### Naming Conventions

```csharp
// Private fields: _camelCase
private int _playerCount;
private float _moveSpeed;

// Public properties: PascalCase
public int PlayerCount { get; set; }
public float MoveSpeed { get; set; }

// Constants: UPPER_SNAKE_CASE
private const float MAX_SPEED = 10f;
private const int MIN_PLAYERS = 2;

// Methods: PascalCase
public void CastSpell() { }
public bool TryCollectIngredient() { }
```

### Comments & Documentation

```csharp
/// <summary>
/// Casts a spell by ID and applies its effect to nearby enemies.
/// </summary>
/// <param name="spellId">The spell ID from SpellConfig</param>
/// <returns>true if spell was cast successfully, false if on cooldown</returns>
public bool CastSpell(int spellId)
{
    // Find spell in config
    SpellConfig.SpellData spell = 
        ConfigManager.Instance.Spells.GetSpellById(spellId);
    
    if (spell == null)
        return false;  // Spell not found
    
    // TODO: Check cooldown before casting
    // FIXME: Animation duration doesn't match config
    
    // Apply effect
    ApplySpellEffect(spell);
    return true;
}
```

## Dependency Injection (Future)

For complex systems, consider DI container:

```csharp
// Instead of:
public class GameManager : MonoBehaviour
{
    private ConfigManager _config;
    private InputManager _input;
    
    private void Start()
    {
        _config = ConfigManager.Instance;
        _input = InputManager.Instance;
    }
}

// Use:
public class GameManager : MonoBehaviour
{
    [SerializeField] private ConfigManager _config;
    [SerializeField] private InputManager _input;
    // Dependencies injected in Inspector
}
```

## Summary of Key Patterns

| Pattern | Usage | Benefit |
|---------|-------|---------|
| **Singleton** | ConfigManager, InputManager | Single access point |
| **ScriptableObject** | All configs | Inspector editable |
| **Prefab Pattern** | Player, Enemies, UI | Reusable objects |
| **Event Pattern** | Game state changes | Loose coupling |
| **Object Pooling** | Projectiles, effects | Performance |
| **Factory Pattern** | (Future) Create enemies | Flexible creation |
| **State Machine** | (Future) Player states | Clear behavior |

---

For implementation details:
- **PROJECT_STRUCTURE.md** - File organization
- **DEVELOPMENT_GUIDE.md** - Step-by-step guide
- **Assets/_Project/Documentation/** - In-engine docs
