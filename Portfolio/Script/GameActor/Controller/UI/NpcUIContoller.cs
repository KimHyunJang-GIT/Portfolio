using UnityEngine;

using Portfolio.Utils;
using Portfolio.Datas;
using Portfolio.Define;
using Portfolio.Extension;

/// <summary>
///  NPC UI 컨트롤러
/// </summary>
public class NpcUIContoller : BaseUIController
{
    public override void Init(GameActor actor)
    {
        base.Init(actor);

        if (actor is BattleNpc)
        {
            InitBattleNpc();
        }
        else
        {
            InitLobbyNpc();
        }
    }

    /// <summary>
    /// 전투 NPC 초기화
    /// </summary>
    private void InitBattleNpc()
    {
		BattleNpc battleNPC = mActor as BattleNpc;
    }

    /// <summary>
    /// 로비 NPC 초기화
    /// </summary>
    private void InitLobbyNpc()
    {
        Transform headNode = mActor.GetActorNode(ActorNodeType.Head);
        if (headNode == null)
        {
            headNode = mActor.GetTransform();
        }

        string spriteName = string.Empty;
    }


    /// <summary>
    /// HP 갱신 이벤트
    /// </summary>
    public override void OnHp(bool InitHp)
    {
    }

    /// <summary>
    /// 피격 호출 이벤트
    /// </summary>
    /// <param name="damageData"></param>
    public override void OnDamage()
    {
        base.OnDamage();
    }
}