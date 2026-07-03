using UnityEngine;

/// <summary>
/// Example script showing how to use SpellConfig and LevelConfig in game code.
/// Demonstrates reading spell configurations and level difficulty scaling.
/// </summary>
public class GameManagerExample : MonoBehaviour
{
    private int _currentLevelId = 1;
    private int _playerCount = 3;
    private LevelConfig.DifficultyScaling _currentDifficulty;

    private void Start()
    {
        InitializeLevel();
    }

    private void InitializeLevel()
    {
        ConfigManager configManager = ConfigManager.Instance;
        
        if (configManager == null)
        {
            Debug.LogError("ConfigManager not initialized!");
            return;
        }

        // Load level config
        LevelConfig levelConfig = configManager.Levels;
        if (levelConfig == null)
        {
            Debug.LogError("LevelConfig not available!");
            return;
        }

        LevelConfig.LevelData currentLevel = levelConfig.GetLevelById(_currentLevelId);
        if (currentLevel == null)
        {
            Debug.LogWarning($"Level {_currentLevelId} not found, using first level");
            currentLevel = levelConfig.GetLevel(0);
        }

        // Get difficulty scaling based on player count
        _currentDifficulty = levelConfig.GetDifficultyScaling(currentLevel, _playerCount);

        if (_currentDifficulty != null)
        {
            Debug.Log($"Level initialized for {_playerCount} players");
            Debug.Log($"  Difficulty Multiplier: {_currentDifficulty.difficultyMultiplier}");
            Debug.Log($"  Enemy Health Multiplier: {_currentDifficulty.enemyHealthMultiplier}");
            Debug.Log($"  Max Concurrent Enemies: {_currentDifficulty.maxConcurrentEnemies}");
        }

        // Setup spawn points
        SetupSpawnPoints(currentLevel);

        // Read game rules from GameConfig
        ReadGameRules(configManager.Game);
    }

    private void SetupSpawnPoints(LevelConfig.LevelData level)
    {
        Debug.Log($"Setting up spawn points for level: {level.levelName}");

        // Player spawn points
        Debug.Log("Player Spawn Points:");
        foreach (var spawnPoint in level.playerSpawnPoints)
        {
            if (spawnPoint != null && spawnPoint.isActive)
            {
                Debug.Log($"  {spawnPoint.spawnPointName} at {spawnPoint.position}");
                // Instantiate player at this position
            }
        }

        // Ingredient spawn points
        Debug.Log("Ingredient Spawn Points:");
        foreach (var spawnPoint in level.ingredientSpawnPoints)
        {
            if (spawnPoint != null && spawnPoint.isActive)
            {
                Debug.Log($"  {spawnPoint.spawnPointName} at {spawnPoint.position}");
                // Setup ingredient spawner at this position
            }
        }
    }

    private void ReadGameRules(GameConfig gameConfig)
    {
        if (gameConfig == null) return;

        Debug.Log("Game Rules:");
        Debug.Log($"  Min Players: {gameConfig.MinPlayers}");
        Debug.Log($"  Max Players: {gameConfig.MaxPlayers}");
        Debug.Log($"  Player Lives: {gameConfig.PlayerLives}");
        Debug.Log($"  Cauldron Required Ingredients: {gameConfig.CauldronRequiredIngredients}");
        Debug.Log($"  Round Duration: {gameConfig.RoundDuration} seconds");
    }

    public void CastSpell(KeyCode spellKey)
    {
        SpellConfig spellConfig = ConfigManager.Instance?.Spells;
        if (spellConfig == null)
        {
            Debug.LogError("SpellConfig not available!");
            return;
        }

        SpellConfig.SpellData spell = spellConfig.GetSpellByKeyCode(spellKey);
        if (spell != null)
        {
            Debug.Log($"Casting spell: {spell.spellName}");
            Debug.Log($"  Cast Duration: {spell.castDuration}s");
            Debug.Log($"  Cooldown: {spell.cooldown}s");
            Debug.Log($"  Effect Radius: {spell.effectRadius}");
            Debug.Log($"  Effect Duration: {spell.effectDuration}s");
            Debug.Log($"  Required Ingredients: {spell.requiredIngredientsCount}");
            
            // TODO: Implement spell casting logic
        }
        else
        {
            Debug.LogWarning($"No spell bound to key {spellKey}");
        }
    }

    public void DisplayIngredients()
    {
        IngredientConfig ingredientConfig = ConfigManager.Instance?.Ingredients;
        if (ingredientConfig == null)
        {
            Debug.LogError("IngredientConfig not available!");
            return;
        }

        Debug.Log("Available Ingredients:");
        for (int i = 0; i < ingredientConfig.IngredientCount; i++)
        {
            var ingredient = ingredientConfig.GetIngredient(i);
            if (ingredient != null)
            {
                Debug.Log($"  {ingredient.ingredientName} (ID: {ingredient.id})");
                Debug.Log($"    Weight: {ingredient.weight}");
                Debug.Log($"    Spawn Probability: {ingredient.spawnProbability}");
            }
        }
    }

    public float GetEnemyHealthMultiplier()
    {
        if (_currentDifficulty != null)
        {
            return _currentDifficulty.enemyHealthMultiplier;
        }
        return 1f;
    }

    public int GetMaxConcurrentEnemies()
    {
        if (_currentDifficulty != null)
        {
            return _currentDifficulty.maxConcurrentEnemies;
        }
        return 5;
    }
}
