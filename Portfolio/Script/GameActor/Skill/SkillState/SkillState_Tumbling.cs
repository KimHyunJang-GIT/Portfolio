using UnityEngine;


public class SkillState_Tumbling : SkillState_Casting
{
    public override SkillStateType GetStateType() => SkillStateType.Casting;

    // 스킬 캐스팅 시간
    float mTimeout = 0f;
    float mDuation = 2f;


    public SkillState_Tumbling(ActiveSkill skill) : base(skill)
    {
    }


    public override bool OnEnter()
    {
        if (base.OnEnter() == false)
        {
            return false;
        }

        mTimeout = Time.time + mDuation;
        mActor.GetSkillController().normalSkill?.Cancel();
        mActor.GetSkillController().ultimateSkill?.Cancel();

        mActor.AddCondition(ActorConditionType.DontAttack);
        mActor.AddCondition(ActorConditionType.DontSkill);

        mActor.GetActionController().SetForceAction(ActionCode.Tumbling);

        return true;
    }



    public override bool OnExit()
    {
        if (base.OnExit() == false)
        {
            return false;
        }

        mActor.RemoveCondition(ActorConditionType.DontAttack);
        mActor.RemoveCondition(ActorConditionType.DontSkill);

        return true;
    }


    public override bool Update()
    {
        if (!base.Update())
        {
            return false;
        }

        // 스킬 시전 상태 종료시간 검사
        if (mTimeout <= Time.time)
        {
            mSkill.ChangeState(SkillStateType.Cooltime);
            return false;
        }
        return true;
    }



    public override bool OnCancel()
    {
        if (!base.OnCancel())
        {
            return false;
        }

        mTimeout = Time.time;

        // 스킬 상태 초기화
        mSkill.ChangeState(SkillStateType.Cooltime);
        return true;
    }



    public override bool CanCancel()
    {
        if (base.CanCancel() == false)
        {
            return false;
        }
        return (mTimeout > Time.time) ? false : true;
    }

}
