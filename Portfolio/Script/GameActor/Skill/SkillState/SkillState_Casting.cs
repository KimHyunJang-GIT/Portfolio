using UnityEngine;

using Portfolio.Datas;
using Portfolio.Extension;
using Portfolio.Define;

/// <summary>
/// 스킬 캐스팅 상태
/// </summary>
public abstract class SkillState_Casting : SkillState
{
    public override SkillStateType GetStateType() => SkillStateType.Casting;
    
    protected Weapon mWeapon = null;
    
    public SkillState_Casting(ActiveSkill skill) : base(skill)
    {
        mWeapon = mSkill.GetWeapon();
    }

    public override bool OnEnter()
    {
        if (base.OnEnter() == false)
        {
            return false;
        }

        // TODO: WeaponFunc로 이동
        mWeapon?.OpenFire(mSkill.TargetPos);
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
}
