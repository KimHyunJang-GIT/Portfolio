using System;
using System.Collections.Generic;
using UnityEngine;

using Portfolio.Pattern;


// 액션 상태 타입
public enum ActionCode
{
    None = 0,
    Idle = 1,           // 스텐드 액션
    MovePos = 2,        // 뛰기 액션
    MoveDir = 3,        // 뛰기 액션 
    Attack = 4,         // 공격 액션
    Skill = 5,          // 스킬 액션
    Hit = 6,            // 피격 액션
    AttackDir = 7,
    Tumbling = 8,
    Dead = 10,          // 사망 액션
    Spawn = 20,         // 스폰 액션
    Resurrect = 21,     // 부활 액션
    Win = 30,           // 승리 액션

    Stun = 50,          // 스턴 액션
};


/// <summary>
/// 액션 상태 추상 클래스
/// </summary>
public abstract class ActionState : FsmState
{
	public abstract ActionCode actionCode { get; }
	public virtual void onInitOnce(GameActor actor) { }
	public virtual void onInitCompleted() { }

	// 타겟 액터
	protected GameActor mTargetActor = null;
	public GameActor TargetActor {
		get { return mTargetActor; }
		set { mTargetActor = value; }
	}

    protected GameActor mActor = null;
	public GameActor GetActor() { return mActor; }

	protected ActorAbility mAbility = null;
	protected MoveController mMoveController = null;
	protected Transform mTransform = null;
	protected Animator mAnimator = null;

	// 액션 에니메이션 플레이 상태
	protected bool mAnimatorStateEnter = false;

    // 액션 상태 생성자
    public void InitOnce(GameActor actor)
	{
		mActor = actor;
		if (mActor != null)
        {
			mAbility = mActor.GetAbility();
			mTransform = mActor.GetTransform();
			mMoveController = mActor.GetMoveController();
			onInitOnce(actor);
        }
		else
		{
			Debug.LogError("ActionState.Create() : 액터 오브젝트에 대한 참조가 널 입니다!");
		}
	}

	// 액션 상태 전환
	public override bool OnEnter()
	{
		if (base.OnEnter() == false)
        {
            return false;
        }

        mAnimatorStateEnter = false;
        //mActionController.SetParam2PlayCombo(mPlayCombo);

        return true;
	}

	// 액션 상태 해제
	public override bool OnExit()
    {
        if (base.OnExit() == false)
        {
            return false;
        }

        mAnimatorStateEnter = false;

		return true;
    }

	// 액션 상태 취소
	public virtual bool OnCancel()
	{		
		return true;
	}


	public override bool Update()
    {
        if (mActor == null || mAnimator == null)
        {
            return false;
        }
		return true;
	}

	// 액션 캔슬이 가능한 상태?
	public virtual bool CanCancel(ActionState action)
	{		
		return true;
	}

	// 상태 전환 가능한 타입 검사
	public virtual bool Changeable(ActionState action)
    {
		if (action == null)
        {
            Debug.LogWarning($"ActionState.Changeable() : [{GetType().Name}] Change Action Null!");
			return false;
		}
		// 행동 불능상태에서 상태전환 안된게 처리
		if (mActor == null || mActor.IsCC())
        {
			return false;
		}
		return true;
	}

	// 에니메이션 상태 시작 시 호출되는 이벤트 함수
	public virtual void OnAnimatorStateBegin(AnimatorStateInfo animState)
	{
		mAnimatorStateEnter = true;
	}

	// 에니메이션 상태 종료 시 호출된니다.
	public virtual void OnAnimatorStateExit(AnimatorStateInfo animState)
	{
		mAnimatorStateEnter = false;
	}

	// 타겟액터 유효성 검사
	protected virtual bool IsTargetActive()
	{
		return (mTargetActor == null || !mTargetActor.IsActive()) ? false : true;
	}

	/// <summary>
	/// 액션 에니메이션 플레이 상태
	/// </summary>
	/// <returns></returns>
	protected bool IsAnimatorEnter() => mAnimatorStateEnter;

	// 에니메이션 해쉬키 비교 
	protected virtual bool EqualHash(int nameHash) => false;
}

static public class ActionStateExtention
{
	// 마지막 프레임인지 검사한다
	public static bool IsPlayEnd(this AnimatorStateInfo animState)
	{
		return (animState.normalizedTime < 1f) ? false : true;
//		return (animState.normalizedTime >= 0.99f) ? true : false;
	}

	// 현재 액션 상태를 종료할지 판단한다
	public static bool IsExitTime(this AnimatorStateInfo animState, int nameHash)
	{		
		if (animState.EqualHash(nameHash) || !animState.IsPlayEnd()) return false;
		return true;
	}

	// 에니메이션 재생시간 얻기
	public static float GetPlayTime(this AnimatorStateInfo animState)
	{
        float normalizedCount = (float)Mathf.FloorToInt(animState.normalizedTime);
		float elapseTime = (animState.normalizedTime - normalizedCount) * animState.length;
		// 플레이 속도에 따른 시간차 적용
		float lengthTime = animState.length - elapseTime;
		// 재생시간 - 경과된 시간
		return lengthTime;
	}

	// 에니메이션 재생 종료시간 얻기
	public static float GetPlayEndTime(this AnimatorStateInfo animState)
	{
		float normalizedCount = (float)Mathf.FloorToInt(animState.normalizedTime);
		float elapseTime = (animState.normalizedTime - normalizedCount) * animState.length;
		// 플레이 속도에 따른 시간차 적용
		float lengthTime = animState.length - elapseTime;
		// 재생시간 - 경과된 시간
		return (lengthTime + Time.time);
	}

	// 에니메이션 재생 중인 클립 얻기
	public static AnimationClip GetPlayClip(this Animator animator)
	{
		if (animator == null)
			return null;
		
		AnimationClip clip = null;
		var clipInfos = animator.GetCurrentAnimatorClipInfo(0);
		for (int i = 0; i < clipInfos.Length; ++i)
		{				
			if (clipInfos [i].clip != null) {
				clip = clipInfos [i].clip;
				break;
			}
		}
		return clip;
	}

	// 에니클립에 할당된 공격키 이벤트 카운트를 추출한다
	public static int GetAttackKeyCount(this AnimationClip animClip)
	{
		int keyCount = 0;
		if (animClip != null) 
		{
			var events = animClip.events;
			if (events != null) {
				AnimationEvent animEvent;
				for (int i = 0; i < events.Length; ++i) {
					animEvent = events [i];
					if (animEvent == null || string.IsNullOrEmpty (animEvent.functionName))
						continue;
					if (animEvent.functionName.Equals ("OnAttackKeyEvent") ||
					    animEvent.functionName.Equals ("OnProjectileKeyEvent")) {
						keyCount++;
					}
				}
			}
		}
		return keyCount;
	}

	// 에니메이션 해쉬키 비교 
	public static bool EqualHash(this AnimatorStateInfo animState, int nameHash)
	{		
		return (animState.fullPathHash == nameHash) ? true : false;
	}
}