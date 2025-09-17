using UnityEngine;
using System.Collections;

using Portfolio.Utils;
using Portfolio.Extension;

/// <summary>
/// 방향지정 이동액션
/// </summary>

public class MoveDirAction : MoveAction
{
	public Vector3 mMoveVel = Vector3.zero;	// 이동방향벡터

    public override ActionCode actionCode => ActionCode.MoveDir;

    public override void onInitOnce(GameActor actor)
    {
    }


    public override bool OnEnter()
    {
		if (base.OnEnter() == false)
        {
			return false;
		}

        // 락온 해제시 스코프 비활성
        mActor.GetWeaponController()?.ShowLaserScope(false);

        if (mMoveController != null)
        {
            if (mMoveVel.sqrMagnitude > Mathf.Epsilon)
            {
                mMoveVel.Normalize();
            }
            mMoveController.Move(mAbility.MoveSpeed, mMoveVel);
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

	public override bool Changeable(ActionState action)
	{
		if (base.Changeable(action) == false)
        {
			return false;
		}

		if (action is MoveDirAction)
		{
			var runAction = action as MoveDirAction;
			mMoveVel = runAction.mMoveVel;

            if (mMoveController != null)
            {
                if (mMoveVel.sqrMagnitude > Mathf.Epsilon)
                {
                    mMoveVel.Normalize();
                }		
				mMoveController.Move(mAbility.MoveSpeed, mMoveVel);
            }

			return false;
		}

		return true;
	}
}
