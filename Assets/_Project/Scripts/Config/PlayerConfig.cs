using UnityEngine;

[CreateAssetMenu(fileName = "PlayerConfig", menuName = "Game/Player Config")]
public class PlayerConfig : ScriptableObject
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float acceleration = 20f;
    [SerializeField] private float deceleration = 15f;
    
    [Header("Interaction")]
    [SerializeField] private float interactionRadius = 1.2f;
    [SerializeField] private float pickupDelay = 0.1f; // seconds
    
    [Header("Throwing")]
    [SerializeField] private float throwForce = 6f;
    [SerializeField] private float throwCooldown = 0.5f; // seconds
    [SerializeField] private float maxThrowDistance = 10f;
    
    [Header("Health")]
    [SerializeField] private float knockbackResistance = 0.8f;
    [SerializeField] private float invulnerabilityDuration = 1f; // seconds after taking damage
    
    [Header("Animation")]
    [SerializeField] private float animationSpeed = 1f;

    // Properties for read-only access
    public float MoveSpeed => moveSpeed;
    public float Acceleration => acceleration;
    public float Deceleration => deceleration;
    public float InteractionRadius => interactionRadius;
    public float PickupDelay => pickupDelay;
    public float ThrowForce => throwForce;
    public float ThrowCooldown => throwCooldown;
    public float MaxThrowDistance => maxThrowDistance;
    public float KnockbackResistance => knockbackResistance;
    public float InvulnerabilityDuration => invulnerabilityDuration;
    public float AnimationSpeed => animationSpeed;

    private void OnValidate()
    {
        // Ensure valid ranges
        moveSpeed = Mathf.Max(0.1f, moveSpeed);
        acceleration = Mathf.Max(0.1f, acceleration);
        deceleration = Mathf.Max(0.1f, deceleration);
        interactionRadius = Mathf.Max(0.1f, interactionRadius);
        pickupDelay = Mathf.Max(0f, pickupDelay);
        throwForce = Mathf.Max(0.1f, throwForce);
        throwCooldown = Mathf.Max(0f, throwCooldown);
        maxThrowDistance = Mathf.Max(1f, maxThrowDistance);
        knockbackResistance = Mathf.Clamp01(knockbackResistance);
        invulnerabilityDuration = Mathf.Max(0f, invulnerabilityDuration);
        animationSpeed = Mathf.Max(0.1f, animationSpeed);
    }
}
