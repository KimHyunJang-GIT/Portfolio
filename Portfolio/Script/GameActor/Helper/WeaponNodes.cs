using UnityEngine;
using System.Collections.Generic;

using Portfolio.Utils;
using Portfolio.Extension;

public enum WeaponNodeType
{
    None = 0,

    Root,
    FireTrigger,
    SellTrigger,
    LaserScope,
}


public class WeaponNodes : BaseNodes<WeaponNodeType>
{
    public void Init(Transform transformNode, Transform actorNode)
    {
        if (transformNode == null)
        {
            Debug.LogError("ActorNode.Create() : Transform is null!");
            return;
        }

        InitTransformNode(transformNode);

        // 루트 더미 등록
        mDummyNodes.Add(WeaponNodeType.Root, actorNode);

        // 노드 추가 등록
        AddNode(WeaponNodeType.FireTrigger, "fire_trigger");
        AddNode(WeaponNodeType.SellTrigger, "shell_trigger");
        AddNode(WeaponNodeType.LaserScope, "laser_scope");
    }
}
