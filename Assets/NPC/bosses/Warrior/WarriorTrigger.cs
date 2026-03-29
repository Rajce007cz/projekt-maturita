using UnityEngine;
using System.Collections;

public class WarriorTrigger : MonoBehaviour
{
    [Header("Reference")]
    public WarriorBoss bossToWake; // Odkaz na Warriora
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

    private IEnumerator PlayCutscene(GameObject player) 
    {
        Debug.Log("Začíná cutscéna! Vypínám ovládání hráče...");

        if (invisibleWall != null) invisibleWall.SetActive(true);

        // Zmrazení hráče
        Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();
        if (playerRb != null) playerRb.linearVelocity = Vector2.zero;

        PlayerCombat combatScript = player.GetComponent<PlayerCombat>();
        if (combatScript != null) combatScript.enabled = false;

        MonoBehaviour movementScript = (MonoBehaviour)player.GetComponent("PlayerMovement");
        if (movementScript != null) movementScript.enabled = false;

        Animator playerAnim = player.GetComponent<Animator>();
        if (playerAnim != null)
        {
            // playerAnim.SetFloat("Speed", 0); // Odkomentuj, pokud potřebuješ zastavit animaci běhu
        }

        // Jízda kamery
        Camera mainCam = Camera.main;
        CameraFollow camScript = mainCam.GetComponent<CameraFollow>();
        if (camScript != null) camScript.enabled = false; 

        Vector3 originalCamPos = mainCam.transform.position;
        Vector3 bossPos = bossToWake.transform.position;
        Vector3 targetCamPos = new Vector3(bossPos.x, bossPos.y, originalCamPos.z);

        // Tam
        float elapsedTime = 0f;
        while (elapsedTime < cameraPanSpeed)
        {
            mainCam.transform.position = Vector3.Lerp(originalCamPos, targetCamPos, elapsedTime / cameraPanSpeed);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        mainCam.transform.position = targetCamPos; 

        yield return new WaitForSeconds(timeAtBoss);

        // Zpět
        elapsedTime = 0f;
        while (elapsedTime < cameraPanSpeed)
        {
            mainCam.transform.position = Vector3.Lerp(targetCamPos, originalCamPos, elapsedTime / cameraPanSpeed);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        mainCam.transform.position = originalCamPos; 

        if (camScript != null) camScript.enabled = true; 

        // Rozmrazení hráče
        if (combatScript != null) combatScript.enabled = true;
        if (movementScript != null) movementScript.enabled = true;

        Debug.Log("Boj začíná! Hráč se může hýbat.");
        
        // Probuzení bosse
        if (bossToWake != null) bossToWake.StartBossFight();
    }
}