using UnityEngine;

[CreateAssetMenu(fileName = "IngredientConfig", menuName = "Game/Ingredient Config")]
public class IngredientConfig : ScriptableObject
{
    [System.Serializable]
    public class IngredientData
    {
        [SerializeField] public string ingredientName;
        [SerializeField] public int id;
        [SerializeField] public Color color = Color.white;
        [SerializeField] public float weight = 1f;
        [SerializeField] public float spawnProbability = 1f;
        [SerializeField] public Sprite icon;
        [TextArea(3, 5)]
        [SerializeField] public string description;
    }

    [Header("Ingredients Database")]
    [SerializeField] private IngredientData[] ingredients = new IngredientData[]
    {
        new IngredientData
        {
            ingredientName = "Moonstone Dust",
            id = 1,
            color = Color.cyan,
            weight = 0.5f,
            spawnProbability = 1f,
            description = "Crushed dust from moonstones. Essential for illumination spells."
        },
        new IngredientData
        {
            ingredientName = "Dragon Scale",
            id = 2,
            color = new Color(1f, 0.5f, 0f),
            weight = 2f,
            spawnProbability = 0.7f,
            description = "Shimmering dragon scale. Highly valued in protective enchantments."
        },
        new IngredientData
        {
            ingredientName = "Phoenix Feather",
            id = 3,
            color = new Color(1f, 0f, 0f),
            weight = 1.5f,
            spawnProbability = 0.6f,
            description = "A rare phoenix feather. Imbued with rebirth magic."
        },
        new IngredientData
        {
            ingredientName = "Unicorn Horn",
            id = 4,
            color = Color.white,
            weight = 1f,
            spawnProbability = 0.5f,
            description = "Pearlescent unicorn horn. Potent magical component."
        }
    };

    [Header("Ingredient Behavior")]
    [SerializeField] private float pickupDuration = 0.3f; // seconds for animation
    [SerializeField] private float fadeOutDuration = 1f; // seconds when despawning

    public int IngredientCount => ingredients.Length;
    public float PickupDuration => pickupDuration;
    public float FadeOutDuration => fadeOutDuration;

    public IngredientData GetIngredient(int index)
    {
        if (index >= 0 && index < ingredients.Length)
            return ingredients[index];
        return null;
    }

    public IngredientData GetIngredientById(int id)
    {
        foreach (var ingredient in ingredients)
        {
            if (ingredient.id == id)
                return ingredient;
        }
        return null;
    }

    private void OnValidate()
    {
        if (ingredients == null || ingredients.Length == 0)
        {
            Debug.LogWarning("IngredientConfig has no ingredients defined!");
        }

        foreach (var ingredient in ingredients)
        {
            ingredient.weight = Mathf.Max(0.1f, ingredient.weight);
            ingredient.spawnProbability = Mathf.Clamp01(ingredient.spawnProbability);
        }

        pickupDuration = Mathf.Max(0.1f, pickupDuration);
        fadeOutDuration = Mathf.Max(0.1f, fadeOutDuration);
    }
}
