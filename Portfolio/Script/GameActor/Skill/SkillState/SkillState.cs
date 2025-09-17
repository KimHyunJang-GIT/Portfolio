using UnityEngine;

using Portfolio.Pattern;


public abstract class SkillState : FsmState
{
    public abstract SkillStateType GetStateType();

    protected GameActor mActor = null;
    protected ActiveSkill mSkill = null;


    public SkillState(ActiveSkill skill)
	{
		mSkill = skill;
		mActor = skill.GetActor();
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


    public virtual bool OnCancel()
	{		
		return true;
	}


    public override bool Update()
    {
        if (mSkill == null)
        {
            return false;
        }
		return true;
	}


    public virtual bool CanCancel()
    {
		return true;
	}
}