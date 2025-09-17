using UnityEngine;

using Portfolio.Utils;
using Portfolio.Extension;

public enum SkillFuncType
{
    None = 0,
    Affect,
    Weapon,
    Summon,
}


public abstract class SkillFunc
{
    public abstract bool CastingFunc();
    public abstract SkillFuncType GetFuncType();

    protected BattleActor mActor = null;
    protected ActorSkill mSkill = null;
    protected int mFunctionTID = 0;
    protected int mRangeTID = 0;


    public SkillFunc(ActorSkill skill, int functionTID, int rangeTID)
	{
        mActor = skill.GetActor();
        mSkill = skill;
        mFunctionTID = functionTID;
        mRangeTID = rangeTID;
    }

}