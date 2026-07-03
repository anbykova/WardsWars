# Development Guide

Step-by-step guide to developing features for Wand Wars: Potion Panic.

## Prerequisites

- Unity 6000.5.1f1 installed
- Project cloned and packages imported
- ConfigManager in BootScene
- InputManager configured

## Feature Development Workflow

### Phase 1: Plan & Setup

1. **Identify feature requirements**
   - What does the feature do?
   - What configs does it need?
   - Does it require input?
   - Does it sync over network?

2. **Create feature branch**
   ```bash
   git checkout develop
   git pull
   git checkout -b feature/spell-casting  # descriptive name
   ```

3. **Plan file structure**
   ```
   Scripts/Game/SpellSystem/
   ├── SpellCaster.cs         # Main spell logic
   ├── SpellEffect.cs         # Individual effect
   ├── SpellAnimator.cs       # Animation handling
   └── SpellNetworkSync.cs    # Network synchronization
   ```

### Phase 2: Add Configuration (if needed)

Example: Adding spell system configuration

1. **Check existing configs**
   - SpellConfig already exists with spell definitions
   - Check: `Assets/_Project/Scripts/Config/SpellConfig.cs`

2. **Extend if needed**
   ```csharp
   // If you need more spell properties:
   [System.Serializable]
   public class SpellData
   {
       // Existing fields...
       
       // New fields for your feature
       [SerializeField] public bool canChainToEnemies;
       [SerializeField] public int maxChainTargets;
       [SerializeField] public float chainRadius;
   }
   ```

3. **Update ConfigManager**
   ```csharp
   // Already done for SpellConfig
   [SerializeField] private SpellConfig _spellConfig;
   public SpellConfig Spells => _spellConfig;
   ```

4. **Update config assets**
   - Select `SpellConfig_Default.asset`
   - Set new properties in Inspector
   - Save (Ctrl+S)

### Phase 3: Implement Game Logic

Example: Implement spell casting

#### Step 1: Create MonoBehaviour

```csharp
using UnityEngine;
using WandWarsPotionPanic.Game;

namespace WandWarsPotionPanic.Game
{
    public class SpellCaster : MonoBehaviour
    {
        private float[] _spellCooldowns = new float[4];  // 4 spells
        private PlayerController _playerController;
        
        private void Start()
        {
            _playerController = GetComponent<PlayerController>();
            InitializeCooldowns();
        }
        
        private void Update()
        {
            UpdateCooldowns();
            HandleSpellInput();
        }
        
        private void HandleSpellInput()
        {
            // Check spell hotkeys via InputManager
            if (InputManager.Instance.IsLumosPressed())
                TryCastSpell(0);
            if (InputManager.Instance.IsProtego_Pressed())
                TryCastSpell(1);
            // etc.
        }
        
        public bool TryCastSpell(int spellId)
        {
            // Get spell from config
            SpellConfig.SpellData spell = 
                ConfigManager.Instance.Spells.GetSpellById(spellId);
            
            if (spell == null)
                return false;
            
            // Check cooldown
            if (_spellCooldowns[spellId] > 0)
                return false;  // On cooldown
            
            // Check ingredients
            if (!_playerController.HasIngredients(spell.requiredIngredientIds))
                return false;  // Missing ingredients
            
            // Cast spell
            CastSpell(spell);
            return true;
        }
        
        private void CastSpell(SpellConfig.SpellData spell)
        {
            // Play animation
            StartCoroutine(AnimateSpellCast(spell.castDuration));
            
            // Apply effect
            ApplySpellEffect(spell);
            
            // Set cooldown
            _spellCooldowns[spell.spellId] = spell.cooldown;
            
            // For networking: send RPC
            if (IsNetworkSpawned)
                CastSpellRpc(spell.spellId);
        }
        
        private void ApplySpellEffect(SpellConfig.SpellData spell)
        {
            switch (spell.spellName)
            {
                case "Lumos":
                    CreateLightEffect(spell.effectRadius, spell.effectDuration);
                    break;
                case "Protego":
                    CreateShield(spell.effectDuration);
                    break;
                // etc.
            }
        }
        
        private void InitializeCooldowns()
        {
            for (int i = 0; i < _spellCooldowns.Length; i++)
                _spellCooldowns[i] = 0;  // Ready immediately
        }
        
        private void UpdateCooldowns()
        {
            for (int i = 0; i < _spellCooldowns.Length; i++)
            {
                if (_spellCooldowns[i] > 0)
                    _spellCooldowns[i] -= Time.deltaTime;
            }
        }
    }
}
```

#### Step 2: Create Prefab

1. **Create GameObject** in scene
2. **Add SpellCaster component**
3. **Save as prefab:** `Assets/_Project/Prefabs/SpellCaster.prefab`
4. **Delete scene instance**

#### Step 3: Integrate with Player

```csharp
// In PlayerController.cs
public class PlayerController : MonoBehaviour
{
    private SpellCaster _spellCaster;
    
    private void Start()
    {
        _spellCaster = GetComponent<SpellCaster>();
    }
    
    public bool CastSpell(int spellId)
    {
        return _spellCaster.TryCastSpell(spellId);
    }
}
```

