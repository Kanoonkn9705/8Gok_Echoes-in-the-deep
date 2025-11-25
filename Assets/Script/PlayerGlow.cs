using UnityEngine;
using System.Collections;

[RequireComponent(typeof(SpriteRenderer))]
public class PlayerGlow : MonoBehaviour
{
    private SpriteRenderer sr;
    private Color originalColor;
    private Coroutine glowRoutine;
    private bool isPaused = false;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null)
            originalColor = sr.color;
    }

    /// <summary>
    /// Makes the player glow with the specified color for the duration.
    /// </summary>
    public void StartGlow(Color glowColor, float duration)
    {
        if (glowRoutine != null)
            StopCoroutine(glowRoutine);

        glowRoutine = StartCoroutine(GlowRoutine(glowColor, duration));
    }

    /// <summary>
    /// Temporarily pause the glow effect (used during hit animation).
    /// </summary>
    public void PauseGlow(float duration)
    {
        StartCoroutine(PauseRoutine(duration));
    }

    private IEnumerator PauseRoutine(float duration)
    {
        isPaused = true;
        yield return new WaitForSeconds(duration);
        isPaused = false;
    }

    private IEnumerator GlowRoutine(Color glowColor, float duration)
    {
        float t = 0f;
        float pulseSpeed = 2f;

        while (t < duration)
        {
            if (!isPaused)
            {
                float lerp = (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f;
                sr.color = Color.Lerp(originalColor, glowColor, lerp);
            }

            t += Time.deltaTime;
            yield return null;
        }

        sr.color = originalColor;
        glowRoutine = null;
    }
}
