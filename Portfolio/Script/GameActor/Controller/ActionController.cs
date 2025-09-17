using System.Collections.Generic;

using UnityEngine;
using UnityEngine.AI;

using Portfolio.Utils;
using Portfolio.Datas;
using Portfolio.Define;
using Portfolio.Extension;

/// <summary>
/// 액터 오브젝트 액션 컨트롤러 컴포넌트
/// </summary>
public partial class ActionController : ActorController
{
    public Animator GetAnimator() { return mAnimator; }

	private AnimatorOverrideController mAnimOverrider = null;
    private Dictionary<ActionCode, ActionState> mActionStates = null;

    // 현재 에니메이터를 넘겨준다.
    protected Animator mAnimator = null;

    /// <summary>
    /// 에니메이션 속도 제어
    /// </summary>
    public float PlaySpeed
    {
		get 
		{
			return mAnimator.speed;
		}		
	}

    /// <summary>
    /// Animator 업데이트 모드 변경
    /// </summary>
    /// <param name="mode"></param>
    public void SetUpdateMode(AnimatorUpdateMode mode)
	{
        if (mAnimator != null && mAnimator.updateMode != mode)
        {
            mAnimator.updateMode = mode;
        }
	}

    /// <summary>
    /// Animator 컬링 모드 변경
    /// </summary>
    /// <param name="cullingMode"></param>
    public void SetCullingMode(AnimatorCullingMode cullingMode)
	{
        if (mAnimator != null && mAnimator.cullingMode != cullingMode)
        {
            mAnimator.cullingMode = cullingMode;
        }
	}

    /// <summary>
    /// 현재 플레이중인 액션 코드
    /// </summary>
    [SerializeField] ActionCode mPlayActionCode = ActionCode.Idle;
    public ActionCode PlayActionCode
    {
		get { return mPlayActionCode; }
        set 
		{	
			if (!mActionStates.ContainsKey(mPlayActionCode))
            {
				DLogger.Error($"ActionController.PlayActionCode() : [{mPlayActionCode}] 액션 코드를 찾을 수 없습니다.");
				return;
			}			
			// 액션 블록킹 
			if (mActionStates[mPlayActionCode].Changeable(mActionStates[value]))
            {
                ActionCode lastCode = mPlayActionCode;
                mActionStates[mPlayActionCode].OnExit();
				mPlayActionCode = value;
				mActionStates[mPlayActionCode].OnEnter();
            }
        }
    }

    /// <summary>
    /// 다음 플레이 대기중인 액션 코드
    /// </summary>
	public ActionCode NextPlayCode { get; set; } = ActionCode.None;

    // 현재 플레이중인 액션 스테이트
    public ActionState GetPlayAction() => this[mPlayActionCode];

	// 액션 코드로 해당 상태를 얻는다
	public ActionState GetActionState(ActionCode code)
    {
		if (!mActionStates.ContainsKey (code))
        {
			DLogger.Error($"ActionController.GetActionState() : [{code}] 유효하지 않은 액션 코드입력!");
			return null;
		}		
		return mActionStates[code];
	}
	public T GetActionState<T>(ActionCode code) where T : ActionState
    {
		return mActionStates[code] as T;
	}

    /// <summary>
    /// 액션 스테이트 인덱서
    /// </summary>
    /// <param name="code"></param>
    /// <returns></returns>
    public ActionState this[ActionCode code]
    {
		get
        {
			if (mActionStates == null || !mActionStates.ContainsKey(code))
            {
                DLogger.Error($"ActionController : [{code}] 유효하지 않은 액션 코드입력!");
				return null;
			}			
			return mActionStates[code];
		}			
	}

	// 액션파라메터 해쉬키
	static readonly protected int ActionCodeHash = Animator.StringToHash("ActionCode");
	static readonly protected int ActionComboHash = Animator.StringToHash("ActionCombo");

    /// <summary>
    /// 
    /// </summary>
    /// <param name="actor"></param>
	public override void Init(GameActor actor)
	{
		base.Init(actor);

		// action state 등록
		SetAnimator();
		if (mActionStates == null)
        {
			mActionStates = new Dictionary<ActionCode, ActionState>();
            registerAction(new IdleAction());            // 스텐드액션 
            registerAction(new SpawnAction());           // 스폰액션 
            registerAction(new MovePosAction());          // 뛰기액션(위치지정)
            registerAction(new MoveDirAction());          // 뛰기액션(방향지정)		
            registerAction(new HitAction());             // 피격액션
			registerAction(new DeadAction());            // 데드액션
			registerAction(new SkillAction());           // 제자리 스킬액션

			// 액터 타입별 액션 설정
			if (mActor.ActorType == ActorType.Player ||
				mActor.ActorType == ActorType.Npc)
            {			
				registerAction(new WinAction ());        // 승리액션
				registerAction(new ResurrectAction ());  // 부활액션
                registerAction(new TumblingAction());    // 구르기액션 
            }
        }

        // 메인플레이어만 스폰동작 구동
        if (mActor.IsMainPlayer() ||
            mActor.ActorType == ActorType.Monster)
        {
            //PlaySpawnAction();
            PlayIdleAction();
        }
	}

