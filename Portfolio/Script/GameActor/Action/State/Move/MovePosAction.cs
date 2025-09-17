using UnityEngine;

using Portfolio.Utils;
using Portfolio.Extension;

/// <summary>
/// 위치지정 이동액션
/// </summary>

public class MovePosAction : MoveAction
{
    public Vector3 mMovePos = Vector3.zero;	// 이동위치
	public float mSqrGoalRange = Math.SqrMag(0.06f); // 위치도달 판정영역

    public override ActionCode actionCode => ActionCode.MovePos;

    public override void onInitOnce(GameActor actor)
    {
    }


    public override bool OnEnter()
	{
		if (base.OnEnter() == false)
		{
			return false;
		}

		if (mMoveController != null)
        {
            Vector3 moveVel = mActor.FindPathDir(mMovePos);
			mMoveController.Move(mAbility.MoveSpeed, moveVel);
		}

        // 락온 해제시 스코프 비활성
        mActor.GetWeaponController()?.ShowLaserScope(false);

        return true;
	}

	public override bool OnExit()
	{
		if (base.OnExit() == false)
		{
			return false;
		}

		return true;
	}

	public override bool Update()
	{
        if (base.Update() == false)
        {
            return false;
        }

		// 이동 목적지에 도달했다면 스탠드 액션을 전환해준다
		Vector3 moveVel = mActor.GetDistVec(mMovePos);
		if (moveVel.sqrMagnitude <= mSqrGoalRange)
        {
            if (!IsPathMovement())
            {

            }			
			return false;
		}

		if (mMoveController != null)
			mMoveController.MoveDir = mActor.FindPathDir(mMovePos);
		return true;
	}

	public override bool Changeable(ActionState action)
	{
		if (action == null)
        {
			Debug.LogWarning("RunPosAction.Changeable() : Change Action Null!");
			return false;
		}
			
		// 동일한 액션 타입이면 데이터만 받는다
		if (action is MovePosAction)
		{
			var runAction = action as MovePosAction;
			// 새로운 위치가 도달거리내에 있다면 전환하지 않는다
			Vector3 moveVel = mActor.GetDistVec(runAction.mMovePos);
			if (moveVel.sqrMagnitude <= runAction.mSqrGoalRange)
            {
				return false;
			}
			
			mMovePos = runAction.mMovePos;
			mSqrGoalRange = runAction.mSqrGoalRange;
			if (mMoveController != null)
            {
				moveVel = mActor.FindPathDir(mMovePos);
				mMoveController.Move(mAbility.MoveSpeed, moveVel);
			}

			base.Changeable(action);
			return false;
		}

		return true;
	}
}