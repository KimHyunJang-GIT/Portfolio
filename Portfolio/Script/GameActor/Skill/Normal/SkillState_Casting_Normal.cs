using UnityEngine;

using Portfolio.Datas;
using Portfolio.Extension;
using Portfolio.Define;


public class SkillState_Casting_Normal : SkillState_Casting
{
    NormalSkill mNormalSkill = null;
    NormalWeapon mNormalWeapon = null;
    bool mFiring = false;


    public SkillState_Casting_Normal(ActiveSkill skill) : base(skill)
    {
        mNormalSkill = skill as NormalSkill;
        mNormalWeapon = mWeapon as NormalWeapon;
        mFiring = false;
    }


    public override bool OnEnter()
    {
        if (base.OnEnter() == false)
        {
            return false;
        }

        mFiring = true;
        mActor.AddCondition(ActorConditionType.Battle);

        return true;
    }


    public override bool OnExit()
    {
        if (base.OnExit() == false)
        {
            return false;
        }

        mActor.RemoveCondition(ActorConditionType.Battle);
        if (mActor is BattlePlayer battlePlayer)
        {
            if (mActor.Conditions.HasCondition(ActorConditionType.Battle) == false)
            {
                battlePlayer.IsRecoveryState = true;
            }
        }
        return true;
    }


    public override bool Update()
    {
        if (!base.Update())
        {
            return false;
        }

        // 스킬 시전 상태 종료시간 검사
        if (mWeapon != null && mWeapon.IsEmptyMagazine())
        {
            if (mNormalSkill.CanReload())
                mSkill.ChangeState(SkillStateType.Reloading);
        }
        else if (mFiring == false)
        {
            mSkill.ChangeState(SkillStateType.Idle);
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

        if (mWeapon != null && mWeapon.IsEmptyMagazine())
        {
            mSkill.StartCooltime();
        }
        else
            mSkill.ChangeState(SkillStateType.Idle);
        return true;
    }


    public override bool CanCancel()
    {
        if (base.CanCancel() == false)
        {
            return false;
        }
        switch (mNormalWeapon.SubState)
        {
            case WeaponSubState.COMPLETED:
                return true;
            default:
                return false;
        }
    }
}
