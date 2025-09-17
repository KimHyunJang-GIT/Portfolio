using UnityEngine;

/// <summary>
/// 이동액션 베이스 클래스
/// </summary>

public abstract class MoveAction : ActionState
{
	protected PathController mPathController = null;

	// 에니메이션 해쉬키 비교 
	static protected readonly int ThisHashKey = Animator.StringToHash("Base Layer.anim_state_run");

	public override void onInitOnce(GameActor actor)
	{
        mPathController = actor.GetPathController();
    }


    public override bool OnEnter()
	{
		if (base.OnEnter() == false)
		{
			return false;
		}

        return true;
	}


	public override bool OnExit()
	{
        if (!base.OnExit())
        {
            return false;
        }

        return true;
	}


	// 패스 이동 상태
	protected bool IsPathMovement()
	{	
		return false;
	}



	public override bool Changeable(ActionState action)
	{
		if (base.Changeable(action) == false)
		{
			return false;
		}
        if (mActor.IsDontMove())
        {
            return false;
        }

		return true;
	}
}