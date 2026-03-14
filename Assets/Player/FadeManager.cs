using UnityEngine;
using System.Collections;

[RequireComponent(typeof(CanvasGroup))]
public class FadeManager : MonoBehaviour
{
    // Toto je Singleton - umožňuje volání z jiných skriptů bez přiřazování
    public static FadeManager Instance { get; private set; }

    private CanvasGroup canvasGroup;

    private void Awake()
    {
        // Setup Singletonu
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0f; // Začínáme s průhlednou obrazovkou (0 = neviditelné)
    }

    // Zavoláme pro zčernání obrazovky
    public void FadeOut(float duration)
    {
        StartCoroutine(FadeRoutine(1f, duration));
    }

    // Zavoláme pro rozsvícení obrazovky
    public void FadeIn(float duration)
    {
        StartCoroutine(FadeRoutine(0f, duration));
    }

    // Samotná plynulá animace
    private IEnumerator FadeRoutine(float targetAlpha, float duration)
    {
        float startAlpha = canvasGroup.alpha;
        float time = 0;

        // Během stmívání zapneme blokování klikání, ať hráč nemůže nic mačkat
        canvasGroup.blocksRaycasts = true; 

        while (time < duration)
        {
            time += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, time / duration);
            yield return null;
        }

        canvasGroup.alpha = targetAlpha;

        // Pokud jsme obrazovku rozsvítili, zase dovolíme klikání
        if (targetAlpha == 0f)
        {
            canvasGroup.blocksRaycasts = false;
        }
    }
}