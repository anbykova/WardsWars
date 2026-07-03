using UnityEngine;

/// <summary>
/// Singleton manager for accessing all game configurations.
/// Initialize in early startup scene and access via ConfigManager.Instance.
/// </summary>
public class ConfigManager : MonoBehaviour
{
    [SerializeField] private GameConfig gameConfig;
    [SerializeField] private PlayerConfig playerConfig;
    [SerializeField] private IngredientConfig ingredientConfig;
    [SerializeField] private LevelConfig levelConfig;
    [SerializeField] private SpellConfig spellConfig;

    private static ConfigManager _instance;

    public static ConfigManager Instance
    {
        get
        {
            if (_instance == null)
            {
                Debug.LogError("ConfigManager not found in scene! Make sure it's instantiated before accessing configs.");
            }
            return _instance;
        }
    }

    // Read-only properties
    public GameConfig Game => gameConfig;
    public PlayerConfig Player => playerConfig;
    public IngredientConfig Ingredients => ingredientConfig;
    public LevelConfig Levels => levelConfig;
    public SpellConfig Spells => spellConfig;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);

        ValidateConfigs();
    }

    private void ValidateConfigs()
    {
        if (gameConfig == null)
            Debug.LogError("GameConfig is not assigned in ConfigManager!");
        if (playerConfig == null)
            Debug.LogError("PlayerConfig is not assigned in ConfigManager!");
        if (ingredientConfig == null)
            Debug.LogError("IngredientConfig is not assigned in ConfigManager!");
        if (levelConfig == null)
            Debug.LogError("LevelConfig is not assigned in ConfigManager!");
        if (spellConfig == null)
            Debug.LogError("SpellConfig is not assigned in ConfigManager!");

        Debug.Log("✓ ConfigManager initialized with all configs");
    }

    /// <summary>
    /// Load configs from Resources folder (useful for testing)
    /// </summary>
    public void LoadConfigsFromResources()
    {
        if (gameConfig == null)
            gameConfig = Resources.Load<GameConfig>("Configs/GameConfig");
        if (playerConfig == null)
            playerConfig = Resources.Load<PlayerConfig>("Configs/PlayerConfig");
        if (ingredientConfig == null)
            ingredientConfig = Resources.Load<IngredientConfig>("Configs/IngredientConfig");
        if (levelConfig == null)
            levelConfig = Resources.Load<LevelConfig>("Configs/LevelConfig");
        if (spellConfig == null)
            spellConfig = Resources.Load<SpellConfig>("Configs/SpellConfig");

        ValidateConfigs();
    }
}
