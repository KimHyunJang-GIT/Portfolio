using UnityEngine;
using UnityEngine.Events;

using GameLogic.Extension;
using GameLogic.Management;
using GameLogic.Define;
using GameLogic.Types;
using GameCore.Utils;
using GameLogic.Datas;

public class UIFade
{
    public static UIFullFade mFade;

    /// <summary>
    /// UI 페이드 인과 페이드 아웃을 동시에 수행하는 함수
    /// </summary>
    /// <param name="fadeAction">페이드 상태</param>
    /// <param name="mFadeOutCallBack">페이드 아웃 완료 콜백</param>
    /// <param name="duration">페이드 지속 시간</param>
    /// <param name="startDelay">페이드 시작 전 대기 시간</param>
    /// <param name="delayTillEnd">페이드 종료 후 대기 시간</param>
    public static void FadeInOut(FadeState state,
                                UnityAction mFadeOutCallBack,
                                float duration = 0.5f,
                                float startDelay = 0f,
                                float delayTillEnd = 0.5f)
    {
        UIFadeData fadeData = new UIFadeData();
        fadeData.mState = state;
        fadeData.mFadeActionType = Fade.InOut;
        fadeData.mDuration = duration;
        fadeData.mStartDelay = startDelay;
        fadeData.mDelayTillEnd = delayTillEnd;
        fadeData.mFadeOutCallBack = mFadeOutCallBack;

        FadeAction(fadeData);
    }

    /// <summary>
    /// UI 페이드 아웃을 수행하는 함수
    /// </summary>
    /// <param name="fadeAction">페이드 상태</param>
    /// <param name="duration">페이드 지속 시간</param>
    /// <param name="startDelay">페이드 시작 전 대기 시간</param>
    public static void FadeOut(FadeState state,
                               UnityAction fadeOutCallBack,
                               float duration = 0.5f,
                               float startDelay = 0)
    {
        UIFadeData fadeData = new UIFadeData();
        fadeData.mState = state;
        fadeData.mFadeActionType = Fade.Out;
        fadeData.mDuration = duration;
        fadeData.mStartDelay = startDelay;
        fadeData.mFadeOutCallBack = fadeOutCallBack;

        FadeAction(fadeData);
    }

    /// <summary>
    /// UI 페이드 인을 수행하는 함수
    /// </summary>
    /// <param name="duration">페이드 지속 시간</param>
    /// <param name="delayStart">페이드 시작 전 대기 시간</param>
    /// <param name="delayTillEnd">페이드 종료 후 대기 시간</param>
    public static void FadeIn(float duration = 0.5f,
                               float delayStart = 0,
                               float delayTillEnd = 0)
    {
        UIFadeData fadeData = new UIFadeData();
        fadeData.mState = FadeState.ALPHA;
        fadeData.mFadeActionType = Fade.In;
        fadeData.mDuration = duration;
        fadeData.mStartDelay = delayStart;
        fadeData.mDelayTillEnd = delayTillEnd;

        FadeAction(fadeData);
    }

    /// <summary>
    /// 페이드 동작을 수행하는 내부 함수
    /// </summary>
    /// <param name="fadeData">페이드 데이터</param>
    public static void FadeAction(UIFadeData fadeData)
    {
        if (fadeData == null)
        {
            return;
        }

        if (null == mFade)
        {
            mFade = UIManager.Instance.OpenModalWindow<UIFullFade>("UI/Fade", SortingLayerType.Overlay);
        }

        if (mFade != null)
        {
            if (mFade.CanFadeAction(fadeData.mFadeActionType))
            {
                mFade.gameObject.SetActiveSelf(true);
                mFade.SetFadeData(fadeData);
            }
            else
            {
                DLogger.Error($"페이드 중에는 다른 페이드 작업을 수행할 수 없습니다. 현재 상태: {mFade.GetPlayingType()} 새로운 페이드 작업: {fadeData.mFadeActionType}");
            }
        }
    }

    /// <summary>
    /// 현재 진행 중인 페이드 동작이 주어진 상태와 동일한지 확인하는 함수
    /// </summary>
    /// <param name="state">비교할 페이드 상태</param>
    /// <returns>동일한 상태일 경우 true, 아니면 false</returns>
    public static bool IsEqualPalyingType(Fade state)
    {
        if (null != mFade)
        {
            return mFade.GetPlayingType() == state;
        }

        return false;
    }

