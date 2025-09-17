using System.Collections;

using UnityEngine;
using UnityEngine.Events;

using GameLogic.Datas;

public class ScaleFade : FadeBase
{
    [SerializeField]
    private GameObject mScaleObject = null;

    private float mScale;

    public override void StopOutFade(float time, UnityAction stopOutCallBack)
    {
        mStart = mScale;
        base.StopOutFade(time, stopOutCallBack);
    }

    protected override void PlayFade(bool isFadeOut)
    {
        if (isFadeOut == false)
        {
            UIFade.FadeIn(  mFadeData.mDuration,
                            mFadeData.mStartDelay,
                            mFadeData.mDelayTillEnd);

            mIsPlaying = false;
        }
        else
        {
            SetPlayFade(isFadeOut, 0f, 1f);
            if (mScaleObject != null)
            {
                mScaleObject.transform.localScale = Vector3.one * mStart;
            }
        }
    }

    protected override IEnumerator FadeExcute(bool isFadeOut)
    {
        yield return null;

        mCurrentTime = 0;
        if (mFadeData.mStartDelay != 0)
        {
            yield return new WaitForSeconds(mFadeData.mStartDelay);
        }

        yield return null;

        while (mCurrentTime < mFadeData.mDuration)
        {
            mCurrentTime += Time.unscaledDeltaTime;
            if (mScaleObject != null)
            {
                mScale = mStart + ((mMax - mStart) * mCurrentTime / mFadeData.mDuration);
                mScaleObject.transform.localScale = Vector3.one * mScale;
            }
            yield return null;
        }

        if (mScaleObject != null)
        {
            mScaleObject.transform.localScale = Vector3.one * mMax;
        }

        if (isFadeOut)
        {
            OnFadeOutFisnish();
        }
        else
        {
            OnFadeInFisnish();
        }
    }
}
