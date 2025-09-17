using System.Text;

using UnityEngine;

using Portfolio.Utils;
using Portfolio.Extension;

/// <summary>
/// 액터 헬퍼 클래스
/// </summary>

public partial class GameActor
{
    /// <summary>
    /// 주어진 위치에서 자신의 바운딩 반경이 적용된 최단거리를 계산
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
    public Vector3 GetBoundClosest(Vector3 position)
    {
        float radius = Radius;
        if (mNavMeshAgent != null)
        {
            radius = mNavMeshAgent.radius;
        }
        Vector3 dirNormal = (position - mTransform.position).NormalizedXZ();
        return (mTransform.position + (dirNormal * radius));
    }
    /// <summary>
    /// 대상 액터와 방향 벡터를 넘겨준다
    /// </summary>
    /// <param name="actor"></param>
    /// <returns></returns>
    public Vector3 GetDirVec(Vector3  pos)
    {
        var diff = (pos - mTransform.position).ToXZ();
        if (diff.sqrMagnitude < Mathf.Epsilon)
        {
            return mTransform.forward;
        }
        return diff.normalized;
    }
    /// <summary>
    /// 대상 액터의 위치(점)와 거리 벡터를 넘겨준다
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
    public Vector3 GetDistVec(Vector3 position)
    {
        return (position - mTransform.position).ToXZ();
    }
    /// <summary>
    ///  액터와 바운딩 반경이 적용된 거리 벡터를 넘겨준다
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
    public Vector3 GetBoundDistVec(Vector3 position)
    {
        return (position - GetBoundClosest(position)).ToXZ();
    }
    /// <summary>
    /// 대상 액터와 바운딩 반경이 적용된 거리 벡터를 넘겨준다
    /// </summary>
    /// <param name="actor"></param>
    /// <returns></returns>
    public Vector3 GetBoundDistVec(GameActor actor)
    {
        if (actor == null || actor == this)
        {
            return mTransform.forward;
        }
        
        return GetBoundDistVec(actor.GetPosition());
    }
}