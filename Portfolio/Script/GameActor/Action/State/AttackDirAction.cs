using UnityEngine;

using Portfolio.Utils;
using Portfolio.Define;
using Portfolio.Extension;

/// <summary>
/// 공격 액션 상태
/// </summary>

public class AttackDirAction : ActionState
{
	bool mNextComboPlay = false;
	private bool mPlayExitState = false;
    private bool mPlayPauseState = false;

    private float mPlayEndTime = 0f;    // 액션 재생 종료 시간
    private float mComboPlayTime = 0f;  // 콤보 시퀀스 플레이 시간
    private PathController mPathController = null;

    public override ActionCode actionCode => ActionCode.AttackDir;

	public override void onInitOnce(GameActor actor)
	{
        //mComboCount = actor.ActorData.GetAtkCount();
        mPathController = mActor.GetPathController();
    }


    public override bool OnEnter()
    {
		if (base.OnEnter() == false)
        {
			return false;
		}
			
		if (mMoveController != null)
        {
			// 공격 대상 방향설정
			Vector3	moveVel = mActor.GetBoundDistVec (mTargetActor);
			mMoveController.Stop();
			mMoveController.MoveDir = moveVel.normalized;
		
			mActor.SetRotate(Quaternion.LookRotation(moveVel));
		}

        if (mPlayEndTime < Time.time)
        {
            mPlayEndTime = Time.time + 10f;
        }
		mComboPlayTime = Time.time + 5f;

        // TODO : 코드 리뉴얼 임시 처리
        mMoveController.IsAnimatorMove = true;
        return true;
    }

	public override bool OnExit()
    {
		if (base.OnExit() == false)
        {
			return false;
		}
		mPlayExitState = false;
		mPlayPauseState = false;
		mNextComboPlay = false;

        return true;
    }

	public override bool Update() {
		// 액터 유효성 검사
		if (!mActor.IsActive())
		{
			return OnCancel();
		}
		if (!mPlayPauseState) 
		{
            // 액션 재생 종료 검사
            if (CheckPlayEndTime())
            {
                return OnPlayEnd();
            }
		}
		return true;
	}

	// 액션 재생 종료 시간
	bool CheckPlayEndTime()
	{
		return (mPlayEndTime <= Time.time) ? true : false;
	}

	// 콤보 시퀀스 재생 시간
	bool CheckComboPlayTime()
	{
		return (mComboPlayTime <= Time.time) ? true : false;
	}

	bool OnPlayEnd()
	{
        if (mNextComboPlay)
        {
            return true;
        }
        if (mPlayExitState)
        {
            return true;
        }

		mPlayExitState = true;
		return false;
	}
		
	// 액션 상태 취소
	public override bool OnCancel()
	{		
		mPlayExitState = true;
		mPlayPauseState = false;
		mNextComboPlay = false;

		return false;
	}

	public override bool Changeable(ActionState action)
    {
        // 강제전환 액션 타입
        if (action is DeadAction)
        {
            return true;
        }

        if (base.Changeable(action) == false)
        {
            return false;
        }

		if (mActor.Conditions.HasCondition(ActorConditionType.DontAttack))
        {
            return false;
        }

		return mPlayExitState;
    }
}