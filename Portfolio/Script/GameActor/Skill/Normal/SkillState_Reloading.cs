using UnityEngine;

using Portfolio.Datas;
using Portfolio.Extension;


public class SkillState_Reloading : SkillState
{
    public override SkillStateType GetStateType() => SkillStateType.Reloading;

    NormalWeapon mNormalWeapon = null;
    float mTimeout = 1f;
    bool mIsDone = false;

    public SkillState_Reloading(ActiveSkill skill) : base(skill)
    {
        mNormalWeapon = skill.GetWeapon() as NormalWeapon;
    }


    public override bool OnEnter()
    {
        if (base.OnEnter() == false)
        {
            return false;
        }

        mNormalWeapon.StartReload();
        mActor.GetActionController().SetReloadParameter(true);

        mIsDone = false;

        return true;
    }


    public override bool OnExit()
    {
        if (base.OnExit() == false)
        {
            return false;
        }

        mActor.GetActionController().SetReloadParameter(false);
        return true;
    }


    public override bool OnCancel()
    {
        if (base.OnCancel() == false)
            return false;

        if (mActor.Conditions.HasCondition(ActorConditionType.CC))
        {
            mNormalWeapon.CancelReload(true);
        }
        mSkill.ChangeState(SkillStateType.Idle);
        return true;
    }


    public override bool CanCancel()
    {
        return true;
    }


    public override bool Update()
    {
        if (!base.Update())
        {
            return false;
        }

        // 스킬 시전 상태 종료시간 검사
        if (mIsDone == false && mTimeout <= Time.time)
        {
            mActor.GetActionController().SetReloadParameter(false);
            mIsDone = true;
        }
        return true;
    }
}
