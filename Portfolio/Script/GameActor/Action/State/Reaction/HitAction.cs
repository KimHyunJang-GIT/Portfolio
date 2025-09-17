using UnityEngine;

using Portfolio.Utils;
using Portfolio.Extension;

// 피격 액션 상태

public class HitAction : ActionState
{   
    public override ActionCode actionCode => ActionCode.Hit;


    public override bool OnEnter()
    {
		if (base.OnEnter() == false)
        {
			return false;
		}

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

	public override bool Update()
	{
		if (base.Update() == false)
        { 
			return false;
		}
	
		return true;
	}

	public override void OnAnimatorStateExit(AnimatorStateInfo animState)
	{
		base.OnAnimatorStateExit(animState);
	}


	public override bool Changeable(ActionState action)
    {
		if (base.Changeable(action) == false)
        {
            return false;
        }

        if (IsAnimatorEnter())
        {
            return false;
        }

		return false;
    }	
}