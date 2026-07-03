using UnityEngine;
using UnityEngine.InputSystem;

public class InputSystemTest : MonoBehaviour
{
    private void Start()
    {
        Debug.Log("Input System Test Started");
        
        // List all connected devices
        Debug.Log($"Connected input devices: {InputSystem.devices.Count}");
        foreach (var device in InputSystem.devices)
        {
            Debug.Log($"  - {device.name} ({device.description.deviceClass})");
        }
        
        // Check if Keyboard is available
        if (Keyboard.current != null)
        {
            Debug.Log("✓ Keyboard detected and ready");
        }
        else
        {
            Debug.LogWarning("✗ Keyboard not detected");
        }
        
        // Check if Mouse is available
        if (Mouse.current != null)
        {
            Debug.Log("✓ Mouse detected and ready");
        }
        else
        {
            Debug.LogWarning("✗ Mouse not detected");
        }
    }

    private void Update()
    {
        // Test keyboard input
        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.wasPressedThisFrame)
                Debug.Log("W pressed (Move Up)");
            if (Keyboard.current.aKey.wasPressedThisFrame)
                Debug.Log("A pressed (Move Left)");
            if (Keyboard.current.sKey.wasPressedThisFrame)
                Debug.Log("S pressed (Move Down)");
            if (Keyboard.current.dKey.wasPressedThisFrame)
                Debug.Log("D pressed (Move Right)");
                
            if (Keyboard.current.eKey.wasPressedThisFrame)
                Debug.Log("E pressed (Interact)");
            if (Keyboard.current.gKey.wasPressedThisFrame)
                Debug.Log("G pressed (Throw)");
            if (Keyboard.current.lKey.wasPressedThisFrame)
                Debug.Log("L pressed (Lumos)");
            if (Keyboard.current.pKey.wasPressedThisFrame)
                Debug.Log("P pressed (Protego)");
            if (Keyboard.current.vKey.wasPressedThisFrame)
                Debug.Log("V pressed (Leviosa)");
                
            if (Keyboard.current.upArrowKey.wasPressedThisFrame)
                Debug.Log("Up Arrow pressed (QTE Up)");
            if (Keyboard.current.downArrowKey.wasPressedThisFrame)
                Debug.Log("Down Arrow pressed (QTE Down)");
            if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
                Debug.Log("Left Arrow pressed (QTE Left)");
            if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
                Debug.Log("Right Arrow pressed (QTE Right)");
        }
    }
}
