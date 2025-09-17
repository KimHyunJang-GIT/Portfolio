using UnityEngine;

using Portfolio.Utils;
using Portfolio.Datas;
using Portfolio.Extension;

/// <summary>
/// 상태이상 추상 클래스 
/// 버프, 디버프 효과를 '상태이상' 이라 통칭
/// </summary>
public partial class ActorAffect
{
    /// <summary>
    /// 상태효과 인스턴스 생성
    /// </summary>
    /// <param name="actor"></param>
    /// <param name="affectData"></param>
    /// <returns></returns>
    static public ActorAffect CreateAffect(ActorSkill skill, GameActor actor, AffectData affectData)
	{		
		BattleActor battleActor = actor as BattleActor;
		if (battleActor == null)
        {
			DLogger.Error("ActorAffect.CreateAffect() : 상태효과 시전자가 존재 하지 않습니다!");
			return null;
		}

        return null;
	}
}