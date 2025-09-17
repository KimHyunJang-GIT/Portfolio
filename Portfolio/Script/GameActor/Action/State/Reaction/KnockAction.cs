using System.Collections.Generic;

using UnityEngine;

/// <summary>
/// 피격 리액션 상태
/// </summary>

public abstract class KnockAction : ActionState
{
	protected float mPlaySpeed = 1.25f;

	// 공격 받은 방향
	public Vector3 mHitDir = Vector3.forward;


	public override bool OnEnter()
    {		
		if (!base.OnEnter())
        {
			return false;
		}

        mActor.GetSkillController().normalSkill?.Cancel();
        mActor.GetSkillController().ultimateSkill?.Cancel();

        if (mMoveController != null)
        {
            mMoveController.Stop();
        }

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

    /// <summary>
    /// 액션 캔슬이 가능한지?
    /// </summary>
    /// <param name="action"></param>
    /// <returns></returns>
    public override bool CanCancel(ActionState action)
    {
        if (action is DeadAction)
            return true;

        return false;
    }


	public override bool Changeable(ActionState action)
    {
		if (base.Changeable(action) == false)
        {
            return false;
        }

        // 액션이 재생 상태인지 체크
        if (IsAnimatorEnter())
        {
            return false;
        }

        return false;
    }
}