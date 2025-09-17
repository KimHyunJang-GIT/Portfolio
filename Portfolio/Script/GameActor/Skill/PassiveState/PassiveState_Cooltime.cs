using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PassiveState_Cooltime : PassiveState
{
    float mRemainCooltime = 0f;

    public override PassiveStateType GetStateType() => PassiveStateType.Cooltime;

    public PassiveState_Cooltime(PassiveSkill passive) : base(passive)
    {
    }

    public override bool OnEnter()
    {
        if (base.OnEnter() == false)
            return false;
        mRemainCooltime = mPassive.PassiveInfo.baseCooltime;
        return true;
    }

    public override bool Update()
    {
        if (base.Update() == false)
            return false;

        mRemainCooltime -= Time.deltaTime;
        if (mRemainCooltime <= 0f)
        {
            mPassive.ChangeState(PassiveStateType.Active);
        }
        return true;
    }
}
