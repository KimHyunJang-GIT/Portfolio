using UnityEngine;

using Portfolio.Utils;
using Portfolio.Datas;
using Portfolio.Extension;

/// <summary>
/// 스킬 소환수 시전 추상 클래스
/// </summary>
public class SkillFunc_Summon : SkillFunc
{
    public override SkillFuncType GetFuncType() => SkillFuncType.Summon;
    
    public SkillFunc_Summon(ActorSkill skill, int functionTID, int rangeTID) : base(skill, functionTID, rangeTID)
    {
    }


    public override bool CastingFunc()
    {
        return true;
    }
}