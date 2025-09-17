using UnityEngine;

using Portfolio.Datas;
using Portfolio.Extension;
using Portfolio.Define;


public class SkillState_Charging : SkillState
{
    public override SkillStateType GetStateType() => SkillStateType.Charging;


    public SkillState_Charging(ActiveSkill skill) : base(skill)
    {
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
}
