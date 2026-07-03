using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private InputActions _inputActions;
    private InputActions.PlayerActions _playerActions;

    private static InputManager _instance;
    
    public static InputManager Instance
    {
        get
        {
            if (_instance == null)
            {
                var go = new GameObject("InputManager");
                _instance = go.AddComponent<InputManager>();
            }
            return _instance;
        }
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);

        InitializeInputActions();
    }

    private void OnEnable()
    {
        if (_inputActions != null)
        {
            _playerActions.Enable();
        }
    }

    private void OnDisable()
    {
        if (_inputActions != null)
        {
            _playerActions.Disable();
        }
    }

    private void InitializeInputActions()
    {
        _inputActions = new InputActions();
        _playerActions = _inputActions.Player;

        Debug.Log("InputActions initialized with Player action map");
        Debug.Log($"Available actions: Move, Interact, Throw, Lumos, Protego, Stupefy, Leviosa, QTE_Up, QTE_Down, QTE_Left, QTE_Right");
    }

    // Movement Input
    public Vector2 GetMovement()
    {
        return _playerActions.Move.ReadValue<Vector2>();
    }

    // Action Inputs
    public bool IsInteractPressed() => _playerActions.Interact.triggered;
    public bool IsThrowPressed() => _playerActions.Throw.triggered;
    public bool IsLumosPressed() => _playerActions.Lumos.triggered;
    public bool IsProtegoPressed() => _playerActions.Protego.triggered;
    public bool IsStupefyPressed() => _playerActions.Stupefy.triggered;
    public bool IsLeviosaPressed() => _playerActions.Leviosa.triggered;

    // QTE Inputs
    public bool IsQTEUpPressed() => _playerActions.QTE_Up.triggered;
    public bool IsQTEDownPressed() => _playerActions.QTE_Down.triggered;
    public bool IsQTELeftPressed() => _playerActions.QTE_Left.triggered;
    public bool IsQTERightPressed() => _playerActions.QTE_Right.triggered;

    // Direct action access (for advanced usage)
    public InputActions.PlayerActions PlayerActions => _playerActions;

    private void OnDestroy()
    {
        _inputActions?.Dispose();
    }
}
