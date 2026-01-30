using UnityEngine;

public class PlayerEquipment : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Přetáhni sem Animator komponentu z hráče")]
    public Animator playerAnimator;

    [Tooltip("Přetáhni sem objekt, na kterém je skript Inventory")]
    public Inventory inventoryScript;

    [Header("Defaults")]
    [Tooltip("Sem dej základní animace (když hráč nemá zbraň - pěsti)")]
    public RuntimeAnimatorController defaultAnimatorController;

    private void Start()
    {
        // Přihlásíme se k eventům, které jsme vytvořili v předchozím kroku
        if (inventoryScript != null)
        {
            inventoryScript.OnItemEquipped.AddListener(EquipWeapon);
            inventoryScript.OnItemUnequipped.AddListener(UnequipWeapon);
        }
    }

    public void EquipWeapon(ItemData itemData)
    {
        // Kontrola, zda je to zbraň a zda má přiřazené animace
        if (itemData.itemType == ItemType.Weapon && itemData.weaponAnimController != null)
        {
            playerAnimator.runtimeAnimatorController = itemData.weaponAnimController;
            Debug.Log($"Animace změněna na: {itemData.name}");
        }
    }

    public void UnequipWeapon()
    {
        // Vrátíme zpět základní animace (např. chůze bez zbraně)
        playerAnimator.runtimeAnimatorController = defaultAnimatorController;
        Debug.Log("Animace vrácena na default.");
    }
}