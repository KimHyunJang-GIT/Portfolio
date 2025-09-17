using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Portfolio.Extension;

public class PinchController : ActorController
{
    //const float aiming_distance = 2.65f;
    const float aiming_distance = 0f;

    bool mUseSkill = false;

    public override void Init(GameActor actor)
    {
        base.Init(actor);  
    }



    bool onInputAim_Attack(object[] args)
    {
        return false;
    }

    bool onInputAim_Skill(object[] args)
    {
        mUseSkill = true;
        dispatchTargetPos((Vector3)args[1]);
        return false;
    }

    bool onCastSkill_Begin(object[] args)
    {
        mUseSkill = true;
        var skill = args[0] as ActorSkill;
        var targetPos = skill.TargetPos;
        dispatchTargetPos(targetPos);
        return false;
    }


    bool onCastSkill_End(object[] args)
    {
        mUseSkill = false;
        return false;
    }

    void dispatchTargetPos(Vector3 targetPos)
    {
    }
}
