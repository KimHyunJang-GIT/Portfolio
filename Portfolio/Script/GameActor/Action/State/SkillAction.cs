using UnityEngine;


/// <summary>
/// 스킬 액션 상태
/// </summary>

public class SkillAction : ActionState
{
    public override ActionCode actionCode => ActionCode.Skill;

    public override void onInitOnce(GameActor actor)
    {
    }


    public override bool OnEnter()
    {        
        if (!base.OnEnter())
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


    public override bool CanCancel(ActionState action)
    {
        if (action is DeadAction)
            return true;

        if (action is TumblingAction)
            return true;

        // 액션이 재생중인지 체크
        if (IsAnimatorEnter() == false)
        {
            return true;
        }

        return !mActor.GetSkillController().ultimateSkill.IsUsing();
    }

    /// <summary>
    /// 스킬 액션 상태 전환
    /// </summary>
    /// <param name="action"></param>
    /// <param name="autoCast"></param>
    /// <returns></returns>
    public override bool Changeable(ActionState action)
    {
        // 강제전환 액션 타입
        if (action is DeadAction)
        {
            return true;
        }

        if (!base.Changeable(action))
        {
            return false;
        }

        // 전환불가 액션 타입
        if (action is SkillAction)
        {
            return false;
        }

        return true;
    } 
}
