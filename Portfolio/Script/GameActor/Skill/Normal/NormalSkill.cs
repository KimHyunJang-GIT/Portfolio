using UnityEngine;
using System.Collections.Generic;

using Portfolio.Utils;
using Portfolio.Datas;
using Portfolio.Define;
using Portfolio.Extension;

public class NormalSkill : ActiveSkill
{
    NormalWeapon mNormalWeapon = null;

	public NormalSkill(BattleActor actor) : base(actor)
    {
    }

    public override void Init()
    {
        base.Init();

        mStates.Add(SkillStateType.Idle, new SkillState_Idle_Normal(this));
        mStates.Add(SkillStateType.Casting, new SkillState_Casting_Normal(this));
        mStates.Add(SkillStateType.Reloading, new SkillState_Reloading(this));

        ChangeState(SkillStateType.Idle);
    }



    public override bool CanCasting()
    {
        if (!base.CanCasting())
        {
            return false;
        }

        if (mActor.Conditions.HasCondition(ActorConditionType.DontAttack))
            return false;
        if (mWeapon.IsEmptyMagazine())
            return false;

        return true;
    }


    public override bool ChangeState(SkillStateType nextType)
    {
        if (base.ChangeState(nextType) == false)
        {
            return false;
        }
        return true;
    }


    public bool CanReload()
    {
        if (mActor.IsDead())
            return false;
        if (mActor.Conditions.HasCondition(ActorConditionType.CC))
            return false;

        switch (mNormalWeapon.SubState)
        {
            case WeaponSubState.COMPLETED:
                if (mNormalWeapon.magazineCount == 0)
                    return false;
                break;
            default:
                break;
        }

        return true;
    }

}
