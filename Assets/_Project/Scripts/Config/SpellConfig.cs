using UnityEngine;

[CreateAssetMenu(fileName = "SpellConfig", menuName = "Game/Spell Config")]
public class SpellConfig : ScriptableObject
{
    [System.Serializable]
    public class SpellData
    {
        [SerializeField] public string spellName;
        [SerializeField] public int spellId;
        [SerializeField] public KeyCode activationKey;
        [SerializeField] public int requiredIngredientsCount = 3;
        [SerializeField] public int[] requiredIngredientIds = new int[3]; // IDs from IngredientConfig
        [SerializeField] public Color spellColor = Color.white;
        [SerializeField] public float castDuration = 1f; // seconds
        [SerializeField] public float cooldown = 5f; // seconds
        [SerializeField] public float effectRadius = 5f;
        [SerializeField] public float effectDuration = 3f; // seconds
        [SerializeField] public Sprite icon;
        [TextArea(2, 4)]
        [SerializeField] public string description;
    }

    [Header("Spells Database")]
    [SerializeField] private SpellData[] spells = new SpellData[]
    {
        new SpellData
        {
            spellName = "Lumos",
            spellId = 101,
            activationKey = KeyCode.L,
            requiredIngredientsCount = 1,
            requiredIngredientIds = new int[] { 1, 0, 0 },
            spellColor = Color.yellow,
            castDuration = 0.5f,
            cooldown = 2f,
            effectRadius = 8f,
            effectDuration = 5f,
            description = "Illuminates the area around the caster."
        },
        new SpellData
        {
            spellName = "Protego",
            spellId = 102,
            activationKey = KeyCode.P,
            requiredIngredientsCount = 2,
            requiredIngredientIds = new int[] { 2, 4, 0 },
            spellColor = Color.blue,
            castDuration = 1f,
            cooldown = 8f,
            effectRadius = 3f,
            effectDuration = 4f,
            description = "Creates a protective shield around the caster."
        },
        new SpellData
        {
            spellName = "Stupefy",
            spellId = 103,
            activationKey = KeyCode.S,
            requiredIngredientsCount = 2,
            requiredIngredientIds = new int[] { 3, 1, 0 },
            spellColor = new Color(0.5f, 0f, 0.5f),
            castDuration = 0.7f,
            cooldown = 6f,
            effectRadius = 6f,
            effectDuration = 2f,
            description = "Stuns enemies in the area for a short time."
        },
        new SpellData
        {
            spellName = "Leviosa",
            spellId = 104,
            activationKey = KeyCode.V,
            requiredIngredientsCount = 1,
            requiredIngredientIds = new int[] { 4, 0, 0 },
            spellColor = new Color(0f, 1f, 0.5f),
            castDuration = 0.6f,
            cooldown = 4f,
            effectRadius = 5f,
            effectDuration = 3f,
            description = "Levitates enemies upward for a brief moment."
        }
    };

    [Header("Spell General Settings")]
    [SerializeField] private float spellCastVFXDuration = 1f;
    [SerializeField] private float spellImpactVFXDuration = 2f;

    public int SpellCount => spells.Length;
    public float SpellCastVFXDuration => spellCastVFXDuration;
    public float SpellImpactVFXDuration => spellImpactVFXDuration;

    public SpellData GetSpell(int index)
    {
        if (index >= 0 && index < spells.Length)
            return spells[index];
        return null;
    }

    public SpellData GetSpellById(int spellId)
    {
        foreach (var spell in spells)
        {
            if (spell.spellId == spellId)
                return spell;
        }
        return null;
    }

    public SpellData GetSpellByKeyCode(KeyCode key)
    {
        foreach (var spell in spells)
        {
            if (spell.activationKey == key)
                return spell;
        }
        return null;
    }

    private void OnValidate()
    {
        if (spells == null || spells.Length == 0)
        {
            Debug.LogWarning("SpellConfig has no spells defined!");
        }

        foreach (var spell in spells)
        {
            spell.castDuration = Mathf.Max(0.1f, spell.castDuration);
            spell.cooldown = Mathf.Max(0.1f, spell.cooldown);
            spell.effectRadius = Mathf.Max(0.5f, spell.effectRadius);
            spell.effectDuration = Mathf.Max(0.1f, spell.effectDuration);
            spell.requiredIngredientsCount = Mathf.Max(1, spell.requiredIngredientsCount);

            // Validate ingredient IDs array size
            if (spell.requiredIngredientIds == null || spell.requiredIngredientIds.Length != 3)
            {
                spell.requiredIngredientIds = new int[3];
            }
        }

        spellCastVFXDuration = Mathf.Max(0.1f, spellCastVFXDuration);
        spellImpactVFXDuration = Mathf.Max(0.1f, spellImpactVFXDuration);
    }
}
