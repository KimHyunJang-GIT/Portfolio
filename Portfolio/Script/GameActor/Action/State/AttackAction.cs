using UnityEngine;

using Portfolio.Utils;
using Portfolio.Define;
using Portfolio.Extension;

/// <summary>
/// 기본 공격 액션 상태
/// </summary>

//namespace Portfolio.Actor
//{
public class AttackAction : ActionState
{
    bool mPlayExitState = false;
    bool mPlayPauseState = false;

    float mPlayEndTime = 0f;        // 액션 재생 종료 시간
    float mComboPlayTime = 0f;      // 콤보 시퀀스 플레이 시간
    PathController mPathController = null;

    public override ActionCode actionCode => ActionCode.Attack;


    public override void onInitOnce(GameActor actor)
    {
        mPathController = mActor.GetPathController();
    }

    public override bool OnEnter()
    {
        if (base.OnEnter() == false)
        {
            return false;
        }

        if (mMoveController != null)
        {
            // 공격 대상 방향설정
            Vector3 moveVel = mActor.GetBoundDistVec(mTargetActor);
            mMoveController.Stop();
            mMoveController.MoveDir = moveVel.normalized;

            mActor.SetRotate(Quaternion.LookRotation(moveVel));
        }

        if (mPlayEndTime < Time.time)
        {
            mPlayEndTime = Time.time + 10f;
        }
        mComboPlayTime = Time.time + 5f;
        return true;
    }

    public override bool OnExit()
    {
        if (base.OnExit() == false)
        {
            return false;
        }

        mPlayExitState = false;
        mPlayPauseState = false;

        return true;
    }

    public override bool Update()
    {
        // 액터 유효성 검사
        if (!mActor.IsActive())
        {
            return OnCancel();
        }


        if (!mPlayPauseState)
        {
            // 콤보 시퀀시 재생 검사
            if (CheckComboPlayTime())
            {
                OnNextCombo();
            }
            //// 액션 재생 종료 검사
            //if (CheckPlayEndTime())
            //{                
            //    return OnPlayEnd();
            //}

            // 공격 가능범위 체크
            if (mMoveController != null)
            {
                mMoveController.Stop();
            }
        }
        return true;
    }

    // 액션 재생 종료 시간
    bool CheckPlayEndTime()
    {
        return (mPlayEndTime <= Time.time) ? true : false;
    }

    // 콤보 시퀀스 재생 시간
    bool CheckComboPlayTime()
    {
        return (mComboPlayTime <= Time.time) ? true : false;
    }

    void OnNextCombo()
    {
    }

    // 액션 상태 취소
    public override bool OnCancel()
    {
        mPlayExitState = true;
        mPlayPauseState = false;

        return false;
    }   

    // 에니메이션 상태 시작 시 호출되는 이벤트 함수
    public override void OnAnimatorStateBegin(AnimatorStateInfo animState)
    {
        base.OnAnimatorStateBegin(animState);

        //if (this.EqualHash(animState.fullPathHash))
        {
            mPlayExitState = false;

            // 액션 재생 종료 시간
            mPlayEndTime = animState.GetPlayEndTime();
            mComboPlayTime = (animState.GetPlayTime() * 0.4f) + Time.time;

            if (mMoveController != null)
            {
                Vector3 moveVel = mActor.GetBoundDistVec(mTargetActor);
                mMoveController.Stop();
                mMoveController.MoveDir = moveVel.normalized;
            }
        }
    }

    /// <summary>
    /// 액션 캔슬이 가능한지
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


        if (base.Changeable(action) == false)
        {
            return false;
        }

        if (mActor.Conditions.HasCondition(ActorConditionType.DontAttack))
        {
            return false;
        }

        // 전환불가 액션 타입
        if (action is AttackAction)
        {
            return false;
        }

        //// 스킬 액션은 수동시전 일때만 강제전환
        //if (!autoCast && action is SkillAction)
        //{
        //    return true;
        //}

        // 재생종료 상태일 때만 전환
        return mPlayExitState;
    }
}
//}