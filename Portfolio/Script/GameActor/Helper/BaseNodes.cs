using UnityEngine;
using System.Collections.Generic;

using Portfolio.Utils;
using Portfolio.Extension;


public abstract class BaseNodes<T> where T : System.Enum
{
    protected Dictionary<T, Transform> mDummyNodes = new Dictionary<T, Transform>();
    protected Transform mTransformNode = null;

    protected void InitTransformNode(Transform _root)
    {
        mTransformNode = _root;
    }

    public Transform GetTransformNode()
    {
        return mTransformNode;
    }


    protected bool AddNode(T nodeType, string nodeName)
    {
        var dummyNode = mTransformNode.FindChildTransform(nodeName);
        if (dummyNode == null)
        {
            return false;
        }
        if (!mDummyNodes.ContainsKey(nodeType))
            mDummyNodes.Add(nodeType, dummyNode);
        else
            mDummyNodes[nodeType] = dummyNode;
        return true;
    }


    public Transform GetNode(T nodeType)
    {
        if (!mDummyNodes.ContainsKey(nodeType))
            return mTransformNode;
        return mDummyNodes[nodeType];
    }

    public Transform GetNodeEx(T nodeType)
    {
        if (!mDummyNodes.ContainsKey(nodeType))
            return null;
        return mDummyNodes[nodeType];
    }
}
