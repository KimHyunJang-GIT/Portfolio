using UnityEngine;
using UnityEngine.AI;

using Portfolio.Utils;
using Portfolio.Extension;

/// <summary>
/// 스턴 상태이상 상태효과
/// </summary>
public class StunStatus : StatusAffect
{
	/// <summary>
	/// 스턴 상태이상 생성자
	/// </summary>
	/// <param name="actor"></param>
	public StunStatus(BattleActor actor, ActorSkill skill) : base(actor, skill)
	{
	}

	/// <summary>
	/// 상태이상 시전 호출
	/// </summary>
	protected override void ProcCastingRoutine()
	{
		base.ProcCastingRoutine();

        // 이동 중지
        if (mMoveController != null)
        {
            mMoveController.Stop();
        }
        // 네이비매쉬 설정
        if (mNavMeshAgent != null)
        {
            mNavMeshAgent.avoidancePriority = mAvoidancePriority - 1;
        }
        // 상태 중지 처리
        mActor.AddCondition(ActorConditionType.DontAttack);
        mActor.AddCondition(ActorConditionType.CC);

        // 스턴 액션 상태로 전환
        mActionController?.SetForceAction(ActionCode.Stun);

		DLogger.TLog($"StunStatusAffect.ProcCastingRoutine() : [{mAffectData.GetDurationLv(1)}]초 동안 스턴 상태이상을 시전 합니다.");
	}

	/// <summary>
	/// 상태이상 시전 중단
	/// </summary>
	protected override void StopCastingRoutine()
	{
        // 상태 중지 처리
        mActor.RemoveCondition(ActorConditionType.DontAttack);
        mActor.RemoveCondition(ActorConditionType.CC);
        if (mNavMeshAgent != null)
            mNavMeshAgent.avoidancePriority = mAvoidancePriority;

        // 이상 상태 해제
        if (mActor.IsCC() == false)
        {
            mActionController?.SetForceAction(ActionCode.Idle);
        }

        DLogger.TLog("StunStatusAffect.StopCastingRoutine() : 스턴 상태이상을 해제 합니다.");

		base.StopCastingRoutine();
	}
}