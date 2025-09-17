using System.Collections;

using UnityEngine;
using UnityEngine.Events;

using GameLogic.Extension;
using UnityEngine.UI;

public class AlphaFade : FadeBase
{
    [SerializeField]
    private Image mImageFade = null;

    public override void StopOutFade(float time, UnityAction stopOutCallBack)
    {
        mStart = mImageFade.color.a;
        base.StopOutFade(time, stopOutCallBack);
    }

    protected override void PlayFade(bool isFadeOut)
    {
        SetPlayFade(isFadeOut, 1f, 0f);
        if (mImageFade != null)
        {
            mImageFade.SetAlpha(mStart);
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

        while(mCurrentTime < mFadeData.mDuration)
        {
            mCurrentTime += Time.unscaledDeltaTime;
            if (mImageFade != null)
            {
                mImageFade.SetAlpha(mStart + ((mMax - mStart) * mCurrentTime / mFadeData.mDuration));
            }
            yield return null;
        }

        if (mImageFade != null)
        {
            mImageFade.SetAlpha(mMax);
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
