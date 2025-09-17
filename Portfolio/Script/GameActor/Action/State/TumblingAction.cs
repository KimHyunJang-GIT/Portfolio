using UnityEngine;

/// <summary>
/// 구르기 액션 상태
/// </summary>

public class TumblingAction : ActionState
{
    Vector3 mMoveDir;
    float mTumblingDist = 1f;
    float mPlayTime = 1f;
    float mLastOffset = 0f;
    float mElapsedTime = 0f;

    public override ActionCode actionCode => ActionCode.Tumbling;

    public override void onInitOnce(GameActor actor)
    {
    }


    public override bool OnEnter()
    {
		if (base.OnEnter() == false)
        {
			return false;
		}

        mElapsedTime = 0f;
        mLastOffset = 0f;
        mActor.gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");

        mMoveController.Stop();
        mMoveDir = mActor.GetSkillController().tumblingSkill.TargetDir;
        if (Mathf.Approximately(mMoveDir.sqrMagnitude, 0f))
        {
            mMoveDir = mTransform.forward;
        }

        return true;
    }

	public override bool OnExit()
    {
		if (base.OnExit() == false)
        {
			return false;
		}

        mActor.gameObject.layer = LayerMask.NameToLayer("Character");

        return true;
    }

    public override bool Update()
    {
        if (base.Update() == false)
        {
            return false;
        }

        mElapsedTime += Time.deltaTime;
        float t = Mathf.Min(1f, mElapsedTime / mPlayTime);
        float v = mAnimator.GetFloat("MovementOffset");

        if (t < 1f)
        {
            // TODO: 가끔씩 애니메이션 커브가 업데이트 되지 않는다.
            var diffOffset = Mathf.Max(0.01f, v - mLastOffset);
            var moveDist = mTumblingDist * diffOffset;
            mLastOffset = v;
            mActor.SetPosition(mActor.GetPosition() + moveDist * mMoveDir);
        }

        return true;
    }
    

    public override bool CanCancel(ActionState action)
	{
        if (action is DeadAction)
            return true;

        return false;
	}


    public override void OnAnimatorStateBegin(AnimatorStateInfo animState)
    {
        base.OnAnimatorStateBegin(animState);
        mPlayTime = animState.GetPlayTime();
    }


    public override bool Changeable(ActionState action)
    {
        if (action is DeadAction)
        {
            return true;
        }

        if (base.Changeable(action) == false)
        {
            return false;
        }
        return true;
    }
}