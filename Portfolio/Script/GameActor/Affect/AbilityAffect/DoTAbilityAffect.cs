using UnityEngine;

using Portfolio.Utils;
using Portfolio.Define;
using Portfolio.Extension;

/// <summary>
/// 도트형 능력치 상태효과
/// </summary>
public class DoTAbilityAffect : AbilityAffect
{
	/// <summary>
	/// 생성자
	/// </summary>
	/// <param name="actor"></param>
	public DoTAbilityAffect(BattleActor actor, ActorSkill skill) : base(actor, skill)
	{
	}   

    /// <summary>
    /// 상태효과 시전 호출
    /// </summary>
    protected override void ProcCastingRoutine()
	{
        if (mActor.IsDead())
        {
            return;
        }

		// 도트 상태효과 처리
		if (Mathf.Approximately(mAffectValue, 0f) == false)
            dotAR();

		base.ProcCastingRoutine();
	}

	/// <summary>
	/// 상태효과 반복 시전시에 호출됨
	/// </summary>
	protected override void RepeateCastingRoutine()
	{	
		ProcCastingRoutine();

		base.RepeateCastingRoutine();
	}


    private void dotAR()
    {
        int attackPower = GetAttackPower();
        int damage = Mathf.RoundToInt((float)attackPower * mAffectValue);
        SetDotDamage(mSkill, damage);
    }

    private void dotTR()
    {
        int baseHP = mActor.GetAbility().MaxHP;
        int damage = Mathf.RoundToInt((float)baseHP * mAffectValue);
        SetDotDamage(mSkill, damage);
    }

    /// <summary>
    /// 도트 데미지 처리
    /// </summary>
    private void SetDotDamage(ActorSkill skill, int damage)
    {
        // 본인, 봇, 레벨프랍 액터만 적용
        if (mActor.IsMainPlayer() || mActor.IsBot())
        {
            // 데미지 적용
            mActor.SetDamage(10);
        }
    }
}
