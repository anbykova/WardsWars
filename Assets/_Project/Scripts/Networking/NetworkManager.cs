using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using System;
using System.Collections.Generic;

namespace WandWarsPotionPanic.Networking
{
    /// <summary>
    /// Singleton NetworkManager handling host/client initialization and lifecycle.
    /// Persists across scenes using DontDestroyOnLoad.
    /// </summary>
    public class NetworkManager : MonoBehaviour
    {
        private static NetworkManager _instance;
        public static NetworkManager Instance => _instance;

        private Unity.Netcode.NetworkManager _networkManager;
        private UnityTransport _transport;
        private bool _isRunning = false;

        // Events for connection lifecycle
        public static event Action OnHostStarted;
        public static event Action OnClientConnected;
        public static event Action OnClientDisconnected;
        public static event Action<ulong> OnPlayerSpawned;

        private void Awake()
        {
            // Singleton pattern
            if (_instance != null && _instance != this)
            {
                Debug.LogWarning("NetworkManager already exists. Destroying duplicate.");
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);

            // Get Netcode NetworkManager component
            _networkManager = GetComponent<Unity.Netcode.NetworkManager>();
            if (_networkManager == null)
            {
                Debug.LogError("NetworkManager component not found on this GameObject!");
                return;
            }

            // Get UnityTransport component
            _transport = GetComponent<UnityTransport>();
            if (_transport == null)
            {
                Debug.LogError("UnityTransport component not found on this GameObject!");
                return;
            }

            // Subscribe to Netcode events
            _networkManager.OnClientConnectedCallback += OnClientConnected_Internal;
            _networkManager.OnClientDisconnectCallback += OnClientDisconnect_Internal;
            _networkManager.OnServerStarted += OnServer_Started;
        }

        private void OnDestroy()
        {
            if (_networkManager != null)
            {
                _networkManager.OnClientConnectedCallback -= OnClientConnected_Internal;
                _networkManager.OnClientDisconnectCallback -= OnClientDisconnect_Internal;
                _networkManager.OnServerStarted -= OnServer_Started;
            }
        }

        /// <summary>
        /// Start as Host (Server + Client)
        /// </summary>
        public bool StartHostSession()
        {
            if (_isRunning)
            {
                Debug.LogWarning("Network session already running!");
                return false;
            }

            Debug.Log("[NetworkManager] Starting Host session...");

            if (!_networkManager.StartHost())
            {
                Debug.LogError("[NetworkManager] Failed to start Host!");
                return false;
            }

            _isRunning = true;
            Debug.Log("[NetworkManager] Host started successfully");
            return true;
        }

        /// <summary>
        /// Start as Client
        /// </summary>
        public bool StartClientSession()
        {
            if (_isRunning)
            {
                Debug.LogWarning("Network session already running!");
                return false;
            }

            Debug.Log("[NetworkManager] Starting Client session...");

            if (!_networkManager.StartClient())
            {
                Debug.LogError("[NetworkManager] Failed to start Client!");
                return false;
            }

            _isRunning = true;
            Debug.Log("[NetworkManager] Client started successfully");
            return true;
        }

        /// <summary>
        /// Start as Server only (for dedicated server)
        /// </summary>
        public bool StartServerSession()
        {
            if (_isRunning)
            {
                Debug.LogWarning("Network session already running!");
                return false;
            }

            Debug.Log("[NetworkManager] Starting Server session...");

            if (!_networkManager.StartServer())
            {
                Debug.LogError("[NetworkManager] Failed to start Server!");
                return false;
            }

            _isRunning = true;
            Debug.Log("[NetworkManager] Server started successfully");
            return true;
        }

        /// <summary>
        /// Shutdown network session
        /// </summary>
        public void Shutdown()
        {
            if (!_isRunning)
            {
                Debug.LogWarning("Network session not running!");
                return;
            }

            Debug.Log("[NetworkManager] Shutting down network session...");

            if (_networkManager.IsListening)
            {
                _networkManager.Shutdown();
            }

            _isRunning = false;
            Debug.Log("[NetworkManager] Network session shutdown complete");
        }

        /// <summary>
        /// Check if running as Host
        /// </summary>
        public bool IsHost => _isRunning && _networkManager.IsHost;

        /// <summary>
        /// Check if running as Client
        /// </summary>
        public bool IsClient => _isRunning && _networkManager.IsClient;

        /// <summary>
        /// Check if server listening
        /// </summary>
        public bool IsListening => _networkManager.IsListening;

        /// <summary>
        /// Get connected clients count
        /// </summary>
        public int ConnectedClients => _networkManager.ConnectedClients.Count;

        /// <summary>
        /// Get local player ID
        /// </summary>
        public ulong LocalPlayerId => _networkManager.LocalClientId;

        // Private event handlers
        private void OnClientConnected_Internal(ulong clientId)
        {
            Debug.Log($"[NetworkManager] Client {clientId} connected. Total clients: {ConnectedClients}");
            OnClientConnected?.Invoke();
        }

        private void OnClientDisconnect_Internal(ulong clientId)
        {
            Debug.Log($"[NetworkManager] Client {clientId} disconnected. Total clients: {ConnectedClients}");
            
            if (clientId == LocalPlayerId)
            {
                Debug.Log("[NetworkManager] Local player disconnected");
                _isRunning = false;
            }
            
            OnClientDisconnected?.Invoke();
        }

        private void OnServer_Started()
        {
            Debug.Log("[NetworkManager] Server started successfully");
            OnHostStarted?.Invoke();
        }

        private void OnGUI()
        {
            // Debug info in top-left
            GUI.Label(new Rect(10, 10, 300, 100),
                $"Network Status:\n" +
                $"Host: {IsHost}\n" +
                $"Client: {IsClient}\n" +
                $"Connected Clients: {ConnectedClients}\n" +
                $"Local ID: {LocalPlayerId}");
        }
    }
}
