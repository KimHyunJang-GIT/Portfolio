using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SGObtainType
{
    None,
    Damaged,
    Time,
    AreaEnemy,
}

public abstract class BaseSkillGaugeFunc
{
    protected SkillGaugeController mController;
    protected BattlePlayer mActor;

    public BaseSkillGaugeFunc(BattlePlayer actor, SkillGaugeController controller)
    {
        mActor = actor;
        mController = controller;
    }

    public virtual void Tick() { }
}
