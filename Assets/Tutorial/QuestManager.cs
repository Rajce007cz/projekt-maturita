using UnityEngine;
using System;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance { get; private set; }

    // Event, který se zavolá, když hráč získá duše (předáváme počet duší)
    public event Action<int> OnSoulsCollected;
    // Event pro zabití bosse (bariéra)
    public event Action<string> OnBossDefeated;

    private void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(gameObject); }
    }

    // Zavolá se ze skriptu PlayerSouls.cs
    public void NotifySoulsCollected(int amount)
    {
        OnSoulsCollected?.Invoke(amount);
    }

    public void NotifyBossDefeated(string bossID)
    {
        OnBossDefeated?.Invoke(bossID);
    }
}