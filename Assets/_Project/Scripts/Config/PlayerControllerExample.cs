using UnityEngine;

/// <summary>
/// Example script showing how to use ConfigManager in game code.
/// Demonstrates reading player configuration for movement and interaction.
/// </summary>
public class PlayerControllerExample : MonoBehaviour
{
    private Rigidbody2D _rigidbody;
    private float _moveSpeed;
    private float _interactionRadius;
    private float _throwForce;

    private void Start()
    {
        // Cache references to avoid repeated lookups
        _rigidbody = GetComponent<Rigidbody2D>();

        // Read configuration values from ConfigManager
        if (ConfigManager.Instance != null && ConfigManager.Instance.Player != null)
        {
            _moveSpeed = ConfigManager.Instance.Player.MoveSpeed;
            _interactionRadius = ConfigManager.Instance.Player.InteractionRadius;
            _throwForce = ConfigManager.Instance.Player.ThrowForce;

            Debug.Log($"Player initialized with MoveSpeed: {_moveSpeed}, InteractionRadius: {_interactionRadius}");
        }
        else
        {
            Debug.LogError("PlayerConfig not available!");
        }
    }

    private void Update()
    {
        // Example: Use moveSpeed from config
        if (ConfigManager.Instance?.Player != null)
        {
            HandleMovement();
        }

        // Example: Use interaction radius from config and InputManager
        if (InputManager.Instance != null && InputManager.Instance.IsInteractPressed())
        {
            CheckForInteractables();
        }

        // Example: Use throw force from config and InputManager
        if (InputManager.Instance != null && InputManager.Instance.IsThrowPressed())
        {
            ThrowObject();
        }
    }

    private void HandleMovement()
    {
        Vector2 movement = Vector2.zero;
        if (InputManager.Instance != null)
        {
            movement = InputManager.Instance.GetMovement() * _moveSpeed;
        }
        
        if (_rigidbody != null)
        {
            _rigidbody.linearVelocity = movement;
        }
    }

    private void CheckForInteractables()
    {
        // Use interactionRadius from config to find nearby objects
        Collider2D[] nearby = Physics2D.OverlapCircleAll(transform.position, _interactionRadius);
        
        foreach (var collider in nearby)
        {
            if (collider.TryGetComponent<IInteractable>(out var interactable))
            {
                interactable.Interact();
                break;
            }
        }
    }

    private void ThrowObject()
    {
        // Use throwForce from config
        Vector3 throwDirection = transform.right;
        // ... throw logic using _throwForce
    }

    private void OnDrawGizmosSelected()
    {
        // Visualize interaction radius in scene view
        if (ConfigManager.Instance?.Player != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, ConfigManager.Instance.Player.InteractionRadius);
        }
    }
}

// Helper interface for interactable objects
public interface IInteractable
{
    void Interact();
}
