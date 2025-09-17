using UnityEngine;
using System.Collections.Generic;

using Portfolio.Utils;
using Portfolio.Extension;


/// <summary>
/// 액터 스킬 시전 및 슬롯 제어
/// </summary>
public class SkillController : ActorController
{
    public NormalSkill normalSkill => mNormalSkill;
    NormalSkill mNormalSkill = null;

    public UltimateSkill ultimateSkill => mUltimateSkill;
    UltimateSkill mUltimateSkill = null;

    public ActiveSkill tumblingSkill => mTumblingSkill;
    ActiveSkill mTumblingSkill = null;

    List<ActiveSkill> mActiveSkills = new List<ActiveSkill>();
    List<PassiveSkill> mPassiveSkills = new List<PassiveSkill>();

    /// <summary>
    /// 액터 객체 초기화
    /// </summary>
    /// <param name="actor"></param>
    public override void Init(GameActor actor)
    {
        base.Init(actor);
    }


    /// <summary>
    /// 장면에서 제거 될때 호출되는 이벤트
    /// </summary>
    protected override void OnSceneLeaveActor()
    {
        mNormalSkill?.Clear();
        mUltimateSkill?.Clear();
        mTumblingSkill?.Clear();

        base.OnSceneLeaveActor();
    }


    /// <summary>
    /// 컨트롤러 업데이트
    /// </summary>
    private void Update()
    {
        mNormalSkill?.Update();
        mUltimateSkill?.Update();
        mTumblingSkill?.Update();
        foreach (var passive in mPassiveSkills)
        {
            passive.Update();
        }
    }


    void OnDeadEvent()
    {
        mNormalSkill?.Cancel();
        mUltimateSkill?.Cancel();
        mTumblingSkill?.Cancel();
    }


    public ActiveSkill GetSkill(int index)
    {
        return null;
    }


    public IEnumerable<ActiveSkill> GetActiveSkills()
    {
        return mActiveSkills;
    }

    public IEnumerable<PassiveSkill> GetPassiveSkills()
    {
        return mPassiveSkills;
    }

    /// <summary>
    /// 현재 사용 중인 스킬을 반환한다.
    /// </summary>
    public ActiveSkill GetCastingSkills()
    {
        return null;
    }


    ActiveSkill _CreateActiveSkill(int tableID)
    {
        // 빈 테이블 인덱스 예외처리
        if (tableID == 0)
        {
            return null;
        }

        ActiveSkill skill = null;
        BattleActor battleActor = mActor as BattleActor;
        if (battleActor == null)
        {
            DLogger.Error($"SkillController._CreateActiveSkill() : Wrong actor type!");
            return null;
        }
        mActiveSkills.Add(skill);
        return skill;
    }


    PassiveSkill _CreatePassiveSkill(int tableID)
    {
        BattleActor battleActor = mActor as BattleActor;
        if (battleActor == null)
        {
            DLogger.Error($"SkillController._CreatePassiveSkill() : Wrong actor type!");
            return null;
        }

        PassiveSkill passive = new PassiveSkill(mActor as BattleActor);
        passive.Init(new PassiveData2());
        return passive;
    }

}
