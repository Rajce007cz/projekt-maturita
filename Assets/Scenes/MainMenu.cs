using UnityEngine;
using UnityEngine.SceneManagement; // Nutné pro přepínání scén!

public class MainMenu : MonoBehaviour
{
    // Sem v Unity Editoru přetáhneš svůj Panel s nastavením
    [Header("UI Panely")]
    public GameObject settingsPanel; 

    // --- 1. TLAČÍTKO PLAY ---
    public void PlayGame()
    {
        // Načte scénu podle jména (dej si pozor, ať máš scénu přidanou v Build Settings)
        SceneManager.LoadScene("StoneWorld"); 
    }

    // --- 2. TLAČÍTKO SETTINGS ---
    public void OpenSettings()
    {
        // Zviditelní panel s nastavením
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        // Skryje panel s nastavením (dáš na tlačítko "Zpět" v nastavení)
        settingsPanel.SetActive(false);
    }

    // --- 3. TLAČÍTKO EXIT ---
    public void QuitGame()
    {
        // Debug.Log se ukáže jen v konzoli v editoru, abys věděl, že to funguje
        Debug.Log("Hra se vypíná!"); 
        
        // Vypne zkompilovanou hru (v samotném Unity Editoru toto nic neudělá)
        Application.Quit(); 
    }
}