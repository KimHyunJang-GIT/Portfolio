using UnityEngine;

/// <summary>
// 스폰 액션 상태
/// </summary>

public class SpawnAction : ActionState
{
    public override ActionCode actionCode => ActionCode.Spawn;

    public override void onInitOnce(GameActor actor)
    {
    }


    public override bool OnEnter()
    {
        if (!base.OnEnter())
        {
            return false;
        }

		if (mMoveController != null)
			mMoveController.Stop();

		return true;
    }


	// 에니메이션 상태 종료 시 호출된니다.
	public override void OnAnimatorStateExit(AnimatorStateInfo animState)
	{
        base.OnAnimatorStateExit(animState);
	}

	public override bool Changeable(ActionState action)
    {
        if (!base.Changeable(action))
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