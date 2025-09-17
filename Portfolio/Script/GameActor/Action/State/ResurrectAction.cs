using UnityEngine;

/// <summary>
/// 부활 액션 상태
/// </summary>

public class ResurrectAction : ActionState
{
    public override ActionCode actionCode => ActionCode.Resurrect;

    float mRemainTime = 2f;

    public override bool OnEnter(){
		
		if (base.OnEnter() == false)
        {
			return false;		
		}

		if (mMoveController != null)
        {
			mMoveController.Stop();
			mMoveController.MoveDir = Vector3.zero;
		}

        mActor.AddCondition(ActorConditionType.DontAttack);
        mActor.AddCondition(ActorConditionType.DontSkill);

        mRemainTime = 2f;

        return true;
    }

	public override bool OnExit()
    {
        if (!base.OnExit())
        {
            return false;
        }

        mActor.Conditions.RemoveCondition(ActorConditionType.DontAttack);
        mActor.Conditions.RemoveCondition(ActorConditionType.DontSkill);

        return true;
	}

	public override bool CanCancel(ActionState action)
	{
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

        return mRemainTime <= 0f;
    }

    public override bool Update()
    {
        if (base.Update() == false)
        {
            return false;
        }

        mRemainTime -= Time.deltaTime;

        return true;
    }
}