using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Portfolio.Define;
using Portfolio.Extension;

public class TimeSkillGaugeFunc : BaseSkillGaugeFunc
{
    float mFactor;

    public TimeSkillGaugeFunc(BattlePlayer actor, SkillGaugeController controller) : base(actor, controller)
    {
        mFactor = Mathf.Min(100f, mFactor);
    }


    public override void Tick()
    {
        float maxSG = mActor.GetAbility().MaxSkillGauge;
        float plusValue = mFactor * 0.01f * maxSG;
        mController.AddSkillGauge(plusValue);
    }
}
