using UnityEngine;

using Portfolio.Utils;
using Portfolio.Extension;

/// <summary>
/// 스킬 대기 상태
/// </summary>
public class SkillState_Idle_Normal : SkillState_Idle
{
    NormalSkill mNormalSkill;
    NormalWeapon mNormalWeapon;


    public SkillState_Idle_Normal(ActiveSkill skill) : base (skill)
	{
        mNormalSkill = mSkill as NormalSkill;
        mNormalWeapon = mSkill.GetWeapon() as NormalWeapon;
    }


    public override bool OnEnter()
    {
        if (base.OnEnter() == false)
        {
            return false;
        }
        return true;
    }


    public override bool OnExit()
    {
        if (base.OnExit() == false)
        {
            return false;
        }

        return true;
    }

    public override bool Update()
    {
        if (base.Update() == false)
        {
            return false;
        }

        return true;
    }
}