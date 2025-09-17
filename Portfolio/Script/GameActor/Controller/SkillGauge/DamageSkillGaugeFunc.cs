using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Portfolio.Define;
using Portfolio.Extension;

public class DamageSkillGaugeFunc : BaseSkillGaugeFunc
{
    float mFactor;

    public DamageSkillGaugeFunc(BattlePlayer actor, SkillGaugeController controller) : base(actor, controller)
    {
    }
}

