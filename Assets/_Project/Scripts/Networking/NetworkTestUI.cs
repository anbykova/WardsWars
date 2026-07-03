using UnityEngine;
using WandWarsPotionPanic.Networking;

namespace WandWarsPotionPanic.Testing
{
    /// <summary>
    /// Temporary UI for local multiplayer testing.
    /// Allows testing Host + Client sessions.
    /// Should be replaced with proper Lobby UI.
    /// </summary>
    public class NetworkTestUI : MonoBehaviour
    {
        private NetworkBootstrap _networkBootstrap;
        private bool _hostStarted = false;
        private bool _clientConnected = false;

        private void Start()
        {
            _networkBootstrap = GetComponent<NetworkBootstrap>();
            if (_networkBootstrap == null)
            {
                Debug.LogWarning("[NetworkTestUI] NetworkBootstrap not found on this GameObject!");
            }

            // Subscribe to network events
            NetworkManager.OnHostStarted += OnHostStarted;
            NetworkManager.OnClientConnected += OnClientConnected;
            NetworkManager.OnClientDisconnected += OnClientDisconnected;
        }

        private void OnDestroy()
        {
            NetworkManager.OnHostStarted -= OnHostStarted;
            NetworkManager.OnClientConnected -= OnClientConnected;
            NetworkManager.OnClientDisconnected -= OnClientDisconnected;
        }

        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(10, 10, 300, 300));

            GUILayout.Label("═══════ Network Test UI ═══════", new GUIStyle(GUI.skin.label) { fontSize = 14, fontStyle = FontStyle.Bold });
            GUILayout.Space(10);

            // Host button
            if (!_hostStarted && GUILayout.Button("Start Host", GUILayout.Height(40)))
            {
                Debug.Log("[NetworkTestUI] Starting Host...");
                if (_networkBootstrap != null)
                {
                    _networkBootstrap.StartHostSession();
                }
                else
                {
                    // Direct call if no bootstrap
                    NetworkManager.Instance?.StartHostSession();
                }
            }

            // Client button
            if (!_hostStarted && !_clientConnected && GUILayout.Button("Start Client", GUILayout.Height(40)))
            {
                Debug.Log("[NetworkTestUI] Starting Client...");
                if (_networkBootstrap != null)
                {
                    _networkBootstrap.StartClientSession();
                }
                else
                {
                    // Direct call if no bootstrap
                    NetworkManager.Instance?.StartClientSession();
                }
            }

            GUILayout.Space(10);

            // Status
            GUI.color = Color.cyan;
            if (_hostStarted)
            {
                GUILayout.Label("Status: HOST RUNNING");
            }
            else if (_clientConnected)
            {
                GUILayout.Label("Status: CLIENT CONNECTED");
            }
            else
            {
                GUILayout.Label("Status: IDLE");
            }
            GUI.color = Color.white;

            GUILayout.Space(10);

            // Shutdown button
            if ((_hostStarted || _clientConnected) && GUILayout.Button("Shutdown", GUILayout.Height(40)))
            {
                Debug.Log("[NetworkTestUI] Shutting down...");
                if (_networkBootstrap != null)
                {
                    _networkBootstrap.Shutdown();
                }
                else
                {
                    NetworkManager.Instance?.Shutdown();
                }
                _hostStarted = false;
                _clientConnected = false;
            }

            GUILayout.Space(10);

            // Debug info
            if (NetworkManager.Instance != null)
            {
                GUILayout.Label($"Connected Clients: {NetworkManager.Instance.ConnectedClients}");
                GUILayout.Label($"Local Player ID: {NetworkManager.Instance.LocalPlayerId}");
                GUILayout.Label($"Is Listening: {NetworkManager.Instance.IsListening}");
            }

            GUILayout.EndArea();
        }

        private void OnHostStarted()
        {
            Debug.Log("[NetworkTestUI] Host started callback");
            _hostStarted = true;
        }

        private void OnClientConnected()
        {
            Debug.Log("[NetworkTestUI] Client connected callback");
            _clientConnected = true;
        }

        private void OnClientDisconnected()
        {
            Debug.Log("[NetworkTestUI] Client disconnected callback");
            _clientConnected = false;
            _hostStarted = false;
        }
    }
}
