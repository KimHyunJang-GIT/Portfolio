using System.Collections.Generic;
using UnityEngine;


[System.Flags]
public enum ActorConditionType
{
    None = 0,
    Pause,          // 일시 정지 상태
    Blind,          // 블라인드 (논타겟검색)
    CC,             // 행동 불능 상태

    Battle,         // 전투 상태

    DontAttack,       // 공격 불가
    DontSkill,        // 스킬 사용 불가
    DontMove,         // 이동 불가
    DontRotate,       // 방향 전환 불가
};


public class ActorConditions
{
    Dictionary<ActorConditionType, int> mConditionCount = new Dictionary<ActorConditionType, int>();

    public void Clear()
    {
        mConditionCount.Clear();
    }

    public bool HasCondition(ActorConditionType type)
    {
        int count = 0;
        mConditionCount.TryGetValue(type, out count);
        return count > 0;
    }


    public void AddCondition(ActorConditionType type)
    {
        int count = 0;
        mConditionCount.TryGetValue(type, out count);
        mConditionCount[type] = count + 1;
    }


    public void RemoveCondition(ActorConditionType type)
    {
        int count = 0;
        mConditionCount.TryGetValue(type, out count);
        mConditionCount[type] = count - 1;
    }
}
