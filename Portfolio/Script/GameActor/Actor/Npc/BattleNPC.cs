using UnityEngine;

using Portfolio.Utils;

/// <summary>
/// 배틀NPC 액터 클래스
/// </summary>
public class BattleNpc : BattleActor
{
    public override ActorType ActorType => ActorType.Npc;
    public override ActorAbility GetAbility() => null;

    /// <summary>
    /// 패스 네이비 이동 상태
    /// </summary>
    /// <returns></returns>
    public override bool IsPathNavMove() { return true; }
}