    void registerAction(ActionState action)
    {
        action.InitOnce(mActor);
        mActionStates.Add(action.actionCode, action);
    }


    /// <summary>
    /// 
    /// </summary>
    void Update()
    {
        // 현재 재생중인 액션이 없다면
        // 예약된 액션으로 변경 
        if (NextPlayCode != ActionCode.None)
        {
            ActionState playState = GetActionState(mPlayActionCode);
            if (playState != null)
            {
                ActionState nextState = GetActionState(NextPlayCode);
                if (playState.Changeable(nextState))
                {
                    PlayActionCode = NextPlayCode;
                    NextPlayCode = ActionCode.None;
                }
            }
            else
            {
                PlayActionCode = NextPlayCode;
                NextPlayCode = ActionCode.None;
            }
        }
        // 현재 액션 업데이트가 실패 하면 
        // 예약된 액션으로 변경
        ActionState playAction = GetPlayAction();
        if (playAction != null)      
		{
            playAction.Update();
        }
    }

    /// <summary>
    /// 에니메이터 컴포넌트 새로 참조
    /// </summary>
    public void SetAnimator()
	{
		// 상하체 레이어별 에니메이터 참조
		mAnimator = GetComponent<Animator>();
		if (mAnimator == null)
        {
            mAnimator = GetComponentInChildren<Animator>();
            if (mAnimator == null)
            {
                DLogger.Error($"ActionController.SetAnimator() : [{gameObject.name}] Animator is null!");
                return;
            }          
        }
    }

    /// <summary>
    /// 에니메이터에 할당된 에니메이션을 오버라이드한다
    /// </summary>
    /// <param name="overrideName"></param>
    /// <param name="overrideClip"></param>
    public void SetOverrideAnimation(string overrideName, AnimationClip overrideClip)
	{
        // 테이블에 세팅된 스킬 에니클립을 리바인딩
        if (mAnimOverrider == null || overrideClip == null)
        {
            return;
        }

		var animClips = new List<KeyValuePair<AnimationClip, AnimationClip>>(mAnimOverrider.overridesCount);
		mAnimOverrider.GetOverrides(animClips);

		int index = animClips.FindIndex(x => (x.Key != null && x.Key.name.Equals(overrideName)));
		if (index == -1)
		{
			// 3번 일반/필살기/간소화 스킬 재검색
			if (overrideName.Equals("skill3") ||
				overrideName.Equals("skill_ex"))
			{
				index = animClips.FindIndex(x => (x.Key != null && 
					(x.Key.name.Equals("skill3") || x.Key.name.Equals("skill_ex"))));
			}
		}
		
		if (index != -1)
		{
			if (animClips[index].Value != overrideClip)
			{
				animClips[index] = new KeyValuePair<AnimationClip, AnimationClip>(animClips[index].Key, overrideClip);
				mAnimOverrider.ApplyOverrides(animClips);
				// 모든 애니메이션 속성을 유니티 리바인딩하기 때문에 클립 세팅 후 설정
//				mAnimator.runtimeAnimatorController = mAnimOverrider;
			}
		}
	}

