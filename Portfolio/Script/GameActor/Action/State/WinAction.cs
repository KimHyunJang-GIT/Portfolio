using UnityEngine;

/// <summary>
/// 승리 액션 상태
/// </summary>

public class WinAction : ActionState
{   
	private bool mNavAgentEnable = true;

    public override ActionCode actionCode => ActionCode.Win;

    public override void onInitOnce(GameActor actor)
    {
    }

    public override bool OnEnter() {
		if (!base.OnEnter())
			return false;

		if (mMoveController != null)
			mMoveController.Stop();

		if (mActor.GetNavAgent() != null)
        {
			mNavAgentEnable = mActor.GetNavAgent().enabled;
            mActor.GetNavAgent().enabled = false;
		}

		return true;
    }

	public override bool OnExit() {
		if (!base.OnExit())
			return false;
		
		if (mActor.GetNavAgent() != null)
        {
            mActor.GetNavAgent().enabled = mNavAgentEnable;
		}

		return true;
    }

	public override bool CanCancel(ActionState action)
	{
		return false;
	}

	public override bool Changeable(ActionState action)
    {
		if (!base.Changeable(action))
            return false;
		
		return false;
    }
}