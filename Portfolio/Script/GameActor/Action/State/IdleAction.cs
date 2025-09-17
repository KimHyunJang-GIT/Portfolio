using UnityEngine;

/// <summary>
/// 스텐드 액션 상태
/// </summary>

public class IdleAction : ActionState
{
    public override ActionCode actionCode => ActionCode.Idle;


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

    public override bool Changeable(ActionState action)
    {
        if (base.Changeable(action) == false)
        {
            return false;
        }
        if (action is IdleAction)
        {
            return false;
        }

        // 강제전환 액션 타입
        if (action is HitAction ||
            action is DeadAction ||
            action is SpawnAction ||
            action is WinAction)
        {
            return true;
        }

        return true;
    }
}