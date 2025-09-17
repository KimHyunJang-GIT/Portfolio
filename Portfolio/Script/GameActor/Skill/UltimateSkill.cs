using UnityEngine;
using System.Collections.Generic;

using Portfolio.Utils;
using Portfolio.Datas;
using Portfolio.Define;
using Portfolio.Extension;


public class EventData_ActiveSkill
{
    public GameActor actor;
    public int skillIndex;
    public float curGauge;
    public float maxGauge;
    public bool isAiming;
    public bool isAvail;
    public bool isUsing;
}

/// <summary>
/// 액티브 스킬 클래스
/// </summary>
public class UltimateSkill : ActiveSkill
{
    EventData_ActiveSkill mEventData = new EventData_ActiveSkill();


	public UltimateSkill(BattleActor actor) : base(actor)
	{
	}


    public override void Init()
	{
		base.Init();

        mEventData.isAvail = false;
        
        mStates.Add(SkillStateType.Idle, new SkillState_Idle(this));
        mStates.Add(SkillStateType.Casting, new SkillState_Casting_Ultimate(this));

        ChangeState(SkillStateType.Idle);
    }


    public override bool CanCasting()
	{
        if (!base.CanCasting())
        {
            return false;
        }

        if (mActor.Conditions.HasCondition(ActorConditionType.DontSkill))
            return false;

        var ability = mActor.GetAbility();
        if (ability.SkillGauge < ability.MaxSkillGauge)
            return false;

        return true;
	}



    public override bool ChangeState(SkillStateType nextType)
    {
        if (base.ChangeState(nextType) == false)
        {            
            return false;
        }

        switch (nextType)
        {
            case SkillStateType.Idle:
                break;
            default:
                mEventData.isAiming = false;
                break;
        }

        return true;
    }
}