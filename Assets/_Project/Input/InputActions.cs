using UnityEngine;
using UnityEngine.InputSystem;
using System;

/// <summary>
/// Temporary compilation stub for InputActions.
/// This will be automatically overwritten by Unity's Input System generator
/// once code generation is applied in the editor.
/// </summary>
public class InputActions : IDisposable
{
    public PlayerActions Player { get; } = new PlayerActions();

    public void Dispose() {}

    public struct PlayerActions
    {
        public InputAction Move => new InputAction();
        public InputAction Interact => new InputAction();
        public InputAction Throw => new InputAction();
        public InputAction Lumos => new InputAction();
        public InputAction Protego => new InputAction();
        public InputAction Stupefy => new InputAction();
        public InputAction Leviosa => new InputAction();
        public InputAction QTE_Up => new InputAction();
        public InputAction QTE_Down => new InputAction();
        public InputAction QTE_Left => new InputAction();
        public InputAction QTE_Right => new InputAction();

        public void Enable() {}
        public void Disable() {}
    }
}
