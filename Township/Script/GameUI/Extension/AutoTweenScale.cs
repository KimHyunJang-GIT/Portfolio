using UnityEngine;
using System.Collections;

public class AutoTweenScale : MonoBehaviour
{
    [Header("스케일 값")]
    public Vector3 minScale = Vector3.one * 1.0f; // 최소 스케일
    public Vector3 maxScale = Vector3.one * 1.2f; // 최대 스케일

    [Header("트윈 설정")]
    public float tweenTime = 0.5f;      // 변화 소요 시간(초)
    public float minDelay = 0.2f;       // 최소상태 유지(초)
    public float maxDelay = 0.2f;       // 최대상태 유지(초)
    public bool ignoreTimeScale = true; // 시간 정지 무시

    private Coroutine co;

    void OnEnable()
    {
        co = StartCoroutine(TweenScaleRoutine());
    }

    void OnDisable()
    {
        if (co != null) StopCoroutine(co);
    }

    IEnumerator TweenScaleRoutine()
    {
        while (true)
        {
            // 1. 커졌다(최대) → 작아졌다(최소)
            yield return StartCoroutine(ScaleTween(maxScale, minScale, tweenTime));
            yield return WaitSec(minDelay);

            // 2. 작아졌다(최소) → 커졌다(최대)
            yield return StartCoroutine(ScaleTween(minScale, maxScale, tweenTime));
            yield return WaitSec(maxDelay);
        }
    }

    IEnumerator ScaleTween(Vector3 from, Vector3 to, float time)
    {
        float t = 0f;
        transform.localScale = from;
        while (t < time)
        {
            t += ignoreTimeScale ? Time.unscaledDeltaTime : Time.deltaTime;
            float lerp = Mathf.Clamp01(t / time);
            transform.localScale = Vector3.Lerp(from, to, lerp);
            yield return null;
        }
        transform.localScale = to;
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
}