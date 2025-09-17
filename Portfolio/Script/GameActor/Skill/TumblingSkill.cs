using UnityEngine;
using System.Collections.Generic;

using Portfolio.Utils;
using Portfolio.Datas;
using Portfolio.Define;
using Portfolio.Extension;

public class EventData_TumblingSkill
{
    public bool isAvail;
    public bool isUsing;
    public float progress;
    public float remainTime;
}

public class TumblingSkill : ActiveSkill
{
    EventData_TumblingSkill mEventData = new EventData_TumblingSkill();

    public TumblingSkill(BattleActor actor) : base(actor)
    {
    }


    public override void Init()
    {
        base.Init();

        mEventData.isAvail = true;

        mStates.Add(SkillStateType.Idle, new SkillState_Idle(this));
        mStates.Add(SkillStateType.Casting, new SkillState_Tumbling(this));
        mStates.Add(SkillStateType.Cooltime, new SkillState_Cooltime(this));

        ChangeState(SkillStateType.Idle);
    }

    public override bool CanCasting()
    {
        if (!base.CanCasting())
        {
            return false;
        }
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
}
