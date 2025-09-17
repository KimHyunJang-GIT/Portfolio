using System.Collections;

using UnityEngine;

/// <summary>
/// 상태효과 코루틴 정의
/// </summary>
public partial class ActorAffect
{
    /// <summary>
    /// // 코루틴 호출
    /// </summary>
    /// <param name="routine"></param>
    /// <returns></returns>
    public Coroutine StartCoroutine(IEnumerator routine)
    {
        if (mAffectController == null)
        {
            return null;
        }
        return mAffectController.StartCoroutine(routine);
    }

    /// <summary>
    /// 코루틴 정지
    /// </summary>
    /// <param name="routine"></param>
    public void StopCoroutine(Coroutine routine)
    {
        if (mAffectController != null)
        {
            mAffectController.StopCoroutine(routine);
        }
    }

    /// <summary>
    /// 코루틴 이벤트 time 대기후 1회 호출
    /// </summary>
    /// <param name="callback"></param>
    /// <param name="time"></param>
    /// <returns></returns>
    protected Coroutine Invoke(System.Action callback, float time)
    {
        if (mAffectController == null)
        {
            return null;
        }
        return mAffectController.Invoke(callback, time);
    }

    /// <summary>
    /// 코루틴 이벤트 반복 호출 
    /// count 횟수 만큼 time 시간마다 반복호출
    /// </summary>
    /// <param name="callback"></param>
    /// <param name="time"></param>
    /// <param name="count"></param>
    /// <returns></returns>
    protected Coroutine InvokeRepeating(System.Action callback, float delay, float time, int count)
    {
        if (mAffectController == null)
        {
            return null;
        }
        return mAffectController.InvokeRepeating(callback, delay, time, count);
    }

    /// <summary>
    /// 코루틴 호출 정지
    /// </summary>
    /// <param name="routine"></param>
    protected void CancelInvoke(Coroutine routine)
    {
        if (mAffectController != null)
        {
            mAffectController.CancelInvoke(routine);
        }
    }
}