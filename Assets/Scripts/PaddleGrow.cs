using System.Collections;
using UnityEngine;

public class PaddleGrow : MonoBehaviour
{
    private Vector3 originalScale;
    private int activeStacks = 0;
    private float growAmount = 0f;
    private SpriteRenderer spriteRenderer;

    [Header("Blinking Settings")]
    public float blinkDuration = 2f;
    public float blinkSpeed = 0.2f;
    public Color blinkColor = Color.red;

    private Coroutine mainBlinkRoutine;
    private int activeBlinkers = 0;

    void Start()
    {
        originalScale = transform.localScale;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void ApplyGrow(float growUnits, float duration)
    {
        growAmount += growUnits;
        activeStacks++;

        UpdateScale();

        StartCoroutine(RemoveAfterDelay(growUnits, duration));
    }

    private IEnumerator RemoveAfterDelay(float growUnits, float delay)
    {
        float blinkStartTime = delay - blinkDuration;

        // Wait until it's time to blink
        if (blinkStartTime > 0f)
            yield return new WaitForSeconds(blinkStartTime);

        // Start blinking
        activeBlinkers++;
        if (mainBlinkRoutine == null)
        {
            mainBlinkRoutine = StartCoroutine(BlinkLoop());
        }

        // Wait for blink duration
        yield return new WaitForSeconds(blinkDuration);

        activeBlinkers = Mathf.Max(0, activeBlinkers - 1);

        if (activeBlinkers == 0 && mainBlinkRoutine != null)
        {
            StopCoroutine(mainBlinkRoutine);
            mainBlinkRoutine = null;
            SetVisible(true);
        }

        // Then shrink
        activeStacks = Mathf.Max(0, activeStacks - 1);
        growAmount -= growUnits;
        growAmount = Mathf.Max(0f, growAmount);

        UpdateScale();
    }

    private IEnumerator BlinkLoop()
    {
        bool visible = true;

        while (true)
        {
            visible = !visible;
            SetVisible(visible);
            yield return new WaitForSeconds(blinkSpeed);
        }
    }

    private void UpdateScale()
    {
        float totalWidth = originalScale.x + growAmount;

        transform.localScale = new Vector3(
            totalWidth,
            originalScale.y,
            originalScale.z
        );
    }

    private void SetVisible(bool visible)
    {
        if (spriteRenderer == null) return;
        spriteRenderer.color = visible ? Color.white : blinkColor;
    }
}
