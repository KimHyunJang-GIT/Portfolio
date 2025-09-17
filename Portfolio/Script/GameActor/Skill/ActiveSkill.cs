using UnityEngine;
using System.Collections.Generic;

using Portfolio.Utils;
using Portfolio.Datas;
using Portfolio.Extension;


public abstract class ActiveSkill : ActorSkill
{
    public override Weapon GetWeapon() => mWeapon;
    protected Weapon mWeapon = null;

    protected SkillState mCurrentState = null;
    protected Dictionary<SkillStateType, SkillState> mStates = new Dictionary<SkillStateType, SkillState>();


    public ActiveSkill(BattleActor actor) : base(actor)
    {
    }


    public virtual void Init()
    {
        mLevel = 1;
        mTargetActor = null;
        mWeapon = null;

        // 스킬 기능 초기화
        mSkillFuncs.Clear();
    }


    public override bool CanCasting()
    {
        if (mActor.IsActive() == false)
            return false;
        if (mActor.Conditions.HasCondition(ActorConditionType.CC))
            return false;
        switch (CurrentStateType)
        {
            case SkillStateType.Casting:
            case SkillStateType.Cooltime:
                return false;
            default:
                break;
        }
        return true;
    }

    public virtual bool CanCacel()
    {
        if (mActor.IsActive() == false)
            return false;
        if (mCurrentState == null)
            return false;
        return mCurrentState.CanCancel();
    }

    public override void Update()
    {
        if (mCurrentState != null)
        {
            mCurrentState.Update();
        }
    }


    public void Cancel()
    {
        mWeapon?.CeaseFire();
        mCurrentState.OnCancel();
        mTargetActor = null;
    }


    public SkillState GetState(SkillStateType stateType)
    {
        if (mStates.ContainsKey(stateType) == false)
        {
            return null;
        }
        return mStates[stateType];
    }


    public bool IsUsing()
    {
        if (mCurrentState == null)
            return false;

        switch (CurrentStateType)
        {
            case SkillStateType.Charging:
            case SkillStateType.Casting:
                return true;
            default:
                return false;
        }
    }

    public SkillStateType CurrentStateType
    {
        get
        {
            if (mCurrentState == null)
                return SkillStateType.None;
            return mCurrentState.GetStateType();
        }
    }


    public void Charging(Vector3 targetPos)
    {
        SetTargetPos(targetPos);
        ChangeState(SkillStateType.Charging);
    }


    public void Casting(Vector3 targetPos)
    {
        // 타켓팅 좌표설정
        mTargetActor = null;
        SetTargetPos(targetPos);

        mActor.GetMoveController()?.SetFaceDir(TargetDir);
        mActor.SetRotate(Quaternion.LookRotation(TargetDir));

        ChangeState(SkillStateType.Casting);
    }


    public void StartCooltime()
    {
        ChangeState(SkillStateType.Cooltime);
    }


    public virtual bool ChangeState(SkillStateType nextType)
    {
        if (mStates.IsNullOrEmpty())
        {
            DLogger.Error("[ActorSkill::ChangeState] Skill State is null!");
            return false;
        }
        if (mCurrentState != null && CurrentStateType == nextType)
        {
            return false;
        }

        // 기존 상태 해제
        SkillState nextState = GetState(nextType);
        if (nextState == null)
        {
            DLogger.Error($"[ActorSkill::ChangeState] Cannot find next state:{nextType}");
            return false;
        }
        mCurrentState?.OnExit();
        mCurrentState = nextState;
        mCurrentState.OnEnter();

        return true;
    }

    public float GetRemainCoolTime()
    {
        if (CurrentStateType == SkillStateType.Cooltime)
        {
            var state = mCurrentState as SkillState_Cooltime;
            return state.RemainCoolTime;
        }
        return 0f;
    }


}
