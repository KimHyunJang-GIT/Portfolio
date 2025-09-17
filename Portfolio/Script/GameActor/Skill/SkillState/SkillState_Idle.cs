using UnityEngine;

using Portfolio.Utils;
using Portfolio.Extension;

/// <summary>
/// 스킬 대기 상태
/// </summary>
public class SkillState_Idle : SkillState
{
    public override SkillStateType GetStateType() => SkillStateType.Idle;

    public SkillState_Idle(ActiveSkill skill) : base (skill)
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



    public override bool CanCancel()
	{
		if (base.CanCancel() == false)
		{
			return false;
		}
		return true;
	}

}