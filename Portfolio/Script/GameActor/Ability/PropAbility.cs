using System.Collections.Generic;
using UnityEngine;

using Portfolio.Utils;
using Portfolio.Define;
using Portfolio.Extension;

/// <summary>
/// 프랍 액터 능력치 클래스
/// </summary>

public class PropAbility : ActorAbility
{
    /// <summary>
    /// 프랍 데이터 테이블 설정
    /// </summary>
    /// <param name="actorBaseData"></param>
    public PropAbility() : base()
    {
        // 등급 디폴트 설정
        Grade = 1;
        mLevel = 1;
    }


    protected override void onInit()
    {
    }


}
