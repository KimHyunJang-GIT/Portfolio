using UnityEngine;
using UnityEngine.AI;

using Portfolio.Datas;
using Portfolio.Extension;

/// <summary>
/// 상태이상 상태효과
/// </summary>
public class StatusAffect : ActorAffect
{	
	protected NavMeshAgent mNavMeshAgent = null;
	protected MoveController mMoveController = null;

	protected int mAvoidancePriority = 0;
	
	/// <summary>
	/// 생성자
	/// </summary>
	/// <param name="actor"></param>
	public StatusAffect(BattleActor actor, ActorSkill skill) : base(actor, skill)
	{
	}

    /// <summary>
    /// 상태이상 시전
    /// </summary>
    /// <param name="atkActor"></param>
    /// <param name="affectData"></param>
    /// <param name="castData"></param>
    /// <returns></returns>
    public override bool Init(GameActor atkActor, AffectData affectData, AffCastData castData)
    {
        if (!base.Init(atkActor, affectData, castData))
        {
            return false;
        }
        return true;
    }

    /// <summary>
    /// 상태이상 시전
    /// </summary>
    /// <returns></returns>
    public override bool StartCasting()
    {
        if (!base.StartCasting())
        {
            return false;
        }

        // 액터 컨트롤러 참조
        mMoveController = mActor.GetMoveController();
        mNavMeshAgent = mActor.GetNavAgent();
        if (mNavMeshAgent != null)
        {
            mAvoidancePriority = mNavMeshAgent.avoidancePriority;
        }

        // 액티브형 시전 타입
        float duration = mAffectData.GetDurationLv(1);
        if (duration > Mathf.Epsilon)
        {
           ProcCastingRoutine();
        }
        else
        {
            ProcCastingRoutine();
            // 무한 시전 타입이 아니면 상태이상 즉시 해제
            StopCasting();
        }

        return true;
    }

    /// <summary>
    /// 상태이상 해제
    /// </summary>
    /// <returns></returns>
    public override bool StopCasting()
	{		
		if (!base.StopCasting())
        {
			return false;
		}

		StopCastingRoutine();

		mNavMeshAgent = null;
		mMoveController = null;

		return true;
	}
}