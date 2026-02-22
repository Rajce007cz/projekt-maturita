using UnityEngine;
using TMPro;

public class UpgradeManager : MonoBehaviour
{
    [Header("UI Nastavení")]
    public GameObject upgradePanel;

    [Header("Reference na Hráče")]
    public PlayerHealth playerHealth;
    public PlayerMovement playerMovement;
    public PlayerCombat playerCombat;
    public PlayerSouls playerSouls; // NOVÉ: Skript s dušemi

    [Header("UI Texty pro hodnoty (Před -> Po)")]
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI staminaText;
    public TextMeshProUGUI strengthText;
    public TextMeshProUGUI attackSpeedText;

    [Header("UI Texty pro CENU")]
    public TextMeshProUGUI healthCostText;
    public TextMeshProUGUI staminaCostText;
    public TextMeshProUGUI strengthCostText;
    public TextMeshProUGUI attackSpeedCostText;
    public TextMeshProUGUI currentSoulsMenuText; // Zobrazení tvých duší přímo v menu ohniště

    [Header("Počáteční ceny vylepšení")]
    public int healthCost = 3;
    public int staminaCost = 3;
    public int strengthCost = 3;
    public int attackSpeedCost = 3;

    [Header("O kolik se to vylepší")]
    public float healthUpgradeAmount = 20f;
    public float staminaUpgradeAmount = 10f;
    public float strengthUpgradeAmount = 0.25f;
    public float attackSpeedUpgradeAmount = 0.25f;

    // Interní proměnné
    private float strengthMultiplier = 1f;
    private float attackSpeedMultiplier = 1f;
    private float baseAttackDamage;
    private float baseAttackRate;

    private void Start()
    {
        if (upgradePanel != null) upgradePanel.SetActive(false);

        if (playerCombat != null)
        {
            baseAttackDamage = playerCombat.attackDamage;
            baseAttackRate = playerCombat.attackRate;
        }
    }

    public void OpenUpgradeMenu()
    {
        upgradePanel.SetActive(true);
        UpdateUI(); 
    }

    public void CloseUpgradeMenu()
    {
        upgradePanel.SetActive(false);
    }

    private void UpdateUI()
    {
        if (playerHealth == null || playerMovement == null || playerCombat == null || playerSouls == null) return;

        // Aktualizace textů hodnot
        if (healthText != null) healthText.text = playerHealth.maxHealth + " -> " + (playerHealth.maxHealth + healthUpgradeAmount);
        if (staminaText != null) staminaText.text = playerMovement.maxStamina + " -> " + (playerMovement.maxStamina + staminaUpgradeAmount);
        if (strengthText != null) strengthText.text = strengthMultiplier.ToString("F2") + "x -> " + (strengthMultiplier + strengthUpgradeAmount).ToString("F2") + "x";
        if (attackSpeedText != null) attackSpeedText.text = attackSpeedMultiplier.ToString("F2") + "x -> " + (attackSpeedMultiplier + attackSpeedUpgradeAmount).ToString("F2") + "x";

        // Aktualizace textů cen
        if (healthCostText != null) healthCostText.text = "Cost: " + healthCost;
        if (staminaCostText != null) staminaCostText.text = "Cost: " + staminaCost;
        if (strengthCostText != null) strengthCostText.text = "Cost: " + strengthCost;
        if (attackSpeedCostText != null) attackSpeedCostText.text = "Cost: " + attackSpeedCost;

        // Aktualizace počtu duší v menu ohniště
        if (currentSoulsMenuText != null) currentSoulsMenuText.text = "Souls: " + playerSouls.currentSouls;
    }

    // --- METODY PRO TLAČÍTKA ---

    public void UpgradeHealth()
    {
        if (playerSouls.SpendSouls(healthCost))
        {
            playerHealth.UpgradeMaxHealth(healthUpgradeAmount);
            healthCost = healthCost * 2; // Zdražení pro příště!
            UpdateUI();
        }
        else Debug.Log("Nemáš dostatek duší na Životy!");
    }

    public void UpgradeStamina()
    {
        if (playerSouls.SpendSouls(staminaCost))
        {
            playerMovement.UpgradeMaxStamina(staminaUpgradeAmount);
            staminaCost = staminaCost * 2;
            UpdateUI();
        }
        else Debug.Log("Nemáš dostatek duší na Staminu!");
    }

    public void UpgradeStrength()
    {
        if (playerSouls.SpendSouls(strengthCost))
        {
            strengthMultiplier += strengthUpgradeAmount;
            //playerCombat.attackDamage = baseAttackDamage * strengthMultiplier;
            playerCombat.damageMultiplier *= strengthMultiplier; 
            strengthCost = strengthCost * 2;
            Debug.Log(strengthMultiplier);
            UpdateUI();
        }
        else Debug.Log("Nemáš dostatek duší na Sílu!");
    }

    public void UpgradeAttackSpeed()
    {
        if (playerSouls.SpendSouls(attackSpeedCost))
        {
            attackSpeedMultiplier += attackSpeedUpgradeAmount;
            playerCombat.attackRate = baseAttackRate * attackSpeedMultiplier;
            attackSpeedCost = attackSpeedCost * 2;
            UpdateUI();
        }
        else Debug.Log("Nemáš dostatek duší na Rychlost útoku!");
    }
}