### Phase 4: Add Visual Effects

```csharp
public class SpellEffect : MonoBehaviour
{
    [SerializeField] private ParticleSystem _particleEffect;
    [SerializeField] private AudioClip _soundEffect;
    
    public void PlayEffect(Vector3 position, float duration)
    {
        // Position effect
        transform.position = position;
        
        // Play particles
        _particleEffect.Play();
        
        // Play audio
        AudioManager.Instance.PlaySound(_soundEffect);
        
        // Destroy after duration
        Destroy(gameObject, duration);
    }
}

// Usage in SpellCaster:
private void CreateLightEffect(float radius, float duration)
{
    GameObject effectObj = Instantiate(_spellEffectPrefab, transform.position, Quaternion.identity);
    SpellEffect effect = effectObj.GetComponent<SpellEffect>();
    effect.PlayEffect(transform.position, duration);
}
```

### Phase 5: Test Locally

1. **Open DevTestScene or Level_01**
2. **Attach SpellCaster to Player GameObject**
3. **Play mode (Ctrl+P)**
4. **Test spell casting with keybinds**
   - Press L, P, S, V to cast spells
   - Verify cooldowns work
   - Verify effects display

### Phase 6: Add Networking (if multiplayer feature)

```csharp
using Unity.Netcode;

public class SpellCaster : NetworkBehaviour
{
    [Rpc(SendTo.Everyone)]
    private void CastSpellRpc(int spellId)
    {
        // All clients execute this
        ApplySpellEffect(spellId);
    }
    
    public bool TryCastSpell(int spellId)
    {
        // Only owner checks cooldown and ingredients
        if (!IsOwner)
            return false;
        
        if (!CanCastSpell(spellId))
            return false;
        
        // Send RPC to all clients
        CastSpellRpc(spellId);
        return true;
    }
}
```

### Phase 7: Document Feature

Create documentation file: `Assets/_Project/Documentation/SPELL_SYSTEM.md`

```markdown
# Spell System Documentation

## Overview
Spells are special abilities that require ingredients to cast.

## Spells

### Lumos (L)
- **Cost:** 1 Moonstone Dust
- **Effect:** Illuminates 5 unit radius for 3 seconds
- **Cooldown:** 2 seconds

### Protego (P)
...

## Configuration
Edit `SpellConfig_Default.asset` to modify spell properties.

## Implementation
See `SpellCaster.cs` for casting logic.
```

### Phase 8: Commit & Create Pull Request

```bash
# Stage changes
git add Assets/_Project/Scripts/Game/SpellSystem/
git add Assets/_Project/Prefabs/
git add Assets/_Project/Documentation/SPELL_SYSTEM.md

# Commit with descriptive message
git commit -m "Add spell casting system with cooldowns and effects

- Implement SpellCaster component with 4 spells
- Add visual effects for each spell type
- Integrate with InputManager for spell hotkeys
- Add RPC support for network synchronization
- Create SpellEffect prefab with particles
- Document spell properties and usage"

# Push to feature branch
git push origin feature/spell-casting

# Create Pull Request on GitHub/GitLab
# Request review from team
```

## Common Development Tasks

### Adding New Input Action

1. **Open InputActions.inputactions** (double-click)
2. **Add action to Player action map**
   ```
   Action Name: "MyNewAction"
   Control Type: Value or Button
   Binding: Select key (e.g., F)
   ```
3. **Save InputActions file**
4. **Update InputManager.cs**
   ```csharp
   private InputAction _myNewAction;
   
   private void Start()
   {
       _myNewAction = _inputActions.Player.MyNewAction;
   }
   
   public bool IsMyNewActionPressed()
       => _myNewAction.WasPressedThisFrame();
   ```

### Adding New ScriptableObject Config

1. **Create new config class**
   ```csharp
   [CreateAssetMenu(menuName = "Game/Enemy Config")]
   public class EnemyConfig : ScriptableObject
   {
       [SerializeField] private EnemyData[] _enemies;
   }
   ```

2. **Add field to ConfigManager**
   ```csharp
   [SerializeField] private EnemyConfig _enemyConfig;
   public EnemyConfig Enemies => _enemyConfig;
   ```

3. **Create asset**
   ```
   Right-click in Project > Create Asset > Game > Enemy Config
   ```

4. **Assign to ConfigManager**
   - Select ConfigManager in Inspector
   - Drag config into field

### Adding New Scene

1. **File > New Scene > 2D Scene**
2. **Save to:** `Assets/_Project/Scenes/MyScene.unity`
3. **Add components:**
   ```
   + Camera (if not present)
   + Canvas (for UI)
   + Lights (for ambience)
   ```
4. **Add to Build Settings**
   ```
   File > Build Settings > Drag scene to list
   ```

### Creating Enemy Prefab

1. **Create GameObject** with:
   - Sprite Renderer (with enemy sprite)
   - Collider (CircleCollider2D)
   - Rigidbody2D (Body Type: Dynamic)
   - EnemyController script (your code)

2. **Save as prefab**
   ```
   Drag GameObject to Assets/_Project/Prefabs/Enemies/
   ```

