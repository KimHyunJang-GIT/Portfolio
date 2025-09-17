using UnityEngine;
using UnityEngine.UI;
using System.Collections;

[RequireComponent(typeof(Image))]
public class AutoAlphaBlinkForUGUIImage : MonoBehaviour
{
    [Header("알파 값")]
    [Range(0, 1)] public float minAlpha = 0f;
    [Range(0, 1)] public float maxAlpha = 1f;

    [Header("트윈 설정")]
    public float tweenTime = 0.6f;      // 알파 변화 시간(초)
    public float offDelay = 0.2f;       // 꺼짐 상태 유지(초)
    public float onDelay = 0.5f;        // 켜짐 상태 유지(초)
    public bool ignoreTimeScale = true; // 시간정지에도 작동할지

    private Image image;
    private Coroutine co;

    void Awake()
    {
        image = GetComponent<Image>();
        SetAlpha(maxAlpha);
    }

    void OnEnable()
    {
        co = StartCoroutine(AlphaBlinkRoutine());
    }

    void OnDisable()
    {
        if (co != null) StopCoroutine(co);
    }

    IEnumerator AlphaBlinkRoutine()
    {
        while (true)
        {
            // Fade out (켜짐 → 꺼짐)
            yield return StartCoroutine(AlphaTween(maxAlpha, minAlpha, tweenTime));
            yield return WaitSec(offDelay);

            // Fade in (꺼짐 → 켜짐)
            yield return StartCoroutine(AlphaTween(minAlpha, maxAlpha, tweenTime));
            yield return WaitSec(onDelay);
        }
    }

    IEnumerator AlphaTween(float from, float to, float time)
    {
        float t = 0f;
        SetAlpha(from);
        while (t < time)
        {
            t += ignoreTimeScale ? Time.unscaledDeltaTime : Time.deltaTime;
            float lerp = Mathf.Clamp01(t / time);
            SetAlpha(Mathf.Lerp(from, to, lerp));
            yield return null;
        }
        SetAlpha(to);
    }

    IEnumerator WaitSec(float sec)
    {
        float t = 0f;
        while (t < sec)
        {
            t += ignoreTimeScale ? Time.unscaledDeltaTime : Time.deltaTime;
            yield return null;
        }
    }

    void SetAlpha(float a)
    {
        if (image == null) return;
        var c = image.color;
        c.a = a;
        image.color = c;
    }
}
