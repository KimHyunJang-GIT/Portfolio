using System.Collections;

using UnityEngine;
using UnityEngine.Events;

using GameCore.Utils;

using GameLogic.Define;
using GameLogic.Datas;

public abstract class FadeBase : MonoBehaviour
{
    public bool mIsPlaying { get; protected set; }  // 현재 페이드가 진행 중인지 여부

    protected float mStart;    // 페이드 시작 값 (최소값 또는 최대값)
    protected float mMax;      // 페이드 최대 값
    protected float mMaxTime;  // 페이드 전체 시간
    protected float mCurrentTime;  // 현재 페이드 진행 시간
    protected Fade mState;     // 현재 페이드 상태

    protected UIFadeData mFadeData;  // 페이드 데이터 (지속 시간, 시작 지연 등)
    protected Coroutine mCoroutine;  // 페이드 코루틴

    // 페이드 실행을 위한 추상 메서드 (페이드 아웃 여부에 따라 실행)
    protected abstract IEnumerator FadeExcute(bool isFadeOut);

    // 페이드 실행을 위한 추상 메서드 (페이드 아웃 여부에 따라 실행)
    protected abstract void PlayFade(bool isFadeOut);

    /// <summary>
    /// 페이드 동작을 시작하는 메서드
    /// </summary>
    /// <param name="fadeData">페이드 데이터</param>
    public virtual void Play(UIFadeData fadeData)
    {
        mFadeData = fadeData;
        mIsPlaying = true;
        PlayFade(mFadeData.mFadeActionType != Fade.In);  // 페이드 인이 아니라면 페이드 아웃 시작
    }

    /// <summary>
    /// 페이드 아웃을 강제로 멈추고, 페이드 아웃을 실행하는 메서드
    /// </summary>
    /// <param name="time">페이드 아웃 지속 시간</param>
    /// <param name="stopOutCallBack">페이드 아웃 완료 콜백</param>
    public virtual void StopOutFade(float time, UnityAction stopOutCallBack)
    {
        mFadeData.mStartDelay = 0;  // 페이드 아웃 시작 전 지연 시간을 0으로 설정
        mFadeData.mDuration = time; // 페이드 아웃 지속 시간 설정
        mFadeData.mFadeOutCallBack = stopOutCallBack; // 페이드 아웃 완료 시 호출될 콜백 설정

        mMax = 0f;  // 최대값을 0으로 설정 (페이드 아웃 상태)

        StopCoroutine(mCoroutine);  // 기존 코루틴 종료
        mCoroutine = StartCoroutine(FadeExcute(true));  // 페이드 아웃 실행
    }

    /// <summary>
    /// 페이드 아웃을 즉시 종료하는 메서드
    /// </summary>
    public void ImmediatelyFinishFadeOut()
    {
        StopCoroutine(mCoroutine);  // 진행 중인 코루틴을 멈추고
        OnFadeOutFisnish();  // 페이드 아웃 완료 처리
    }

    /// <summary>
    /// 페이드 시작과 종료에 대한 설정을 초기화하는 메서드
    /// </summary>
    /// <param name="isFadeOut">페이드 아웃 여부</param>
    /// <param name="max">최대 값</param>
    /// <param name="min">최소 값</param>
    protected void SetPlayFade(bool isFadeOut, float max, float min)
    {
        mState = isFadeOut ? Fade.Out : Fade.In;  // 페이드 상태 설정
        mStart = isFadeOut ? min : max;           // 페이드 시작 값 설정
        mMax = isFadeOut ? max : min;             // 페이드 최대 값 설정

        if (gameObject != null)
        {
            mCoroutine = StartCoroutine(FadeExcute(isFadeOut));  // 페이드 동작 시작
        }
        else
        {
            mFadeData.mFadeInCallBack?.Invoke();  // 페이드 인 콜백 호출
            mFadeData.mFadeOutCallBack?.Invoke(); // 페이드 아웃 콜백 호출
        }
    }

    /// <summary>
    /// 페이드 종료 후 지연을 두고 다시 실행하는 메서드
    /// </summary>
    protected virtual void DelayTileEndInvoke()
    {
        PlayFade(false);  // 페이드 인 동작을 다시 시작
    }

    /// <summary>
    /// 페이드 아웃 완료 후 호출되는 메서드
    /// </summary>
    protected virtual void OnFadeOutFisnish()
    {
        if (mFadeData.mFadeActionType == Fade.InOut)
        {
            Invoke("DelayTileEndInvoke", mFadeData.mDelayTillEnd);  // 페이드 아웃 후 일정 시간 대기 후 페이드 인 실행
        }
        else
        {
            mIsPlaying = false;  // 페이드 완료
        }

        if (mFadeData.mFadeOutCallBack != null)
        {
            mFadeData.mFadeOutCallBack.Invoke();  // 페이드 아웃 완료 콜백 호출
            mFadeData.mFadeOutCallBack = null;    // 콜백 초기화
        }
    }

    /// <summary>
    /// 페이드 인이 완료된 후 호출되는 메서드
    /// </summary>
    protected virtual void OnFadeInFisnish()
    {
        if (mFadeData.mFadeInCallBack != null)
        {
            mFadeData.mFadeInCallBack.Invoke();  // 페이드 인 완료 콜백 호출
            mFadeData.mFadeInCallBack = null;    // 콜백 초기화
        }

        mIsPlaying = false;  // 페이드 완료
        mState = Fade.None;  // 페이드 상태 초기화
    }

    /// <summary>
    /// 객체가 비활성화될 때 호출되는 메서드
    /// </summary>
    protected void OnDisable()
    {
        mIsPlaying = false;  // 페이드 진행 상태 초기화
        CancelInvoke("DelayTileEndInvoke");  // 지연된 메서드 호출 취소
    }

    /// <summary>
    /// 현재 진행 중인 페이드의 동작 타입을 반환하는 메서드
    /// </summary>
    /// <returns>현재 페이드 동작 타입</returns>
    public Fade GetCurrentFadeActionType()
    {
        if (mFadeData != null)
        {
            return mFadeData.mFadeActionType;  // 페이드 동작 타입 반환
        }

        return Fade.None;  // 페이드 동작이 없으면 None 반환
    }

    /// <summary>
    /// 현재 애니메이션의 페이드 상태를 반환하는 메서드
    /// </summary>
    /// <returns>현재 애니메이션의 페이드 상태</returns>
    public Fade GetAniFadeState()
    {
        return mState;  // 현재 페이드 상태 반환
    }

}
