using System.Collections;

using UnityEngine;


public class ActionBehaviour : StateMachineBehaviour
{
	bool mIsExit = false;

	int mPlayAnimHash = 0;
	int mPlayNormalizedCount = 0;
	GameActor mActor = null;

	[SerializeField] ActionCode mActionCode = ActionCode.Idle;


	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		mIsExit = false;

        if (mActor == null)
            mActor = animator.GetComponent<GameActor>();

        OnAnimatorStateBegin(stateInfo);

    }

    private void OnAnimatorStateBegin(AnimatorStateInfo stateInfo)
    {
    }

    private void OnAnimatorStateExit(AnimatorStateInfo stateInfo)
    {
    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		mPlayAnimHash = 0;
		mPlayNormalizedCount = 0;

		if (mIsExit == false)
        {
            mIsExit = true;
			OnAnimatorStateExit(stateInfo);

			//mPlayActionState.OnAnimatorStateExit(stateInfo);
        }	
	}

	public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		// 현재 액션 상태를 종료할지 판단
		if (stateInfo.loop)
		{
			int normalizedCount = Mathf.FloorToInt(stateInfo.normalizedTime);
			if (normalizedCount > mPlayNormalizedCount)
			{					
				mPlayNormalizedCount = normalizedCount;
				OnAnimatorStateExit(stateInfo);
				OnAnimatorStateBegin(stateInfo);
			}
		}
		else if (stateInfo.IsPlayEnd())//if (stateInfo.IsExitTime(mPlayAnimHash))
		{
            if (mIsExit == false)
            {
                mIsExit = true;

                mPlayAnimHash = stateInfo.fullPathHash;
				OnAnimatorStateExit(stateInfo);
            }
		}
	}

}
