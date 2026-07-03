using UnityEngine;

[CreateAssetMenu(fileName = "GameConfig", menuName = "Game/Game Config")]
public class GameConfig : ScriptableObject
{
    [Header("Player Settings")]
    [SerializeField] private int minPlayers = 2;
    [SerializeField] private int maxPlayers = 4;
    [SerializeField] private int playerLives = 5;
    
    [Header("Gameplay Settings")]
    [SerializeField] private int cauldronRequiredIngredients = 4;
    
    [Header("Match Settings")]
    [SerializeField] private float roundDuration = 180f; // seconds
    [SerializeField] private float preparePhaseTime = 30f; // seconds
    
    [Header("Scoring")]
    [SerializeField] private int pointsPerCorrectIngredient = 10;
    [SerializeField] private int pointsPerSuccessfulSpell = 50;
    [SerializeField] private int pointsForWinningRound = 100;

    // Properties for read-only access
    public int MinPlayers => minPlayers;
    public int MaxPlayers => maxPlayers;
    public int PlayerLives => playerLives;
    public int CauldronRequiredIngredients => cauldronRequiredIngredients;
    public float RoundDuration => roundDuration;
    public float PreparePhaseTime => preparePhaseTime;
    public int PointsPerCorrectIngredient => pointsPerCorrectIngredient;
    public int PointsPerSuccessfulSpell => pointsPerSuccessfulSpell;
    public int PointsForWinningRound => pointsForWinningRound;

    private void OnValidate()
    {
        // Ensure valid ranges
        minPlayers = Mathf.Max(1, minPlayers);
        maxPlayers = Mathf.Max(minPlayers, maxPlayers);
        playerLives = Mathf.Max(1, playerLives);
        cauldronRequiredIngredients = Mathf.Max(1, cauldronRequiredIngredients);
        roundDuration = Mathf.Max(10f, roundDuration);
        preparePhaseTime = Mathf.Max(5f, preparePhaseTime);
    }
}
