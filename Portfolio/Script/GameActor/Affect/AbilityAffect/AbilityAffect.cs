using System.Collections.Generic;

using UnityEngine;

using Portfolio.Datas;
using Portfolio.Extension;

/// <summary>
/// 액터 능력치 상태효과
/// </summary>
public class AbilityAffect : ActorAffect
{
	protected float mAffectValue = 0f;
	protected Coroutine mRepeatRoutine = null;

	// 도트 이펙트 리스트
	protected List<int> mRepeatEffects = new List<int>();

	public AbilityAffect(BattleActor actor, ActorSkill skill) : base(actor, skill)
	{
	}

    /// <summary>
    /// 상태이상 시전
    /// </summary>
    /// <param name="atkActor"></param>
    /// <param name="affectData"></param>
    /// <param name="castData"></param>
    /// <returns></returns>
    public override bool Init(GameActor atkActor, AffectData affectData, AffCastData castData)
	{
        // 상태 적용값
        mAffectValue = affectData.GetValueLv(Level);

        if (!base.Init(atkActor, affectData, castData))
		{
			return false;
		}
        return true;
	}

    /// <summary>
    /// 상태이상 시전
    /// </summary>
    /// <returns></returns>
    public override bool StartCasting()
    {
        if (!base.StartCasting())
        {
            return false;
        }

        // 액티브형 시전 타입
        float duration = mAffectData.GetDurationLv(1);
        if (duration > Mathf.Epsilon)
        {
            // 반복 시전 TickCount 설정
            if (mAffectData.tick > 0)
            {    
                // 기존 타이머 초기화
                StopRepeatEffects();
                // 반복 시전 콜백 초기화
                if (mRepeatRoutine != null)
                {
                    CancelInvoke(mRepeatRoutine);
                }
                int repeateCount = mAffectData.tick;// Mathf.FloorToInt(duration / mAffectData.tick);
                mRepeatRoutine = InvokeRepeating(RepeateCastingRoutine, 1f, 1f, repeateCount);
            }
            else
            {
                ProcCastingRoutine();
            }
        }
        else
        {
            ProcCastingRoutine();
            // 무한 시전 타입이 아니면 상태이상 즉시 해제
            StopCasting();
        }

        return true;
    }

    /// <summary>
    /// 상태이상 해제
    /// </summary>
    /// <returns></returns>
    public override bool StopCasting()
	{		
		if (!base.StopCasting())
		{
			return false;
		}

		// 도트 이펙트 제거
		StopRepeatEffects();

        // 반복 시전 콜백 초기화
        if (mRepeatRoutine != null)
        {
			CancelInvoke(mRepeatRoutine);
        }
		mRepeatRoutine = null;
		return true;
	}    
   
    /// <summary>
    /// 반복 시전 시간에 호출
    /// </summary>
    protected virtual void RepeateCastingRoutine()
	{	
		// 반복 시전 이펙트 출력
		int effectID = mAffectData.dotEffect;
		if (effectID > 0)
		{
			// 도트 이펙트 제거
			StopRepeatEffects();
		}
	}

    /// <summary>
    /// 시전중인 도트 이펙트 제거
    /// </summary>
    protected virtual void StopRepeatEffects()
	{
        if (!mRepeatEffects.IsNullOrEmpty())
        {
            mRepeatEffects.Clear();
        }
	}

}
