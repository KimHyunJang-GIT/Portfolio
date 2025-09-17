using UnityEngine;

using Portfolio.Utils;
using Portfolio.Datas;
using Portfolio.Define;
using Portfolio.Extension;

/// <summary>
/// 스킬 상태효과 시전 추상 클래스
/// </summary>
public class SkillFunc_Affect : SkillFunc
{
    public override SkillFuncType GetFuncType() => SkillFuncType.Affect;
  
    public SkillFunc_Affect(ActorSkill skill, int functionTID, int rangeTID) : base(skill, functionTID, rangeTID)
	{
    }


    public override bool CastingFunc()
    {
        // 상태효과 데이터 가져오기
        
        var affectCastData = new AffCastData(0f);

        // 패시브 상태효과 시전호출
        var affectController = mActor.GetAffectController();
        if (mRangeTID > 0)
        {
            affectCastData.centerPos = mActor.GetPosition();
            // 영역내 액터에게 시전
            affectController.AffectRangeCasting(mSkill, affectCastData, mActor);
        }
        else
        {
            // 자신에게 적용
            affectController.SetAffect(mSkill, affectCastData, mActor);
        }

        return true;
    }

}