    /// <summary>
    /// 현재 진행 중인 페이드 동작이 주어진 상태와 동일한지 확인하는 함수
    /// </summary>
    /// <param name="state">비교할 페이드 상태</param>
    /// <returns>동일한 상태일 경우 true, 아니면 false</returns>
    public static bool IsPalying()
    {
        if (null != mFade)
        {
            return mFade.GetPlayingType() !=  Fade.None;
        }

        return false;
    }
}


/// <summary>
/// UI에서 페이드 동작을 처리하는 클래스
/// </summary>
public class UIFullFade : UIBase
{
    [SerializeField]
    private FadeBase[] mFadeArray = null;  // 페이드 종류 배열

    private FadeBase mCurrentFade;          // 현재 진행 중인 페이드

    private UIFadeData mFadeData;    // 페이드 데이터

    /// <summary>
    /// 페이드 데이터를 설정하고, 해당 페이드 동작을 시작하는 함수
    /// </summary>
    /// <param name="data">페이드 데이터</param>
    public void SetFadeData(UIFadeData data)
    {
        if (data != null)
        {
            mFadeData = data;
            mFadeData.mFadeInCallBack = Close;
            SetFade();
            if (mCurrentFade != null)
            {
                mCurrentFade.Play(mFadeData);
            }
        }
        else
        {
            Close();
        }
    }

    /// <summary>
    /// 주어진 페이드 동작이 가능한지 확인하는 함수
    /// </summary>
    /// <param name="fadeAction">페이드 동작</param>
    /// <returns>가능하면 true, 불가능하면 false</returns>
    public bool CanFadeAction(Fade fadeAction)
    {
        if (mCurrentFade != null)
        {
            Fade playingType = GetPlayingType();
            if (fadeAction == Fade.In && playingType == Fade.Out && isFeadIsPlaying())
            {
                mCurrentFade.ImmediatelyFinishFadeOut();
            }

            return !mCurrentFade.mIsPlaying;
        }

        return true;
    }

    /// <summary>
    /// 현재 페이드가 진행 중인지 확인하는 함수
    /// </summary>
    /// <returns>진행 중이면 true, 아니면 false</returns>
    public bool isFeadIsPlaying()
    {
        if (mCurrentFade != null)
        {
            return mCurrentFade.mIsPlaying;
        }

        return false;
    }

    /// <summary>
    /// 현재 진행 중인 페이드 타입을 가져오는 함수
    /// </summary>
    /// <returns>현재 진행 중인 페이드 타입</returns>
    public Fade GetPlayingType()
    {
        if (mCurrentFade == null)
        {
            return Fade.None;
        }

        switch (mCurrentFade.GetCurrentFadeActionType())
        {
            case Fade.InOut:
                if (mCurrentFade.GetAniFadeState() == Fade.None)
                {
                    return Fade.None;
                }
                else
                {
                    return Fade.InOut;
                }
            case Fade.Out:
                return Fade.Out;
            case Fade.In:
                if (mCurrentFade.GetAniFadeState() == Fade.None)
                {
                    return Fade.None;
                }
                else
                {
                    return Fade.In;
                }
        }

        return Fade.None;
    }

    /// <summary>
    /// 페이드 설정을 적용하고 활성화하는 함수
    /// </summary>
    private void SetFade()
    {
        mCurrentFade = null;
        if (false == mFadeArray.IsNullOrEmpty())
        {
            int index = (int)mFadeData.mState;
            for (int i = 0; i < mFadeArray.Length; ++i)
            {
                mFadeArray[i].SetActiveSelf(index == i);
                if (index == i)
                {
                    mCurrentFade = mFadeArray[i];
                }
            }
        }
    }

    /// <summary>
    /// ESC키 입력을 처리하는 함수 (필요 시 재정의 가능)
    /// </summary>
    /// <returns>ESC키를 처리했을 경우 true</returns>
    public override bool OnKeyEscapeExcute()
    {
        return true;
    }

    /// <summary>
    /// ESC키가 실행될 수 있는지 확인하는 함수
    /// </summary>
    /// <returns>ESC키 실행 여부</returns>
    public override bool IsKeyEscapeExcute()
    {
        return true;
    }

    /// <summary>
    /// 페이드 동작을 종료하고 UI를 닫는 함수
    /// </summary>
    public override void Close()
    {
        base.Close();
    }
}
