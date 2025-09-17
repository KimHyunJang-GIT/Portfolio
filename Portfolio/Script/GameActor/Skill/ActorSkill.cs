using System.Collections.Generic;

using UnityEngine;
using UnityEngine.AI;

using Portfolio.Utils;
using Portfolio.Datas;
using Portfolio.Define;
using Portfolio.Extension;

public enum SkillStateType
{
    None,
    Idle,           // 시전대기 상태
    Charging,       // 충전 상태
    Casting,        // 캐스팅 상태
    Cooltime,       // 쿨타임 상태
    Reloading,      // 리로딩 상태
}

/// <summary>
/// 스킬 추상 클래스
/// </summary>
public abstract class ActorSkill
{
    public abstract bool CanCasting();
    public abstract Weapon GetWeapon();
    public abstract void Update();

    public BattleActor GetActor() => mActor;
    protected BattleActor mActor = null;

    public int GetLevel() => mLevel;
    protected int mLevel = 1;

    public Vector3 TargetPos => mTargetPos;
    protected Vector3 mTargetPos = Vector3.zero;

    public Vector3 TargetDir => mTargetDir;
    protected Vector3 mTargetDir = Vector3.zero;

    public GameActor GetTargetActor() => mTargetActor;
    protected GameActor mTargetActor = null;
    protected List<SkillFunc> mSkillFuncs = new List<SkillFunc>();

    /// <summary>
    /// 스킬 베이스 클래스
    /// </summary>
    /// <param name="actor"></param>
    public ActorSkill(BattleActor actor)
    {
        if (actor == null)
        {
            DLogger.Error("ActorSkill() : 액터 컴포넌트 널 참조입니다!");
            return;
        }
        mActor = actor;        
    }


    public virtual void Clear()
    {
        mTargetActor = null;
    }


    public virtual void SetTargetPos(Vector3 targetPos, bool raycast = false)
    {
        mTargetPos = targetPos;
        if (raycast)
        {
            // TODO: 실패 처리
            NavMeshHit hit;
            if (raycast && NavMesh.SamplePosition(targetPos, out hit, 1f, 1))
            {
                mTargetPos = hit.position;
            }
        }

        var dir = mActor.GetTransform().TransformDirection(Vector3.forward);
        var rootPos = mActor.GetWeaponController().GetCenterPos();
        mTargetDir = (mTargetPos - rootPos).ToXZ().normalized;
    }

    /// <summary>
    /// 스킬에 등록된 기능 호출
    /// </summary>
    public void CastingFunc()
    {
        if (mSkillFuncs.IsAny())
        {
            foreach (var func in mSkillFuncs)
            {
                func?.CastingFunc();
            }
        }
    }

}
