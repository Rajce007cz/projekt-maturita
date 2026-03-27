using UnityEngine;

public class BossQuestTarget : MonoBehaviour
{
    [Header("Nastavení pro úkol s bariérou")]
    [Tooltip("Zde napiš naprosto stejné jméno jako máš v Quest_BarrierTrigger")]
    public string bossID = "Leshen"; 

    // Tuto metodu zavoláš těsně předtím, než se boss zničí (nebo když mu dojdou HP)
    public void ReportDeathToQuestManager()
    {
        if (QuestManager.Instance != null)
        {
            // Pošleme zprávu všem, kteří poslouchají (hlavně naší bariéře)
            QuestManager.Instance.NotifyBossDefeated(bossID);
            Debug.Log($"<color=orange>Boss {bossID} padl! Zpráva odeslána.</color>");
        }
        else
        {
            Debug.LogError("Pozor! Ve scéně chybí GameManager s QuestManagerem.");
        }
    }
}