    /// <summary>
    /// 에니메이터에 할당된 에니메이션 리스트를 오버라이드한다
    /// </summary>
    /// <param name="overrideAnims"></param>
    public void SetOverrideAnimations(Dictionary<string, AnimationClip> overrideAnims)
	{
        // 테이블에 세팅된 스킬 에니클립을 리바인딩
        if (overrideAnims == null || overrideAnims.Count == 0)
        {
            return;
        }

		mAnimOverrider = new AnimatorOverrideController(mAnimator.runtimeAnimatorController);
		mAnimOverrider.name = mAnimator.runtimeAnimatorController.name + "_override";
		mAnimator.runtimeAnimatorController = mAnimOverrider;

		var animClips = new List<KeyValuePair<AnimationClip, AnimationClip>>(mAnimOverrider.overridesCount);
		mAnimOverrider.GetOverrides(animClips);

		// 스킬 상태노드에 설정된 에니클립을 교체해준다
		var iterator = overrideAnims.GetEnumerator();
		while (iterator.MoveNext())
		{
			AnimationClip overrideAnim = iterator.Current.Value;
            if (overrideAnim == null)
            {
                continue;
            }

			int index = animClips.FindIndex(x => (x.Key != null && x.Key.name.Equals(iterator.Current.Key)));
            if (index != -1)
            {
                animClips[index] = new KeyValuePair<AnimationClip, AnimationClip>(animClips[index].Key, overrideAnim);
            }
            else
            {
                // 3번 일반/필살기/간소화 스킬 재검색
                if (iterator.Current.Key.Equals("skill3") ||
                    iterator.Current.Key.Equals("skill_ex"))
                {
                    index = animClips.FindIndex(x => (x.Key != null &&
                        (x.Key.name.Equals("skill3") || x.Key.name.Equals("skill_ex"))));
                    if (index != -1)
                        animClips[index] = new KeyValuePair<AnimationClip, AnimationClip>(animClips[index].Key, overrideAnim);
                }
            }
		}	
		mAnimOverrider.ApplyOverrides(animClips);
		// 모든 애니메이션 속성을 유니티 리바인딩하기 때문에 클립 세팅 후 설정
		mAnimator.runtimeAnimatorController = mAnimOverrider;
	}

    /// <summary>
    /// 강제로 액션 전환처리
    /// </summary>
    /// <param name="actionCode"></param>
    public void SetForceAction(ActionCode actionCode)
    { 
		if (!mActionStates.ContainsKey(mPlayActionCode))
        {
			DLogger.Error($"ActionController.SetForceAction() : [{actionCode}] 액션 코드를 찾을 수 없습니다.");
			return;
		}

        ActionCode lastCode = mPlayActionCode;
        ActionState playAction = GetPlayAction();
		if (playAction != null)
        {
            GetActionState(mPlayActionCode).OnExit();
		}

		NextPlayCode = ActionCode.None;
		mPlayActionCode = actionCode;
		GetActionState(mPlayActionCode).OnEnter();
    }

    /// <summary>
    /// 현재 액션이 전환 가능한 상태인지 검사.
    /// </summary>
    /// <param name="code"></param>
    /// <param name="autoCast"></param>
    /// <returns></returns>
    public bool ChangeableState(ActionCode code, bool autoCast)
	{
		ActionState playAction = GetPlayAction();
        if (playAction == null)
        {
            return true;
        }
		return playAction.Changeable(mActionStates[code]);
	}

    /// <summary>
    /// 피격 호출 이벤트
    /// </summary>
    /// <param name="damageData"></param>
    private void OnDamage()
	{
        if (mActor.ActorType == ActorType.Monster)
        {
            if (Random.Range(0, 10) >= 5)
            {
                HitAction hitAction = GetActionState<HitAction>(ActionCode.Hit);
                SetForceAction(ActionCode.Hit);
            }
        }
	}

    /// <summary>
    /// 액터 사망 이벤트
    /// </summary>
    /// <param name="deadData"></param>
    private void OnDeadEvent()
	{
		// 딜레이 액션 루틴 정지
		StopAllCoroutines();

		// 액션(데드) 상태가 존재시에만 액션 전환(없으면 소멸처리)
		Vector3 hitDir = mTransform.forward;
		PlayDeadAction(hitDir);
	}

    /// <summary>
    /// idle 액션 전환 처리 
    /// </summary>
    public void PlayIdleAction()
	{
		if (ChangeableState(ActionCode.Idle, true)) 
		{
            ActionState playAction = GetPlayAction();
            if (playAction != null)
            {
                playAction.TargetActor = null;
            }
			PlayActionCode = ActionCode.Idle;
		}
    }

    /// <summary>
    /// 승리 액션 전화 처리 
    /// </summary>
    public void PlayWinAction()
	{
        if (GetPlayAction().CanCancel(GetActionState(ActionCode.Win)) == false)
        {
            return;
        }

        ActionState actionState = GetActionState(ActionCode.Win);
		if (actionState != null)
        {
			SetForceAction(ActionCode.Win);
		}
	}

    /// <summary>
    /// 스폰 액션 전화 처리 
    /// </summary>
    public void PlaySpawnAction()
	{
		ActionState actionState = GetActionState(ActionCode.Spawn);
		if (actionState != null)
        {
			PlayActionCode = ActionCode.Spawn;
		}
	}

