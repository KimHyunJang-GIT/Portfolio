using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Portfolio.Define;
using Portfolio.Extension;


public class AreaSkillGaugeFunc : BaseSkillGaugeFunc
{
    float mRange;
    float mFactor;


    public AreaSkillGaugeFunc(BattlePlayer actor, SkillGaugeController controller) : base(actor, controller)
    {
        mFactor = Mathf.Min(100f, mFactor);
    }

    private void ShowActiveSkillGaugeRangeGuide()
    {
    }


    public override void Tick()
    {
    }
}
