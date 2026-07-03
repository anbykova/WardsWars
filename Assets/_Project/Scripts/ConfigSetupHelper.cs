#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ConfigSetupHelper
{
    [MenuItem("Tools/Project Setup/Create Default Configs")]
    public static void CreateDefaultConfigs()
    {
        string configPath = "Assets/_Project/ScriptableObjects";
        
        // Create directory if it doesn't exist
        if (!Directory.Exists(configPath))
        {
            Directory.CreateDirectory(configPath);
        }

        // Create GameConfig
        CreateAsset<GameConfig>("GameConfig_Default", configPath);

        // Create PlayerConfig
        CreateAsset<PlayerConfig>("PlayerConfig_Default", configPath);

        // Create IngredientConfig
        CreateAsset<IngredientConfig>("IngredientConfig_Default", configPath);

        // Create SpellConfig
        CreateAsset<SpellConfig>("SpellConfig_Default", configPath);

        // Create LevelConfig
        CreateAsset<LevelConfig>("LevelConfig_Default", configPath);

        Debug.Log("✓ Default configs created successfully in " + configPath);
        AssetDatabase.Refresh();
    }

    private static void CreateAsset<T>(string assetName, string path) where T : ScriptableObject
    {
        string fullPath = Path.Combine(path, assetName + ".asset");

        // Check if already exists
        if (File.Exists(fullPath))
        {
            Debug.Log($"⚠ {assetName}.asset already exists, skipping...");
            return;
        }

        // Create instance
        T asset = ScriptableObject.CreateInstance<T>();
        if (asset == null)
        {
            Debug.LogError($"✗ Failed to create instance of {typeof(T).Name}");
            return;
        }

        // Save asset
        AssetDatabase.CreateAsset(asset, fullPath);
        Debug.Log($"✓ Created {assetName}.asset");
    }

    [MenuItem("Tools/Project Setup/Setup ConfigManager in Scene")]
    public static void SetupConfigManagerInScene()
    {
        // Find existing ConfigManager
        ConfigManager existingManager = Object.FindAnyObjectByType<ConfigManager>();
        if (existingManager != null)
        {
            Debug.Log("⚠ ConfigManager already exists in scene, skipping creation...");
            EditorGUIUtility.PingObject(existingManager.gameObject);
            return;
        }

        // Create GameObject
        GameObject configManagerGO = new GameObject("ConfigManager");
        ConfigManager configManager = configManagerGO.AddComponent<ConfigManager>();

        // Try to find configs
        GameConfig gameConfig = AssetDatabase.LoadAssetAtPath<GameConfig>(
            "Assets/_Project/ScriptableObjects/GameConfig_Default.asset");
        PlayerConfig playerConfig = AssetDatabase.LoadAssetAtPath<PlayerConfig>(
            "Assets/_Project/ScriptableObjects/PlayerConfig_Default.asset");
        IngredientConfig ingredientConfig = AssetDatabase.LoadAssetAtPath<IngredientConfig>(
            "Assets/_Project/ScriptableObjects/IngredientConfig_Default.asset");
        LevelConfig levelConfig = AssetDatabase.LoadAssetAtPath<LevelConfig>(
            "Assets/_Project/ScriptableObjects/LevelConfig_Default.asset");
        SpellConfig spellConfig = AssetDatabase.LoadAssetAtPath<SpellConfig>(
            "Assets/_Project/ScriptableObjects/SpellConfig_Default.asset");

        // Assign configs via reflection (since properties are private)
        var gameConfigField = typeof(ConfigManager).GetField("gameConfig", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var playerConfigField = typeof(ConfigManager).GetField("playerConfig", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var ingredientConfigField = typeof(ConfigManager).GetField("ingredientConfig", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var levelConfigField = typeof(ConfigManager).GetField("levelConfig", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var spellConfigField = typeof(ConfigManager).GetField("spellConfig", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        if (gameConfigField != null) gameConfigField.SetValue(configManager, gameConfig);
        if (playerConfigField != null) playerConfigField.SetValue(configManager, playerConfig);
        if (ingredientConfigField != null) ingredientConfigField.SetValue(configManager, ingredientConfig);
        if (levelConfigField != null) levelConfigField.SetValue(configManager, levelConfig);
        if (spellConfigField != null) spellConfigField.SetValue(configManager, spellConfig);

        // Mark dirty and save
        EditorUtility.SetDirty(configManager);
        EditorSceneManager.MarkSceneDirty(configManagerGO.scene);

        Debug.Log("✓ ConfigManager created and configured in scene");
        EditorGUIUtility.PingObject(configManagerGO);
    }
}
#endif