3. **Spawn in level**
   ```csharp
   Instantiate(_enemyPrefab, spawnPosition, Quaternion.identity);
   ```

## Debugging Tips

### Using Console Logs

```csharp
// Log config values
Debug.Log($"Player speed: {ConfigManager.Instance.Player.MoveSpeed}");

// Log spell casting
Debug.Log($"Casting spell: {spell.spellName}");

// Log network state
Debug.Log($"Is networked: {GetComponent<NetworkObject>().IsSpawned}");
```

### Opening Console

```
Ctrl+` (or Cmd+` on Mac)
```

### Checking Object in Inspector

1. **Pause game** (click pause button)
2. **Click object** in Hierarchy
3. **View components** in Inspector
4. **Modify values** to test

### Test Scene Setup

Use `DevTestScene` for testing individual features:

1. **Create simple test scenario**
   - One player
   - Few enemies
   - Some ingredients

2. **Disable other systems**
   - Comment out networking code
   - Use ConfigManager locally

3. **Test until working**
   - Verify logic
   - Check performance
   - Test edge cases

## Performance Optimization

### Profile Your Code

1. **Window > Analysis > Profiler**
2. **Play game**
3. **Check CPU/Memory usage**
4. **Identify bottlenecks**

### Common Issues & Solutions

| Issue | Solution |
|-------|----------|
| Frequent frame drops | Enable object pooling for projectiles |
| High memory usage | Check for memory leaks (destroy unused objects) |
| Network desync | Verify RPC calls and ownership |
| Slow loading | Use AsyncLoad for scenes |

### Optimization Patterns

**Cache Values:**
```csharp
private float _moveSpeed;

private void Start()
{
    _moveSpeed = ConfigManager.Instance.Player.MoveSpeed;
}

private void Update()
{
    // Use cached value, not ConfigManager.Instance...
    transform.position += Vector3.right * _moveSpeed * Time.deltaTime;
}
```

**Use Object Pooling:**
```csharp
_projectilePool.Get();  // Reuse from pool
// ... use projectile ...
_projectilePool.Return(projectile);  // Return to pool
```

**Batch Updates:**
```csharp
// Instead of: Check each enemy every frame
private void Update()
{
    foreach (Enemy enemy in _allEnemies)
        enemy.Update();  // ✗ Inefficient
}

// Use: Update in fixed timestep
private void FixedUpdate()
{
    foreach (Enemy enemy in _activeEnemies)  // ✓ Only active ones
        enemy.Update();
}
```

## Testing Your Feature

### Unit Tests (Quick)

```csharp
[TestFixture]
public class SpellCasterTests
{
    [Test]
    public void TryCastSpell_WithValidSpell_ReturnsTrue()
    {
        // Arrange
        var caster = new GameObject().AddComponent<SpellCaster>();
        
        // Act
        bool result = caster.TryCastSpell(0);
        
        // Assert
        Assert.IsTrue(result);
    }
}
```

### Play Mode Tests (Integration)

```csharp
[UnityTest]
public IEnumerator SpellCasting_PlayEffect_AnimatesCorrectly()
{
    // Arrange
    var player = Instantiate(_playerPrefab);
    var spellCaster = player.GetComponent<SpellCaster>();
    
    // Act
    spellCaster.TryCastSpell(0);  // Cast Lumos
    yield return new WaitForSeconds(1f);
    
    // Assert
    Assert.That(player.GetComponentInChildren<SpellEffect>(), Is.Not.Null);
}
```

### Manual Testing Checklist

- [ ] Feature works in play mode
- [ ] No console errors or warnings
- [ ] Config values apply correctly
- [ ] Input responses work
- [ ] Effects display properly
- [ ] Performance is acceptable
- [ ] Code is documented
- [ ] Tests pass

## Getting Help

### Debugging Checklist

1. **Check console** for errors (Ctrl+`)
2. **Verify inspector** values are set
3. **Add debug logs** to trace execution
4. **Check configuration** is loaded
5. **Look at related systems** for conflicts

### Common Error Messages

| Error | Solution |
|-------|----------|
| "NullReferenceException: ConfigManager" | ConfigManager not in scene or not assigned |
| "InputAction not found" | Check InputActions.inputactions file |
| "Prefab not found" | Check path in code matches actual location |
| "RPC call failed" | NetworkObject not spawned or not owner |

### Resources

- **Unity Manual:** https://docs.unity.com/
- **Netcode Docs:** https://docs-multiplayer.unity3d.com/
- **Project Docs:** `Assets/_Project/Documentation/`

## Summary

1. **Plan** feature requirements
2. **Create branch** for feature
3. **Add configuration** if needed (ScriptableObjects)
4. **Implement logic** (MonoBehaviour scripts)
5. **Create prefabs** for reusable objects
6. **Test locally** in DevTestScene
7. **Add networking** if multiplayer feature
8. **Document** feature behavior
9. **Commit** with descriptive message
10. **Create pull request** for review

---

For architecture details, see **ARCHITECTURE.md**
For file organization, see **PROJECT_STRUCTURE.md**
For quick reference, see **PROJECT_CONTEXT.md**
