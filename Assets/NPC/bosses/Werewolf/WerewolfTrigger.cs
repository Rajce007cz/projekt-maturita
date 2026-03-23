using UnityEngine;
using System.Collections;

public class WerewolfTrigger : MonoBehaviour
{
    [Header("Reference")]
    public WerewolfBoss bossToWake; // ZMĚNA ZDE!
    public GameObject invisibleWall; 
    
 [Header("Nastavení Cutscény")]
    public float timeAtBoss = 1.7f;
    public float cameraPanSpeed = 1.2f;
    
    private bool alreadyTriggered = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !alreadyTriggered)
        {
            alreadyTriggered = true;
            StartCoroutine(PlayCutscene(collision.gameObject));
        }
    }

    // ZMĚNA: Korutina teď přijímá hráče
    private IEnumerator PlayCutscene(GameObject player) 
    {
        Debug.Log("Začíná cutscéna! Vypínám ovládání hráče...");

        if (invisibleWall != null) invisibleWall.SetActive(true);

        // --- 1. ZMRAZENÍ HRÁČE ---
        // Zastavíme fyziku hráče (aby nedojížděl setrvačností, když mu vypneme skript)
        Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();
        if (playerRb != null) playerRb.linearVelocity = Vector2.zero;

        // Vypneme útočení
        PlayerCombat combatScript = player.GetComponent<PlayerCombat>();
        if (combatScript != null) combatScript.enabled = false;

        // Vypneme pohyb 
        // POZOR: Pokud se tvůj skript pro pohyb jmenuje jinak než PlayerMovement, přepiš to zde!
        MonoBehaviour movementScript = (MonoBehaviour)player.GetComponent("PlayerMovement");
        if (movementScript != null) movementScript.enabled = false;
        
        // Zastavíme animaci běhu hráče (pokud používáš parametr "Speed" nebo "isWalking")
        Animator playerAnim = player.GetComponent<Animator>();
        if (playerAnim != null)
        {
            // playerAnim.SetFloat("Speed", 0); // Odkomentuj a uprav podle svého parametru v Animátoru hráče
        }

        // --- ZDE PROBÍHÁ TVÁ JÍZDA KAMERY (kód z minula) ---
        Camera mainCam = Camera.main;
        CameraFollow camScript = mainCam.GetComponent<CameraFollow>();
        if (camScript != null) camScript.enabled = false; 

        Vector3 originalCamPos = mainCam.transform.position;
        Vector3 bossPos = bossToWake.transform.position;
        Vector3 targetCamPos = new Vector3(bossPos.x, bossPos.y, originalCamPos.z);

        // Jízda tam
        float elapsedTime = 0f;
        while (elapsedTime < cameraPanSpeed)
        {
            mainCam.transform.position = Vector3.Lerp(originalCamPos, targetCamPos, elapsedTime / cameraPanSpeed);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        mainCam.transform.position = targetCamPos; 

        // Čekání
        yield return new WaitForSeconds(timeAtBoss);

        // Jízda zpět
        elapsedTime = 0f;
        while (elapsedTime < cameraPanSpeed)
        {
            mainCam.transform.position = Vector3.Lerp(targetCamPos, originalCamPos, elapsedTime / cameraPanSpeed);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        mainCam.transform.position = originalCamPos; 

        if (camScript != null) camScript.enabled = true; 
        // ---------------------------------------------------

        // --- 2. ROZMRAZENÍ HRÁČE NA KONCI ---
        if (combatScript != null) combatScript.enabled = true;
        if (movementScript != null) movementScript.enabled = true;

        Debug.Log("Boj začíná! Hráč se může hýbat.");
        if (bossToWake != null) bossToWake.StartBossFight();
    }
}