    /// <summary>
    /// 위치지정 뛰기액션 전환 처리
    /// </summary>
    /// <param name="movePos"></param>
    /// <param name="sqrGoalRange"></param>
    public void PlayMovePosAction(Vector3 movePos, float sqrGoalRange = 0.004f/*sqrt magnitude*/)
	{
		var runAction = GetActionState<MovePosAction>(ActionCode.MovePos);
		if (runAction != null)
        {
			runAction.mMovePos = movePos;
			runAction.mSqrGoalRange = sqrGoalRange;
			PlayActionCode = ActionCode.MovePos;
		}
	}


    /// <summary>
    /// 방향지정 뛰기액션 전환 처리
    /// </summary>
    /// <param name="moveVel"></param>
    public void PlayMoveDirAction(Vector3 moveVel)
    {
        var runDirAction = GetActionState<MoveDirAction>(ActionCode.MoveDir);
        if (runDirAction != null)
        {
            runDirAction.mMoveVel = moveVel;
            PlayActionCode = ActionCode.MoveDir;
            NextPlayCode = ActionCode.None;
        }
    }


    /// <summary>
    /// 사망액션 전환처리 
    /// </summary>
    /// <param name="hitDir"></param>
    /// <param name="reaction"></param>
    public void PlayDeadAction(Vector3 hitDir)
	{
		var deadAction = GetActionState<DeadAction>(ActionCode.Dead);
		if (deadAction != null)
        {
			deadAction.mHitDir = hitDir;
			SetForceAction(ActionCode.Dead);
		}
	}

    /// <summary>
    /// 부활액션 전환처리 
    /// </summary>
    public void PlayResurrectAction()
	{        
        var resurrectAction = GetActionState<ResurrectAction>(ActionCode.Resurrect);
		if (resurrectAction != null)
        {
			SetForceAction(ActionCode.Resurrect);
		}
	}

    /// <summary>
    /// 시작프레임 변경 normalizedTime = [0~1]
    /// </summary>
    /// <param name="stateNameHash"></param>
    /// <param name="normalizedTime"></param>
	public void SetStartFrame(int stateNameHash, float normalizedTime)
    {
		if (mAnimator == null)
        {
			DLogger.Error($"ActionController.SetStartFrame() : [{gameObject.name}] Animator is null!");
			return;
		}
		int layerIndex = 0; // mAnimator.GetLayerIndex(hashName);
        if (mAnimator.HasState(layerIndex, stateNameHash))
        {
            mAnimator.CrossFade(stateNameHash, 0.001f, layerIndex, normalizedTime);
        }
    }



    /// <summary>
    /// 공속 증가감 비율 상태에 따른 에니메이션 속도 제어
    /// </summary>
    public void SetAnimSpeed2AtkStat()
	{
        //if (GetPlayAction() is AttackAction)
        //{
        //    var ability = mActor.GetActorAbility();
        //    if (ability != null)
        //    {
        //        mActionController.PlaySpeed = 1f;// Mathf.Clamp(ability.AtkSpdRateFactor(), 0.5f, 1.5f);
        //    }
        //}
	}


    /// <summary>
    /// 액션 콤보 파라메터 설정 
    /// </summary>
    /// <param name="combo"></param>
    public void SetActionCombo(int combo)
    {
        if (mAnimator.GetInteger(ActionComboHash) != combo)
        {
            mAnimator.SetInteger(ActionComboHash, combo);
        }
    }


    public void SetBattleState(bool value)
    {
        string name = "BattleState_b";
        mAnimator.SetBool(name, value);
    }


    /// <summary>
    /// 액션 컨트롤러 파라메터 존재유무
    /// </summary>
    /// <param name="param"></param>
    /// <returns></returns>
	public bool HasParameter(string param)
    {		
		AnimatorControllerParameter[] parameters = mAnimator.parameters;
		for (int i=0; i<parameters.Length; ++i)
        {
			if (parameters[i].name.Equals(param))
				return true;
		}	
		return false;
	}

    /// <summary>
    /// 에니메이터 float 파라메터 설정
    /// </summary>
    /// <param name="name"></param>
    /// <param name="value"></param>
    public void SetFloatParameter(string name, float value)
    {
        if (mAnimator.GetFloat(name) != value)
            mAnimator.SetFloat(name, value);
    }

    /// <summary>
    /// 에니메이터 int 파라메터 설정
    /// </summary>
    /// <param name="name"></param>
    /// <param name="value"></param>
    public void SetIntegerParameter(string name, int value)
    {
        if (mAnimator.GetInteger(name) != value)
            mAnimator.SetInteger(name, value);
    }

    /// <summary>
    /// 에니메이터 float 파라메터 설정
    /// </summary>
    /// <param name="name"></param>
    /// <param name="value"></param>
    public void SetBoolParameter(string name, bool value)
    {
        if (mAnimator.GetBool(name) != value)
            mAnimator.SetBool(name, value);
    }

