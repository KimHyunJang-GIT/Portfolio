using UnityEngine;
using System.Collections.Generic;

using Portfolio.Utils;
using Portfolio.Extension;



public enum ActorNodeType
{
    None = 0,

    World,          // 월드루트

    Root,           // 로컬루트
    Center,         // 조준점 기준 (무기 높이)
    Head,           // 헤드노드
    LHand,          // 왼손노드
    RHand,          // 오른손노드
    Damage,        // 데미지노드 set

    Max,
};


public class ActorNodes : BaseNodes<ActorNodeType>
{
    public void Init(Transform transformNode, bool isLobby)
    {
        if (transformNode == null)
        {
            Debug.LogError("ActorNode.Create() : Transform is null!");
            return;
        }

        mDummyNodes.Clear();

        InitTransformNode(transformNode);

        // 루트 더미 등록
        mDummyNodes.Add(ActorNodeType.World, transformNode);
        mDummyNodes.Add(ActorNodeType.Root, transformNode);

        // 노드 추가 등록
        AddNode(ActorNodeType.Center, "center");
        AddNode(ActorNodeType.Head, "head");
        AddNode(ActorNodeType.RHand, "RHand");
        AddNode(ActorNodeType.LHand, "LHand");
        AddNode(ActorNodeType.Damage, "damage");
    }
}