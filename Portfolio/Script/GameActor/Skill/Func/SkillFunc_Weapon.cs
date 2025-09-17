using UnityEngine;

using Portfolio.Utils;

public class SkillFunc_Weapon : SkillFunc
{
    public Weapon GetWeapon() => mWeapon;
    Weapon mWeapon = null;

    public override SkillFuncType GetFuncType() => SkillFuncType.Weapon;
   
    public SkillFunc_Weapon(ActorSkill skill, int functionTID, int rangeTID) : base(skill, functionTID, rangeTID)
    {
    }

    public override bool CastingFunc()
    {
        var weapon = mActor.GetWeaponController().GetWeapon(mFunctionTID);
        if (weapon == null)
        {
            return false;
        }
        weapon.OpenFire(mSkill.TargetPos);
        return true;
    }
}
