using UnityEngine;

// ZDE JE TVŮJ PŮVODNÍ ENUM
public enum ItemType 
{ 
    Generic,
    Weapon,  
    Potion,  
    Armor    
}

// ZDE JE NÁŠ NOVÝ ENUM PRO DRUHY LEKTVARŮ
public enum PotionType 
{ 
    None, 
    HealSmall, 
    HealBig, 
    StaminaBoost, 
    StrengthBoost 
}

[CreateAssetMenu(fileName = "ItemData", menuName = "Inventory/ItemData")]
public class ItemData : ScriptableObject
{
    [Header("Main")]
    public string itemName = "Nový Předmět"; 
    [Tooltip("Typ předmětu pro validaci Equip Slotů.")]
    public ItemType itemType = ItemType.Generic; 

    public Vector2Int size = new(1, 1); 

    [Header("Visual")]
    public Sprite icon;
    public Color backgroundColor = Color.white;

    [Header("Animation Settings")]
    [Tooltip("Sem přetáhni AnimatorOverrideController s animacemi pro tuto zbraň.")]
    public AnimatorOverrideController weaponAnimController;

    [Header("Ekonomika")]
    public int price = 10; 

    [Header("Staty Zbraně")]
    public int damage;
    public float attackSpeed;
    public float range;

    [Header("Staty Potionu")]
    [TextArea]
    public string potionEffectDescription;
    public PotionType potionType = PotionType.None; // NOVÉ: Typ lektvaru
    public float buffDuration = 10f; // NOVÉ: Doba trvání buffu (Stamina/Strength)
}