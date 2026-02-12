using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossUIManager : MonoBehaviour
{
    // Tohle z něj dělá globálně přístupný skript
    public static BossUIManager instance;

    [Header("UI Reference")]
    public GameObject bossUIContainer; // Celý panel (aby šel skrýt)
    public TextMeshProUGUI bossNameText;         // Text se jménem (pokud používáš TextMeshPro, změň na TextMeshProUGUI)
    public Image hpBarFill;            // Červený proužek životů

    private float currentMaxHp;

    private void Awake()
    {
        // Nastavení globální instance
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // Na začátku hry je Boss UI vždycky schované
        bossUIContainer.SetActive(false);
    }

    // Tuto funkci zavolá boss, když se objeví
    public void EnableBossUI(string bossName, float maxHp)
    {
        bossNameText.text = bossName;
        currentMaxHp = maxHp;
        hpBarFill.fillAmount = 1f; // Plné životy
        
        bossUIContainer.SetActive(true); // Zobrazí UI na obrazovce
    }

    // Tuto funkci zavolá boss, když dostane ránu
    public void UpdateHealth(float currentHp)
    {
        hpBarFill.fillAmount = currentHp / currentMaxHp;
    }

    // Tuto funkci zavolá boss, když umře
    public void DisableBossUI()
    {
        bossUIContainer.SetActive(false); // Schová UI
    }
    // NOVÉ: Funkce pro změnu barvy HP baru
    public void SetHpBarColor(Color newColor)
    {
        hpBarFill.color = newColor;
    }
}