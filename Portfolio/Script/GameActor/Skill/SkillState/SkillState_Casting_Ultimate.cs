using UnityEngine;



public class SkillState_Casting_Ultimate : SkillState_Casting
{
    float mTimeout = 0f;
    float mDuation = 2f;
  
    /// <summary>
    /// 스킬 상태 생성자
    /// </summary>
    /// <param name="skill"></param>
    public SkillState_Casting_Ultimate(ActiveSkill skill) : base (skill)
	{
	}

    /// <summary>
    /// 스킬 상태 전환
    /// </summary>
    /// <param name="targetActor"></param>
    /// <returns></returns>
    public override bool OnEnter()
	{
		if (base.OnEnter() == false)
		{
			return false;
		}

        mTimeout = Time.time + mDuation;
        mActor.GetSkillController().normalSkill?.Cancel();

        mActor.AddCondition(ActorConditionType.DontAttack);
        mActor.AddCondition(ActorConditionType.Battle);
        mActor.GetAbility().SkillGauge = 0f;

        return true;
	}


    /// <summary>
    /// 스킬 상태 해제
    /// </summary>
    /// <returns></returns>
    public override bool OnExit()
	{
        if (base.OnExit() == false)
		{
			return false;
		}

        mActor.RemoveCondition(ActorConditionType.DontAttack);
        mActor.RemoveCondition(ActorConditionType.Battle);
        if (mActor is BattlePlayer battlePlayer)
        {
            if (mActor.Conditions.HasCondition(ActorConditionType.Battle) == false)
            {
                battlePlayer.IsRecoveryState = true;
            }
        }
        mActor.GetActionController().PlayIdleAction();
        return true;
	}

    /// <summary>
    /// 스킬 상태 업데이트
    /// </summary>
    /// <returns></returns>
    public override bool Update()
	{
        if (!base.Update())
        {
            return false;
        }
        
		// 스킬 시전 상태 종료시간 검사
		if (mTimeout <= Time.time)
        {
            mSkill.ChangeState(SkillStateType.Idle);
            return false;
        }
		return true;
	}

    /// <summary>
    /// 스킬 상태 취소
    /// </summary>
    /// <returns></returns>
    public override bool OnCancel()
	{		
		if (!base.OnCancel()) 
        {
			return false;
		}

        mTimeout = Time.time;
        mSkill.GetWeapon()?.CeaseFire();
		mSkill.ChangeState(SkillStateType.Idle);
		return true;
	}

    /// <summary>
    /// 스킬 전환 가능한 타입 검사
    /// 스킬상태 블록킹 처리
    /// </summary>
    /// <param name="state"></param>
    /// <returns></returns>
    public override bool CanCancel()
	{
		if (base.CanCancel() == false)
		{
			return false;
		}
		return (mTimeout > Time.time) ? false : true;
	}


}