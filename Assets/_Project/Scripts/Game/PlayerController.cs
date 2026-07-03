using UnityEngine;

/// <summary>
/// Placeholder class for PlayerController to resolve compilation errors
/// until the full player controller is implemented.
/// </summary>
public class PlayerController : MonoBehaviour
{
    public void PerformNetworkAction(string actionName, string parameter)
    {
        Debug.Log($"[PlayerController] Action: {actionName} received over network with parameter: {parameter}");
    }
}
