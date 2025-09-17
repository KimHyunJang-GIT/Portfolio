using System.Collections.Generic;
using UnityEngine;

using Portfolio.Utils;
using Portfolio.Define;
using Portfolio.Extension;

/// <summary>
/// 몬스터 액터 능력치 클래스
/// </summary>

public class MonsterAbility : ActorAbility
{
    public MonsterAbility() : base()
    {
        // 몬스터 등급설정
        Grade = 1;
        mLevel = 1;
    }


    protected override void onInit()
    {
    }

}
