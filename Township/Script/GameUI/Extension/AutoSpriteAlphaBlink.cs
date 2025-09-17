using UnityEngine;
using System.Collections;

[RequireComponent(typeof(SpriteRenderer))]
public class AutoSpriteAlphaBlink : MonoBehaviour
{
    [Header("알파 값")]
    [Range(0, 1)] public float minAlpha = 0f; // 최소(꺼짐)
    [Range(0, 1)] public float maxAlpha = 1f; // 최대(켜짐)

    [Header("트윈 설정")]
    public float tweenTime = 0.6f;      // 알파 변화 속도(초)
    public float offDelay = 0.2f;       // 꺼진 뒤 유지(초)
    public float onDelay = 0.5f;        // 켜진 뒤 유지(초)
    public bool ignoreTimeScale = true; // 시간정지 무시할지

    private SpriteRenderer sr;
    private Coroutine co;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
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
        if (sr == null) return;
        Color c = sr.color;
        c.a = a;
        sr.color = c;
    }
}
