using UnityEngine;
using UnityEngine.Events;

using Portfolio.Utils;
using Portfolio.Define;
using Portfolio.Extension;

/// <summary>
/// 능력치 스탯형 상태효과
/// </summary>
public class StatAbilityAffect : AbilityAffect
{
    private float mAffectAccuValue = 0f;
    private UnityAction<float> mRestoreCallback = null;

    /// <summary>
    /// 생성자
    /// </summary>
    /// <param name="actor"></param>
    public StatAbilityAffect(BattleActor actor, ActorSkill skill) : base(actor, skill)
	{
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
        StopCastingRoutine();
        return true;
    }


    /// <summary>
    /// 상태효과 반복 시전시에 호출됨
    /// </summary>
    protected override void RepeateCastingRoutine()
    {
        ProcCastingRoutine();
        base.RepeateCastingRoutine();
    }


    /// <summary>
    /// 상태효과 시전 호출
    /// </summary>
    protected override void ProcCastingRoutine()
    {
        // 사망상태 체크
        if (mActor == null || mActor.IsDead())
        {
            return;
        }

        // 능력치 스탯 증감소 처리
        base.ProcCastingRoutine();
    }


    /// <summary>
    /// 상태효과 시전 중단
    /// </summary>
    protected override void StopCastingRoutine()
    {
        // 상태에 따른 복원처리
        if (mRestoreCallback != null)
        {
            mRestoreCallback.Invoke(mAffectAccuValue);
            mRestoreCallback = null;
        }

        DLogger.TLog($"상태복원[{mAffectData.affectName}] : [{mAffectOption.affectName}] 스탯을 [{-mAffectAccuValue}] 보정수치 되돌림");
        base.StopCastingRoutine();
    }

}