    /// <summary>
    /// 발포 에니메이터 파라메터 설정
    /// </summary>
    /// <param name="value"></param>
    public void SetFireParameter(bool value)
    {
        if (value)
        {
            string name = "Shoot_t";
            mAnimator.SetTrigger(name);
        }

        {
            string name = "Shoot_b";
            if (mAnimator.GetBool(name) != value)
                mAnimator.SetBool(name, value);
        }
    }


    /// <summary>
    /// 리로딩 에니메이터 파라메터 설정
    /// </summary>
    /// <param name="value"></param>
    public void SetReloadParameter(bool value)
    {
        if (value == true)
        {
            string name = "Reload_t";
            mAnimator.SetTrigger(name);
        }

        {
            string name = "Reload_b";
            if (mAnimator.GetBool(name) != value)
                mAnimator.SetBool(name, value);
        }
    }


    /// <summary>
    /// 이동속도 에니메이터 파라메터 설정
    /// </summary>
    /// <param name="value"></param>
    public void SetSpeedParameter(float value)
    {
        string name = "Speed_f";
        if (mAnimator.GetFloat(name) != value)
            mAnimator.SetFloat(name, value);
    }

    public void SetAttackSpeedParameter(float value)
    {
        string name = "AttackSpeed_f";
        if (mAnimator.GetFloat(name) != value)
            mAnimator.SetFloat(name, value);
    }

    /// <summary>
    /// 이속 증가감 비율 상태에 따른 에니메이션 속도 제어
    /// </summary>
    public void SetMoveSpeedParameter(float value)
    {
        string name = "MoveSpeed_f";
        if (mAnimator.GetFloat(name) != value)
            mAnimator.SetFloat(name, value);
    }

    public void SetDeathParameter(bool value)
    {
        if (value == true)
        {
            string name = "Death_t";
            mAnimator.SetTrigger(name);
        }

        string name1 = "Death_b";
        if (mAnimator.GetBool(name1) != value)
            mAnimator.SetBool(name1, value);
    }

    /// <summary>
    /// 스킬 시전 에니메이터 파라메터 설정
    /// </summary>
    /// <param name="value"></param>
    public void SetSkillParameter(bool value)
    {
        if (value == true)
        {
            string name = "SkillCast_t";
            mAnimator.SetTrigger(name);
        }
   
        string name1 = "SkillCast_b";
        if (mAnimator.GetBool(name1) != value)
            mAnimator.SetBool(name1, value);
    }

    /// <summary>
    /// 구르기 에니메이터 파라메터 설정
    /// </summary>
    /// <param name="value"></param>
    public void SetTumblingParameter(bool value)
    {
        if (value == true)
        {
            string name = "Tumbling_t";
            mAnimator.SetTrigger(name);
        }

        {
            string name = "Tumbling_b";
            if (mAnimator.GetBool(name) != value)
                mAnimator.SetBool(name, value);
        }
    }

    /// <summary>
    /// 대쉬 에니메이터 파라메터 설정
    /// </summary>
    /// <param name="value"></param>
    public void SetDashParameter(bool value)
    {
        string name = "Dash_b";
        if (mAnimator.GetBool(name) != value)
            mAnimator.SetBool(name, value);
    }

    /// <summary>
    /// 넉다운 에니메이터 파라메터 설정
    /// </summary>
    /// <param name="value"></param>
    public void SetKnockDownParameter(bool value)
    {
        if (value)
        {
            string name = "KnockDown_t";
            mAnimator.SetTrigger(name);
        }

        {
            string name = "KnockDown_b";
            if (mAnimator.GetBool(name) != value)
                mAnimator.SetBool(name, value);
        }
    }

    /// <summary>
    /// 넉다운 에니메이터 파라메터 가져오기
    /// </summary>
    /// <param name="value"></param>
    public bool GetKnockDownParameter()
    {
        string name = "KnockDown_b";
        return mAnimator.GetBool(name);
    }

    /// <summary>
    /// 구르기 에니메이터 파라메터 가져오기
    /// </summary>
    /// <param name="value"></param>
    public bool GetTumblingParameter()
    {
        string name = "Tumbling_b";
        return mAnimator.GetBool(name);
    }

    /// <summary>
    /// 대쉬 에니메이터 파라메터 가져오기
    /// </summary>
    /// <param name="value"></param>
    public bool GetDashParameter()
    {
        string name = "Dash_b";
        return mAnimator.GetBool(name);
    }
}