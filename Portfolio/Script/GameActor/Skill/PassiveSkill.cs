using System.Collections.Generic;

using UnityEngine;

using Portfolio.Utils;
using Portfolio.Extension;


public enum PassiveActivateType
{
    Default,
    NotTumbling,
}

public enum PassiveTriggerType
{
    Default,
    Time,
    Tumbling,
    TumblingAttack,    // 구르기 중 공격 인풋
    TumblingEnd,       // 구르기 끝났을 때
}

[System.Serializable]
public class PassiveData2
{
    public int index;
    public float baseCooltime;
    public PassiveActivateType activateType;
    public PassiveTriggerType triggerType;
    public float triggerDelay;
    public int triggerCheckTID;
    public float triggerChance;
    public int targetRangeTID;
    public int[] affectTID;
    public int weaponTID;
    public int castEffect;
    public int nameText;
    public int descText;
    public int iconFile;
}


public class PassiveSkill : ActorSkill
{
    public override Weapon GetWeapon() => mWeapon;
    protected Weapon mWeapon = null;

    public PassiveData2 PassiveInfo => mPassiveInfo;
    PassiveData2 mPassiveInfo = null;
    PassiveState mCurrentState = null;
    Dictionary<PassiveStateType, PassiveState> mStates = new Dictionary<PassiveStateType, PassiveState>();

    public PassiveSkill(BattleActor actor) : base(actor)
	{
        mStates.Add(PassiveStateType.InActive, new PassiveState_InActive(this));
        mStates.Add(PassiveStateType.Active, new PassiveState_Active(this));
        mStates.Add(PassiveStateType.Cooltime, new PassiveState_Cooltime(this));
    }


    public void Init(PassiveData2 data)
	{
        mPassiveInfo = data;
        switch (data.activateType)
        {
            case PassiveActivateType.Default:
                ChangeState(PassiveStateType.Active);
                break;
            default:
                ChangeState(PassiveStateType.InActive);
                break;
        }

        mSkillFuncs.Clear();
        if (data.affectTID.IsAny())
        {
            foreach (var functionID in data.affectTID)
            {
                if (functionID > 0)
                    mSkillFuncs.Add(new SkillFunc_Affect(this, functionID, data.targetRangeTID));
            }
        }

        if (data.weaponTID > 0)
        {
            var func = new SkillFunc_Weapon(this, data.weaponTID, data.targetRangeTID);
            mWeapon = func.GetWeapon();
            mSkillFuncs.Add(func);
        }

        switch (mPassiveInfo.triggerType)
        {
            default:
                break;
        }
	}


    bool onTriggerEvent(params object[] args)
    {
        if (IsActiveState() == false)
        {
            return false;
        }

        dispatch();
        return false;
    }


    void dispatch()
    {
        if (mActor == null || mActor.IsDead())
            return;

        float attackRange = 1f;
        if (mWeapon != null)
        {
            attackRange = mWeapon.FiringDist;
        }

        Casting(mActor.GetPosition() + attackRange * mActor.GetMoveController().FaceDir);
    }


    public override void Update()
    {
    }


    public override bool CanCasting()
	{
		return true;
	}


    public bool ChangeState(PassiveStateType nextType)
    {
        PassiveState nextState = mStates[nextType];
        if (nextState == null)
        {
            DLogger.Error($"PassiveSkill.ChangeState() : {nextType} is null!");
            return false;
        }

        if (mCurrentState != null)
        {
            mCurrentState.OnExit();
        }
        mCurrentState = nextState;
        mCurrentState.OnEnter();

        return true;
    }


    public bool IsActiveState()
    {
        if (mCurrentState == null)
            return false;
        return mCurrentState.GetStateType() == PassiveStateType.Active;
    }


    public void Casting(Vector3 targetPos)
    {
        mTargetActor = null;
        SetTargetPos(targetPos);
        CastingFunc();
        
        if (mPassiveInfo.baseCooltime > 0f)
        {
            ChangeState(PassiveStateType.Cooltime);
        }
    }

}
