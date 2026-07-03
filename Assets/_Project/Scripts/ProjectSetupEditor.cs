#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ProjectSetupEditor
{
    [MenuItem("Tools/Project Setup/Run")]
    public static void Run()
    {
        SetupURPPipeline();
        
        var projectRoot = Application.dataPath + "/_Project";
        Directory.CreateDirectory(projectRoot + "/Scripts");
        Directory.CreateDirectory(projectRoot + "/Prefabs");
        Directory.CreateDirectory(projectRoot + "/Scenes");
        Directory.CreateDirectory(projectRoot + "/ScriptableObjects");
        Directory.CreateDirectory(projectRoot + "/Art");
        Directory.CreateDirectory(projectRoot + "/UI");
        Directory.CreateDirectory(projectRoot + "/Networking");
        Directory.CreateDirectory(projectRoot + "/Audio");
        Directory.CreateDirectory(projectRoot + "/Tests");
        Directory.CreateDirectory(projectRoot + "/Input");
        Directory.CreateDirectory(projectRoot + "/Scripts/Config");
        Directory.CreateDirectory(projectRoot + "/Documentation");

        // URP and other packages should be managed via Unity Package Manager to avoid version conflicts in Unity 6

        var sceneNames = new[]
        {
            "BootScene",
            "MainMenuScene",
            "LobbyScene",
            "Level_01_Library",
            "Level_02_Dungeon",
            "Level_03_Stairs"
        };

        var scenes = new List<EditorBuildSettingsScene>();
        foreach (var sceneName in sceneNames)
        {
            var scenePath = $"Assets/_Project/Scenes/{sceneName}.unity";
            if (!File.Exists(scenePath))
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
                EditorSceneManager.SaveScene(scene, scenePath);
            }

            scenes.Add(new EditorBuildSettingsScene(scenePath, true));
        }

        EditorBuildSettings.scenes = scenes.ToArray();

        var bootScenePath = "Assets/_Project/Scenes/BootScene.unity";
        var bootScene = EditorSceneManager.OpenScene(bootScenePath, OpenSceneMode.Single);
        var bootstrapGo = new GameObject("GameBootstrap");
        bootstrapGo.AddComponent<GameBootstrap>();

        var mainCamera = Camera.main;
        if (mainCamera == null)
        {
            var cameraGo = new GameObject("Main Camera");
            var camera = cameraGo.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5f;
            camera.backgroundColor = Color.black;
            cameraGo.tag = "MainCamera";
        }
        else
        {
            mainCamera.orthographic = true;
            mainCamera.orthographicSize = 5f;
            mainCamera.backgroundColor = Color.black;
        }

        EditorSceneManager.SaveScene(bootScene, bootScenePath);

        var bootstrapScriptPath = "Assets/_Project/Scripts/GameBootstrap.cs";
        if (!File.Exists(bootstrapScriptPath))
        {
            File.WriteAllText(bootstrapScriptPath, "using UnityEngine;\nusing UnityEngine.SceneManagement;\n\npublic class GameBootstrap : MonoBehaviour\n{\n    [SerializeField] private string nextScene = \"MainMenuScene\";\n\n    private void Start()\n    {\n        SceneManager.LoadScene(nextScene);\n    }\n}\n");
        }

        // Create prefabs automatically
        WandWarsPotionPanic.Networking.NetworkManagerSetupHelper.CreatePlayerPrefab();
        WandWarsPotionPanic.Networking.NetworkManagerSetupHelper.CreateNetworkManagerPrefab();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Project setup completed.");
    }



    private static void SetupURPPipeline()
    {
        try
        {
            string settingsPath = "Assets/_Project/ScriptableObjects";
            Directory.CreateDirectory(settingsPath);

            string urpAssetPath = settingsPath + "/WandWarsURPAsset.asset";
            string rendererPath = settingsPath + "/WandWars2DRendererData.asset";

            var renderer2D = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.Universal.Renderer2DData>(rendererPath);
            if (renderer2D == null)
            {
                renderer2D = ScriptableObject.CreateInstance<UnityEngine.Rendering.Universal.Renderer2DData>();
                AssetDatabase.CreateAsset(renderer2D, rendererPath);
                Debug.Log($"✓ Created 2D Renderer Data at: {rendererPath}");
            }

            var urpAsset = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset>(urpAssetPath);
            if (urpAsset == null)
            {
                urpAsset = ScriptableObject.CreateInstance<UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset>();
                AssetDatabase.CreateAsset(urpAsset, urpAssetPath);
                Debug.Log($"✓ Created URP Asset at: {urpAssetPath}");
            }

            // Assign renderer to URP asset via SerializedObject
            SerializedObject serializedURP = new SerializedObject(urpAsset);
            SerializedProperty rendererDataList = serializedURP.FindProperty("m_RendererDataList");
            if (rendererDataList != null)
            {
                rendererDataList.arraySize = 1;
                rendererDataList.GetArrayElementAtIndex(0).objectReferenceValue = renderer2D;
            }

            SerializedProperty defaultRendererIndex = serializedURP.FindProperty("m_DefaultRendererIndex");
            if (defaultRendererIndex != null)
            {
                defaultRendererIndex.intValue = 0;
            }

            serializedURP.ApplyModifiedProperties();
            EditorUtility.SetDirty(urpAsset);

            // Assign as Active Render Pipeline
            UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline = urpAsset;
            
            #pragma warning disable 0618
            UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline = urpAsset;
            #pragma warning restore 0618

            Debug.Log("✓ URP 2D Render Pipeline configured as Active Render Pipeline!");
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning("Could not automatically configure URP: " + ex.Message +
                           "\nPlease manually create and assign a URP Asset in Project Settings > Graphics");
        }
    }
}
#endif

