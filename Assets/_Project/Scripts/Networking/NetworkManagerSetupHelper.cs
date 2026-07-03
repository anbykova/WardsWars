using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Netcode.Components;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace WandWarsPotionPanic.Networking
{
    /// <summary>
    /// Editor helper to create and configure NetworkManager prefab.
    /// </summary>
    public class NetworkManagerSetupHelper
    {
#if UNITY_EDITOR
        [MenuItem("Tools/Project Setup/Create Player Prefab")]
        public static GameObject CreatePlayerPrefab()
        {
            Debug.Log("[NetworkManagerSetupHelper] Creating PlayerCharacter prefab...");
            
            // Create root GameObject
            GameObject playerObj = new GameObject("PlayerCharacter");
            
            // Add SpriteRenderer
            var sr = playerObj.AddComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
            sr.color = Color.red; // Default to Red Player placeholder
            sr.sortingOrder = 0;
            
            // Add Animator
            playerObj.AddComponent<Animator>();
            
            // Add Rigidbody2D
            var rb = playerObj.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f; // Top-down game, no gravity!
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            
            // Add CapsuleCollider2D for feet
            var col = playerObj.AddComponent<CapsuleCollider2D>();
            col.size = new Vector2(0.8f, 0.4f);
            col.offset = new Vector2(0f, -0.4f);
            
            // Add NetworkObject
            playerObj.AddComponent<NetworkObject>();
            
            // Add NetworkTransform
            playerObj.AddComponent<NetworkTransform>();
            
            // Add PlayerController placeholder
            playerObj.AddComponent<PlayerController>();
            
            // Add NetworkPlayerSync
            playerObj.AddComponent<NetworkPlayerSync>();
            
            // Save prefab to Assets folder
            string prefabDir = "Assets/_Project/Prefabs/Player";
            System.IO.Directory.CreateDirectory(prefabDir);
            
            string prefabPath = prefabDir + "/PlayerCharacter.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(playerObj, prefabPath);
            Debug.Log($"[NetworkManagerSetupHelper] PlayerCharacter prefab saved to {prefabPath}");
            
            // Delete scene instance
            UnityEngine.Object.DestroyImmediate(playerObj);
            
            return prefab;
        }

        [MenuItem("Tools/Project Setup/Create NetworkManager Prefab")]
        public static void CreateNetworkManagerPrefab()
        {
            Debug.Log("[NetworkManagerSetupHelper] Creating NetworkManager prefab...");

            // Create root GameObject
            GameObject networkManagerObj = new GameObject("NetworkManager");

            // Add Netcode NetworkManager component
            var networkManager = networkManagerObj.AddComponent<Unity.Netcode.NetworkManager>();
            Debug.Log("[NetworkManagerSetupHelper] Added NetworkManager component");

            // Add UnityTransport component
            var transport = networkManagerObj.AddComponent<UnityTransport>();
            Debug.Log("[NetworkManagerSetupHelper] Added UnityTransport component");

            // Add our custom NetworkManager component (wrapper)
            networkManagerObj.AddComponent<NetworkManager>();
            Debug.Log("[NetworkManagerSetupHelper] Added NetworkManager wrapper component");

            // Configure NetworkManager
            networkManager.NetworkConfig = new NetworkConfig();
            
            // Add Player prefab to network prefabs
            string playerPrefabPath = "Assets/_Project/Prefabs/Player/PlayerCharacter.prefab";
            var playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(playerPrefabPath);
            
            if (playerPrefab != null)
            {
                var networkPrefab = new NetworkPrefab
                {
                    Prefab = playerPrefab
                };
                networkManager.NetworkConfig.Prefabs.Add(networkPrefab);
                Debug.Log("[NetworkManagerSetupHelper] Added PlayerCharacter prefab to Network Prefabs");
            }
            else
            {
                Debug.LogWarning($"[NetworkManagerSetupHelper] Player prefab not found at {playerPrefabPath}");
                Debug.Log("[NetworkManagerSetupHelper] Manual setup required: Drag Player prefab to NetworkConfig > Network Prefabs");
            }

            // Configure transport
            transport.SetConnectionData("127.0.0.1", 7777);
            Debug.Log("[NetworkManagerSetupHelper] Configured UnityTransport (localhost:7777)");

            // Save prefab to Assets folder
            string prefabPath = "Assets/_Project/Prefabs/Managers/NetworkManager.prefab";
            
            // Create directory if needed
            System.IO.Directory.CreateDirectory("Assets/_Project/Prefabs/Managers");
            
            PrefabUtility.SaveAsPrefabAsset(networkManagerObj, prefabPath);
            Debug.Log($"[NetworkManagerSetupHelper] NetworkManager prefab saved to {prefabPath}");

            // Delete scene instance
            UnityEngine.Object.DestroyImmediate(networkManagerObj);
            
            // Load prefab for verification
            var savedPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (savedPrefab != null)
            {
                Debug.Log("[NetworkManagerSetupHelper] NetworkManager prefab created successfully!");
                EditorGUIUtility.PingObject(savedPrefab);
            }
        }

        [MenuItem("Tools/Project Setup/Setup NetworkManager in Scene")]
        public static void SetupNetworkManagerInScene()
        {
            Debug.Log("[NetworkManagerSetupHelper] Setting up NetworkManager in scene...");

            // Check if already exists
            if (NetworkManager.Instance != null)
            {
                Debug.LogWarning("[NetworkManagerSetupHelper] NetworkManager already exists in scene!");
                return;
            }

            // Load NetworkManager prefab
            string prefabPath = "Assets/_Project/Prefabs/Managers/NetworkManager.prefab";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);

            if (prefab == null)
            {
                Debug.LogError($"[NetworkManagerSetupHelper] NetworkManager prefab not found at {prefabPath}");
                Debug.Log("[NetworkManagerSetupHelper] Create it first using: Tools > Project Setup > Create NetworkManager Prefab");
                return;
            }

            // Instantiate in scene
            var instance = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
            Debug.Log("[NetworkManagerSetupHelper] NetworkManager instantiated in scene");

            // Mark scene dirty
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            
            Debug.Log("[NetworkManagerSetupHelper] NetworkManager setup complete!");
            EditorGUIUtility.PingObject(instance);
        }

        [MenuItem("Tools/Project Setup/Configure Network Transport")]
        public static void ConfigureNetworkTransport()
        {
            Debug.Log("[NetworkManagerSetupHelper] Configuring Network Transport...");

            var networkManager = FindObjectOfType<NetworkManager>();
            if (networkManager == null)
            {
                Debug.LogError("[NetworkManagerSetupHelper] NetworkManager not found in scene!");
                return;
            }

            var transport = networkManager.GetComponent<UnityTransport>();
            if (transport == null)
            {
                Debug.LogError("[NetworkManagerSetupHelper] UnityTransport not found on NetworkManager!");
                return;
            }

            // Default settings for local testing
            transport.SetConnectionData("127.0.0.1", 7777);
            Debug.Log("[NetworkManagerSetupHelper] Transport configured: 127.0.0.1:7777");

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log("[NetworkManagerSetupHelper] Transport configuration saved!");
        }

        [MenuItem("Tools/Project Setup/Verify Network Setup")]
        public static void VerifyNetworkSetup()
        {
            Debug.Log("════════════════════════════════════════════════════════");
            Debug.Log("[NetworkManagerSetupHelper] Verifying Network Setup");
            Debug.Log("════════════════════════════════════════════════════════");

            // Check NetworkManager component
            var networkManagerComponent = FindObjectOfType<NetworkManager>();
            if (networkManagerComponent != null)
            {
                Debug.Log("✓ NetworkManager component found in scene");
            }
            else
            {
                Debug.LogError("✗ NetworkManager component not found in scene");
            }

            // Check Netcode NetworkManager
            var netcodeManager = FindObjectOfType<Unity.Netcode.NetworkManager>();
            if (netcodeManager != null)
            {
                Debug.Log("✓ Netcode NetworkManager found");
                Debug.Log($"  - Listening: {netcodeManager.IsListening}");
                Debug.Log($"  - Host: {netcodeManager.IsHost}");
                Debug.Log($"  - Client: {netcodeManager.IsClient}");
            }
            else
            {
                Debug.LogError("✗ Netcode NetworkManager not found");
            }

            // Check UnityTransport
            var transport = FindObjectOfType<UnityTransport>();
            if (transport != null)
            {
                Debug.Log("✓ UnityTransport found");
            }
            else
            {
                Debug.LogError("✗ UnityTransport not found");
            }

            // Check NetworkManager prefab
            string prefabPath = "Assets/_Project/Prefabs/Managers/NetworkManager.prefab";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab != null)
            {
                Debug.Log("✓ NetworkManager prefab exists");
            }
            else
            {
                Debug.LogWarning("⚠ NetworkManager prefab not found (optional for manual setup)");
            }

            // Check for Player prefab in Network Prefabs
            if (netcodeManager != null && netcodeManager.NetworkConfig != null)
            {
                if (netcodeManager.NetworkConfig.Prefabs != null && 
                    netcodeManager.NetworkConfig.Prefabs.Prefabs != null && 
                    netcodeManager.NetworkConfig.Prefabs.Prefabs.Count > 0)
                {
                    Debug.Log($"✓ Network Prefabs configured ({netcodeManager.NetworkConfig.Prefabs.Prefabs.Count} prefabs)");
                    foreach (var prefabConfig in netcodeManager.NetworkConfig.Prefabs.Prefabs)
                    {
                        Debug.Log($"  - {prefabConfig.Prefab.name}");
                    }
                }
                else
                {
                    Debug.LogWarning("⚠ No Network Prefabs configured");
                }
            }

            Debug.Log("════════════════════════════════════════════════════════");
        }

        // Find object helper
        private static T FindObjectOfType<T>() where T : Component
        {
            var objects = GameObject.FindObjectsOfType<T>();
            return objects.Length > 0 ? objects[0] : null;
        }

        // Import EditorSceneManager
        private static void ImportEditorSceneManager()
        {
#if UNITY_EDITOR
            // Already imported via using UnityEditor;
#endif
        }
#endif
    }
}
