using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    private float currentHealth;
    
    [Header("UI Reference")]
    public Image playerHpBar;
    public GameObject youDiedScreen; // Musí být přiřazen Panel z Hierarchy!

    [Header("Komponenty")]
    public Animator anim; 
    private PlayerSouls playerSouls;
    [Header("Nastavení Fade")]
    public float fadeDuration = 1.5f; // Jak dlouho trvá zčernání
    public float timeInBlack = 1.0f;  // Jak dlouho je úplná tma před rozsvícením

    [Header("Respawn")]
    public float respawnDelay = 3f; 
    private Vector3 respawnPosition;
    [HideInInspector] public bool isDead = false; 

    void Start()
    {
        currentHealth = maxHealth;
        
        // Bezpečné hledání komponent na stejném objektu
        playerSouls = GetComponent<PlayerSouls>();
        if (playerSouls == null) Debug.LogError("!!! CHYBA NA HRÁČI: Objektu chybí skript 'PlayerSouls'!");
        
        if (anim == null) anim = GetComponent<Animator>();
        if (anim == null) Debug.LogWarning("Hráč nemá Animator, nebude animace smrti.");

        respawnPosition = transform.position; 
        UpdateHpBar();
        
        if (youDiedScreen != null) youDiedScreen.SetActive(false);
        else Debug.LogError("!!! CHYBA V INSPECTORU (Hráč): Není přiřazen 'You Died Screen'!");
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return; 

        currentHealth -= damage;
        UpdateHpBar();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // --- Původní funkce beze změny ---
    public void AddHealth(float amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth) currentHealth = maxHealth;
        UpdateHpBar();
    }

    void UpdateHpBar()
    {
        // Kontrola, jestli máme HP bar přiřazený
        if (playerHpBar != null)
        {
            // Pokud to minule fungovalo a teď ne, zkontroluj Image Type = Filled v Unity!
            playerHpBar.fillAmount = currentHealth / maxHealth;
        }
    }
    // ---------------------------------

    public void SetRespawnPoint(Vector3 newPosition)
    {
        respawnPosition = newPosition;
        Debug.Log("Checkpoint uložen!");
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("Hráč zemřel, spouštím dropování duší...");

        // Voláme dropování duší. Díky nové verzi to nezpůsobí pád celého skriptu.
        if (playerSouls != null)
        {
            playerSouls.DropSoulsOnDeath();
        }

        // Spustí proces smrti a respawnu
        StartCoroutine(DeathSequence());
    }

    private IEnumerator DeathSequence()
{
    // Animace smrti a UI
    if (anim != null) anim.SetTrigger("Die");
    if (youDiedScreen != null) youDiedScreen.SetActive(true);

    // Pauza — hráč leží na zemi
    yield return new WaitForSeconds(respawnDelay);

    // Zatmívačka
    if (FadeManager.Instance != null)
        FadeManager.Instance.FadeOut(fadeDuration);

    yield return new WaitForSeconds(fadeDuration);

    // --- OBRAZOVKA JE NYNÍ ČERNÁ ---
    // Reset a přesun na pozadí
    transform.position = respawnPosition;
    if (youDiedScreen != null) youDiedScreen.SetActive(false);
    currentHealth = maxHealth;
    UpdateHpBar();

    if (anim != null)
    {
        anim.Rebind();
        anim.Play("Idle");
    }

    // Krátká prodleva ve tmě
    yield return new WaitForSeconds(timeInBlack);

    // Návrat do hry — až teď hráč může znovu přijímat poškození
    isDead = false;

    if (FadeManager.Instance != null)
        FadeManager.Instance.FadeIn(fadeDuration);
}

    public void UpgradeMaxHealth(float amount)
    {
        maxHealth += amount;
        currentHealth += amount; 
        UpdateHpBar();
    }
}