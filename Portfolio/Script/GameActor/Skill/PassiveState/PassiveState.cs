using UnityEngine;

using Portfolio.Pattern;


public enum PassiveStateType
{
    InActive,
    Active,
    Cooltime,
}


public abstract class PassiveState : FsmState
{
    public abstract PassiveStateType GetStateType();

    protected GameActor mActor = null;
    protected PassiveSkill mPassive = null;


    public PassiveState(PassiveSkill passive)
    {
        mPassive = passive;
        mActor = passive.GetActor();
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
