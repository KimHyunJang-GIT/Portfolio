using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public class SkillGaugeController : ActorController
{
    public BattlePlayer player => mPlayer;
    BattlePlayer mPlayer;

    List<BaseSkillGaugeFunc> mFunctions = new List<BaseSkillGaugeFunc>();
    float mObtainConst = 0f;
    float mObtainBase = 0;

    public override void Init(GameActor actor)
    {
        base.Init(actor);

        mPlayer = actor as BattlePlayer;
    }

    protected override void OnSceneLeaveActor()
    {
        base.OnSceneLeaveActor();
    }

    void Tick()
    {
        if (mPlayer.IsActive() == false || mPlayer.IsDead())
            return;

        foreach (var func in mFunctions)
        {
            func.Tick();
        }
    }

    public void AddSkillGauge(float plusValue)
    {
        if (plusValue == 0f)
            return;

        mActor.GetAbility().SkillGauge += plusValue;
    }

    /// <summary>
    /// 서버 통신에 받은 값으로 씽크 
    /// </summary>
    /// <param name="value"></param>
    public void SkillGaugeSync(float value)
    {
        var skill = mActor.GetSkillController().ultimateSkill;
        var ability = mActor.GetAbility();
        if (skill.IsUsing())
            return;

        ability.SkillGauge = value;
    }
}