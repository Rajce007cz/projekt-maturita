using UnityEngine;

public class Quest_SoulCollection : MonoBehaviour
{
    [Header("Nastavení úkolu")]
    public int requiredSouls = 50; // Kolik duší je potřeba
    public GameObject bossToActivate; // Boss, který se má probudit
    
    [Header("Stav úkolu (Pro kontrolu)")]
    public bool isQuestActive = false;
    public int soulsCollectedForQuest = 0; // Kolik duší hráč sebral od začátku úkolu

    private void Start()
    {
        if (bossToActivate != null)
            bossToActivate.SetActive(false);

        // Přihlásíme se k odběru události
        QuestManager.Instance.OnSoulsCollected += HandleSoulsCollected;
    }

    // TUTO METODU ZAVOLÁŠ Z TVÉHO NPC PO SKONČENÍ DIALOGU
    public void StartQuest()
    {
        isQuestActive = true;
        soulsCollectedForQuest = 0; // Reset počítadla pro jistotu
        Debug.Log("Úkol začal! Sbírej duše.");
    }

    private void HandleSoulsCollected(int amount)
    {
        // Pokud úkol ještě nezačal (nebo už skončil), nic nepočítej
        if (!isQuestActive) return; 

        soulsCollectedForQuest += amount;
        Debug.Log($"Postup úkolu: {soulsCollectedForQuest} / {requiredSouls}");

        if (soulsCollectedForQuest >= requiredSouls)
        {
            CompleteQuest();
        }
    }

    private void CompleteQuest()
    {
        isQuestActive = false; // Vypneme sledování
        Debug.Log("Nasbírán dostatek duší! Boss se probouzí.");
        
        if (bossToActivate != null)
        {
            bossToActivate.SetActive(true);
        }

        // Úkol je hotov, můžeme se odhlásit z QuestManagera
        QuestManager.Instance.OnSoulsCollected -= HandleSoulsCollected;
    }

    private void OnDestroy()
    {
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.OnSoulsCollected -= HandleSoulsCollected;
        }
    }
}