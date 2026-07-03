using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "LevelConfig", menuName = "Game/Level Config")]
public class LevelConfig : ScriptableObject
{
    [System.Serializable]
    public class SpawnPoint
    {
        [SerializeField] public Vector3 position;
        [SerializeField] public string spawnPointName = "SpawnPoint";
        [SerializeField] public bool isActive = true;

        public SpawnPoint(Vector3 pos, string name = "SpawnPoint")
        {
            position = pos;
            spawnPointName = name;
            isActive = true;
        }
    }

    [System.Serializable]
    public class DifficultyScaling
    {
        [SerializeField] public int playerCount; // 2, 3, or 4 players
        [SerializeField] public float difficultyMultiplier = 1f; // 1.0 = normal, 1.5 = 50% harder
        [SerializeField] public float ingredientSpawnRate = 1f;
        [SerializeField] public float enemyHealthMultiplier = 1f;
        [SerializeField] public float enemyDamageMultiplier = 1f;
        [SerializeField] public int maxConcurrentEnemies = 5;
    }

    [System.Serializable]
    public class LevelData
    {
        [SerializeField] public string levelName;
        [SerializeField] public int levelId;
        [SerializeField] public float levelDuration = 300f; // seconds (5 minutes)
        [SerializeField] public int targetScore = 500;
        [TextArea(2, 4)]
        [SerializeField] public string description;

        [Header("Spawn Points")]
        [SerializeField] public SpawnPoint[] playerSpawnPoints = new SpawnPoint[4];
        [SerializeField] public SpawnPoint[] ingredientSpawnPoints = new SpawnPoint[8];
        [SerializeField] public SpawnPoint[] enemySpawnPoints = new SpawnPoint[6];

        [Header("Difficulty Scaling")]
        [SerializeField] public DifficultyScaling[] difficultyLevels = new DifficultyScaling[3];
    }

    [SerializeField] private LevelData[] levels = new LevelData[]
    {
        new LevelData
        {
            levelName = "Enchanted Library",
            levelId = 1,
            levelDuration = 300f,
            targetScore = 500,
            description = "A peaceful library filled with magical books and artifacts.",
            playerSpawnPoints = new SpawnPoint[]
            {
                new SpawnPoint(new Vector3(-5, 0, 0), "Spawn_1"),
                new SpawnPoint(new Vector3(5, 0, 0), "Spawn_2"),
                new SpawnPoint(new Vector3(0, 5, 0), "Spawn_3"),
                new SpawnPoint(new Vector3(0, -5, 0), "Spawn_4")
            },
            ingredientSpawnPoints = new SpawnPoint[]
            {
                new SpawnPoint(new Vector3(-3, 2, 0), "Ingredient_1"),
                new SpawnPoint(new Vector3(3, 2, 0), "Ingredient_2"),
                new SpawnPoint(new Vector3(-3, -2, 0), "Ingredient_3"),
                new SpawnPoint(new Vector3(3, -2, 0), "Ingredient_4"),
                new SpawnPoint(new Vector3(0, 0, 0), "Ingredient_5"),
                new SpawnPoint(new Vector3(-1, 3, 0), "Ingredient_6"),
                new SpawnPoint(new Vector3(1, 3, 0), "Ingredient_7"),
                new SpawnPoint(new Vector3(0, -4, 0), "Ingredient_8")
            },
            enemySpawnPoints = new SpawnPoint[]
            {
                new SpawnPoint(new Vector3(-7, 3, 0), "Enemy_1"),
                new SpawnPoint(new Vector3(7, 3, 0), "Enemy_2"),
                new SpawnPoint(new Vector3(-7, -3, 0), "Enemy_3"),
                new SpawnPoint(new Vector3(7, -3, 0), "Enemy_4"),
                new SpawnPoint(new Vector3(-5, 5, 0), "Enemy_5"),
                new SpawnPoint(new Vector3(5, 5, 0), "Enemy_6")
            },
            difficultyLevels = new DifficultyScaling[]
            {
                new DifficultyScaling { playerCount = 2, difficultyMultiplier = 1.5f, ingredientSpawnRate = 1.2f, enemyHealthMultiplier = 1.3f, enemyDamageMultiplier = 1.2f, maxConcurrentEnemies = 5 },
                new DifficultyScaling { playerCount = 3, difficultyMultiplier = 1.0f, ingredientSpawnRate = 1.0f, enemyHealthMultiplier = 1.0f, enemyDamageMultiplier = 1.0f, maxConcurrentEnemies = 6 },
                new DifficultyScaling { playerCount = 4, difficultyMultiplier = 0.8f, ingredientSpawnRate = 0.9f, enemyHealthMultiplier = 0.9f, enemyDamageMultiplier = 0.9f, maxConcurrentEnemies = 7 }
            }
        }
    };

    public int LevelCount => levels.Length;

    public LevelData GetLevel(int index)
    {
        if (index >= 0 && index < levels.Length)
            return levels[index];
        return null;
    }

    public LevelData GetLevelById(int levelId)
    {
        foreach (var level in levels)
        {
            if (level.levelId == levelId)
                return level;
        }
        return null;
    }

    public DifficultyScaling GetDifficultyScaling(LevelData level, int playerCount)
    {
        if (level == null || level.difficultyLevels == null)
            return null;

        foreach (var difficulty in level.difficultyLevels)
        {
            if (difficulty.playerCount == playerCount)
                return difficulty;
        }

        // Return default (3 players) if exact match not found
        foreach (var difficulty in level.difficultyLevels)
        {
            if (difficulty.playerCount == 3)
                return difficulty;
        }

        return level.difficultyLevels.Length > 0 ? level.difficultyLevels[0] : null;
    }

    private void OnValidate()
    {
        if (levels == null || levels.Length == 0)
        {
            Debug.LogWarning("LevelConfig has no levels defined!");
        }

        foreach (var level in levels)
        {
            level.levelDuration = Mathf.Max(10f, level.levelDuration);
            level.targetScore = Mathf.Max(0, level.targetScore);

            // Initialize spawn point arrays if null
            if (level.playerSpawnPoints == null)
                level.playerSpawnPoints = new SpawnPoint[4];
            if (level.ingredientSpawnPoints == null)
                level.ingredientSpawnPoints = new SpawnPoint[8];
            if (level.enemySpawnPoints == null)
                level.enemySpawnPoints = new SpawnPoint[6];
            if (level.difficultyLevels == null)
                level.difficultyLevels = new DifficultyScaling[3];

            // Validate difficulty scaling
            foreach (var difficulty in level.difficultyLevels)
            {
                difficulty.difficultyMultiplier = Mathf.Max(0.1f, difficulty.difficultyMultiplier);
                difficulty.ingredientSpawnRate = Mathf.Max(0.1f, difficulty.ingredientSpawnRate);
                difficulty.enemyHealthMultiplier = Mathf.Max(0.1f, difficulty.enemyHealthMultiplier);
                difficulty.enemyDamageMultiplier = Mathf.Max(0.1f, difficulty.enemyDamageMultiplier);
                difficulty.maxConcurrentEnemies = Mathf.Max(1, difficulty.maxConcurrentEnemies);
            }
        }
    }
}
