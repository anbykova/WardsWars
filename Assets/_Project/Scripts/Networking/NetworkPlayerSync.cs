using Unity.Netcode;
using UnityEngine;

namespace WandWarsPotionPanic.Networking
{
    /// <summary>
    /// Network synchronization for Player GameObject.
    /// Syncs position, rotation, and input across clients.
    /// </summary>
    public class NetworkPlayerSync : NetworkBehaviour
    {
        [SerializeField] private float _positionSyncThreshold = 0.01f;
        [SerializeField] private float _syncRate = 0.1f; // Sync every 0.1 seconds

        private Vector3 _lastSyncedPosition;
        private float _syncTimer = 0f;
        private PlayerController _playerController;

        private void Start()
        {
            _playerController = GetComponent<PlayerController>();
            _lastSyncedPosition = transform.position;
        }

        private void Update()
        {
            if (!IsOwner)
                return;

            _syncTimer -= Time.deltaTime;

            // Sync position periodically or if moved significantly
            if (_syncTimer <= 0 || Vector3.Distance(transform.position, _lastSyncedPosition) > _positionSyncThreshold)
            {
                _syncTimer = _syncRate;
                _lastSyncedPosition = transform.position;
                
                SyncPositionRpc(transform.position, transform.rotation);
            }
        }

        [Rpc(SendTo.Everyone)]
        private void SyncPositionRpc(Vector3 position, Quaternion rotation)
        {
            if (IsOwner)
                return; // Owner already has this position

            transform.position = position;
            transform.rotation = rotation;
        }

        /// <summary>
        /// Called when player performs action (spell, interact, etc)
        /// </summary>
        public void SyncAction(string actionName, string parameter = "")
        {
            if (!IsOwner)
                return;

            SyncActionRpc(actionName, parameter);
        }

        [Rpc(SendTo.Everyone)]
        private void SyncActionRpc(string actionName, string parameter)
        {
            Debug.Log($"[NetworkPlayerSync] Player {OwnerClientId} performed action: {actionName}");
            
            // Call action on player controller
            if (_playerController != null)
            {
                _playerController.PerformNetworkAction(actionName, parameter);
            }
        }

        /// <summary>
        /// Spawn player at position
        /// </summary>
        public void SpawnAt(Vector3 position)
        {
            transform.position = position;
            _lastSyncedPosition = position;
        }
    }
}
