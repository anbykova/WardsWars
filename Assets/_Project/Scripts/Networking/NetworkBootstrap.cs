using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace WandWarsPotionPanic.Networking
{
    /// <summary>
    /// Bootstrap script for initializing network sessions.
    /// Loads NetworkManager prefab and provides session management.
    /// </summary>
    public class NetworkBootstrap : MonoBehaviour
    {
        [SerializeField]
        private GameObject _networkManagerPrefab;

        private bool _sessionInitialized = false;

        private void Start()
        {
            // Ensure NetworkManager exists
            if (NetworkManager.Instance == null && _networkManagerPrefab != null)
            {
                Debug.Log("[NetworkBootstrap] Instantiating NetworkManager...");
                Instantiate(_networkManagerPrefab);
            }
        }

        /// <summary>
        /// Start a Host session (Server + Client)
        /// </summary>
        public void StartHostSession()
        {
            if (_sessionInitialized)
            {
                Debug.LogWarning("[NetworkBootstrap] Session already initialized!");
                return;
            }

            if (NetworkManager.Instance == null)
            {
                Debug.LogError("[NetworkBootstrap] NetworkManager not found!");
                return;
            }

            Debug.Log("[NetworkBootstrap] Starting Host session...");

            if (NetworkManager.Instance.StartHostSession())
            {
                _sessionInitialized = true;
                OnSessionStarted(SessionType.Host);
            }
            else
            {
                Debug.LogError("[NetworkBootstrap] Failed to start Host session");
            }
        }

        /// <summary>
        /// Start a Client session
        /// </summary>
        public void StartClientSession()
        {
            if (_sessionInitialized)
            {
                Debug.LogWarning("[NetworkBootstrap] Session already initialized!");
                return;
            }

            if (NetworkManager.Instance == null)
            {
                Debug.LogError("[NetworkBootstrap] NetworkManager not found!");
                return;
            }

            Debug.Log("[NetworkBootstrap] Starting Client session...");

            if (NetworkManager.Instance.StartClientSession())
            {
                _sessionInitialized = true;
                OnSessionStarted(SessionType.Client);
            }
            else
            {
                Debug.LogError("[NetworkBootstrap] Failed to start Client session");
            }
        }

        /// <summary>
        /// Shutdown network session
        /// </summary>
        public void Shutdown()
        {
            if (!_sessionInitialized)
            {
                Debug.LogWarning("[NetworkBootstrap] No session to shutdown");
                return;
            }

            Debug.Log("[NetworkBootstrap] Shutting down network session...");

            if (NetworkManager.Instance != null)
            {
                NetworkManager.Instance.Shutdown();
            }

            _sessionInitialized = false;
        }

        /// <summary>
        /// Load scene after network is ready
        /// </summary>
        public void LoadLevel(string sceneName)
        {
            if (!_sessionInitialized)
            {
                Debug.LogWarning("[NetworkBootstrap] Session not initialized!");
                return;
            }

            Debug.Log($"[NetworkBootstrap] Loading scene: {sceneName}");
            SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
        }

        private void OnSessionStarted(SessionType sessionType)
        {
            Debug.Log($"[NetworkBootstrap] Session started as {sessionType}");
            
            // Subscribe to disconnection
            NetworkManager.OnClientDisconnected += OnSessionEnded;
        }

        private void OnSessionEnded()
        {
            Debug.Log("[NetworkBootstrap] Session ended");
            _sessionInitialized = false;
            
            // Unsubscribe
            NetworkManager.OnClientDisconnected -= OnSessionEnded;
        }

        private void OnDestroy()
        {
            NetworkManager.OnClientDisconnected -= OnSessionEnded;
        }

        public enum SessionType
        {
            Host,
            Client,
            Server
        }
    }
}
