using UnityEngine;

/// <summary>
/// 사망 액션 상태
/// </summary>

public class DeadAction : ActionState
{   
	private float mDestroyDelay = 2.5f;

	// 리액션 인덱스
	// 공격 받은 방향
	public Vector3 mHitDir = Vector3.forward;

    public override ActionCode actionCode => ActionCode.Dead;


    public override bool OnEnter()
    {
		// todo : 리액션 테이블 적용전 임시코드 
		//리액션 타입에 따른 콤보설정
		//if (mReaction != ReactionType.None)
		//{
		//	PlayCombo = Random.Range(1, 4);
		//}
		if (base.OnEnter() == false)
        {
			return false;		
		}

        if (mTransform != null)
        {
            mTransform.forward = mHitDir;
        }		
		// 에니메이션 이동 활성
		if (mMoveController != null)
        {
			mMoveController.Stop();
			mMoveController.MoveDir = mHitDir;
			mMoveController.IsAnimatorMove = true;
		}

        return true;
    }

	public override bool OnExit()
	{
		if (base.OnExit() == false)
		{
			return false;
		}
        // 에니메이션 이동 비활성
        if (mMoveController != null)
        {
            mMoveController.IsAnimatorMove = false;
        }
		return true;
	}

	// 에니메이션 상태 종료 시 호출되는 이벤트 함수
	public override void OnAnimatorStateExit(AnimatorStateInfo animState)
	{
		base.OnAnimatorStateExit(animState);
	}

	public override bool CanCancel(ActionState action)
	{
        // 부활 액션일때 전환가능
        if ( action is ResurrectAction)
        {
            return true;
        }		
		return false;
	}

	public override bool Changeable(ActionState action)
	{
        if (base.Changeable(action) == false)
        {
            return false;
        }
		// 부활 액션일때 전환가능
		if ( action is ResurrectAction)
			return true;
		
		return false;
    }	
}