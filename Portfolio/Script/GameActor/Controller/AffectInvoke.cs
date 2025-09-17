using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Portfolio.Utils;
using Portfolio.Datas;
using Portfolio.Define;
using Portfolio.Extension;

/// <summary>
/// 액터 오브젝트 상태효과 컨트롤러 컴포넌트
/// </summary>
public partial class AffectController : ActorController
{	    
    #region Invoke 대체 함수

    /// <summary>
    /// 코루틴 이벤트 호출
    /// </summary>
    /// <param name="callbackFunc"></param>
    /// <param name="time"></param>
    /// <returns></returns>
    public Coroutine Invoke(System.Action callbackFunc, float time)
	{
        if (callbackFunc == null)
        {
            return null;
        }
		return StartCoroutine(ExecuteAfterTime(callbackFunc, time));
	}

    /// <summary>
    /// 코루틴 이벤트 반복 호출
    /// 설정한 시간뒤에 함수를 호출하고, repeatRate마다 반복적으로 호출
    /// </summary>
    /// <param name="callbackFunc"></param>
    /// <param name="time"></param>
    /// <param name="count"></param>
    /// <returns></returns>
    public Coroutine InvokeRepeating(System.Action callbackFunc, float delay, float time, int count)
	{
        if (callbackFunc == null)
        {
            return null;
        }
		return StartCoroutine(ExecuteRepeatTime(callbackFunc, delay, time, count));
	}

    /// <summary>
    /// 코루틴 이벤트 호출 정지
    /// </summary>
    /// <param name="routine"></param>
    public void CancelInvoke(Coroutine routine)
	{
        if (routine != null)
        {
            StopCoroutine(routine);
        }
	}

    /// <summary>
    /// 타임 이벤트 코루틴
    /// </summary>
    /// <param name="callbackFunc"></param>
    /// <param name="delay"></param>
    /// <returns></returns>
    private IEnumerator ExecuteAfterTime(System.Action callbackFunc, float delay)
	{		
		yield return new WaitForSeconds(delay);
		callbackFunc();
	}

    /// <summary>
    /// 이벤트 코루틴
    /// </summary>
    /// <param name="callbackFunc"></param>
    /// <param name="time"></param>
    /// <param name="count"></param>
    /// <returns></returns>
    private IEnumerator ExecuteRepeatTime(System.Action callbackFunc, float delay, float time, int count)
	{
        if (delay > 0f)
        {
            yield return new WaitForSeconds(delay);
        }
        // repeatRate마다 반복 호출
        do
        {
            if (callbackFunc != null)
            {
                callbackFunc();
            }

			if (--count > 0)
				yield return new WaitForSeconds(time);
			else
				yield return null;
		} while(count > 0);
	}

    #endregion //Invoke 대체 함수
}