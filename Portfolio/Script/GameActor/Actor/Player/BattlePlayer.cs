using Portfolio.Extension;
using Portfolio.Management;

using System;
using System.Collections.Generic;

using UnityEngine;

/// <summary>
/// 전투장면 플레이어 액터 클래스
/// </summary>
public class BattlePlayer : BattleActor
{
    public override ActorType ActorType => ActorType.Player;
    public override ActorAbility GetAbility() => mAbility;
    public PlayerAbility GetAbilityEx() => mAbility;
    protected PlayerAbility mAbility = null;


    public bool IsRecoveryState
    {
        get { return mRecoveryState; }
        set
        {
            bool stateChanged = mRecoveryState != value;
            mRecoveryState = value;
            if (stateChanged)
            {
                if (mRecoveryState)
                {
                    InvokeRepeating("HPRecoveryInvoke", GetAbility().RecoveryDelay, 1f);
                }
                else
                {
                    CancelInvoke("HPRecoveryInvoke");
                    Debug.Log("BattlePlayer.IsRecoveryState: 체력회복 호출을 중단합니다.");
                }
            }
        }
    }
    bool mRecoveryState = false;


    // 메인 플레이어 타입여부
    [SerializeField] bool mIsMainPlayer = false;
    [SerializeField] bool mIsHostPlayer = false;

    protected PinchController mPinchController = null;

    // 도트 데미지 컨트롤러 (상태이상 로직 연동시 제거 예정)
    DotDamageController mDotController = null;
    SkillGaugeController mSkillGaugeController = null;

    private float mAimingDuration = 5f;
    private float mHPRecoveryRate = 1.3f;   // HP회복 초당 회복률


    /// <summary>
    /// 게임 장면에 진입시 호출된다
    /// </summary>
    /// <param name="spawnEvent"></param>
    /// <returns></returns>
    public override bool OnSceneEnter()
    {
        // 서버 정보 설정

        mAbility = new PlayerAbility();
        mAbility.Init();

        // 메인 플레이어 교체 이벤트 등록
        if (mIsMainPlayer)
        {
            // 액터 이벤트 함수
            AddEvent<PlayerChangeEvent>();

            // 도트 데미지 컨트롤러
            mDotController = gameObject.GetOrAddComponent<DotDamageController>();
        }

        // 액터 컨트롤러 초기화
        mAnimEventController = gameObject.GetOrAddComponent<AnimEventController>();
        mMoveController = gameObject.GetOrAddComponent<MoveController>();
        mPathController = gameObject.GetOrAddComponent<PathController>();
        mPinchController = gameObject.GetOrAddComponent<PinchController>();
        mSkillGaugeController = gameObject.GetOrAddComponent<SkillGaugeController>();


        AddEvent<BattleEndEvent>();

        base.OnSceneEnter();

        // 장면 중계 이벤트 등록
        if (GetBrodCast<PlayerChangeBrodCast>() != null)
            GetBrodCast<PlayerChangeBrodCast>().AddListener(OnBrodCastPlayerChange);

        return true;
    }

    /// <summary>
    /// 게임 장면 진입 이후 호출되는 초기화 함수
    /// </summary>
    protected override void onInit()
    {
        base.onInit();

        // 플레이어 액터는 스킬연출때문에 AlwaysAnimate로 설정
        mActionController?.SetCullingMode(AnimatorCullingMode.AlwaysAnimate);
        mAnimEventController?.Init(this);
        mPathController?.Init(this);
        mPinchController?.Init(this);
        mDotController?.Init(this);
        mSkillGaugeController?.Init(this);

        ChangeMainPlayer();
    }

    /// <summary>
    /// 게임 장면에서 떠날때 호출된다
    /// </summary>
    /// <param name="delayTime"></param>
    public override void OnSceneLeave(float delayTime)
    {
        // 장면 중계 이벤트 해제
        if (GetBrodCast<PlayerChangeBrodCast>() != null)
            GetBrodCast<PlayerChangeBrodCast>().RemoveListener(OnBrodCastPlayerChange);

        base.OnSceneLeave(delayTime);
    }

    /// <summary>
    /// 플레이어 교체 중계 이벤트
    /// </summary>
    /// <param name="mainActor"></param>
    protected void OnBrodCastPlayerChange(GameActor mainActor)
    {
        // 팀 체크
        if (mainActor != null &&
            mainActor.Team == this.Team)
        {
            // 교체된 플레이어가 자신이면 메인설정			
            bool isMainPlayer = (mainActor == this) ? true : false;
            if (mIsMainPlayer != isMainPlayer)
            {
                mIsMainPlayer = isMainPlayer;
                ChangeMainPlayer();
            }
        }
    }     

    /// <summary>
    /// 액터 사망 처리
    /// </summary>
    /// <param name="deadEvent"></param>
    public override bool SetDead(GameActor atkActor, bool sync)
    {
        if (base.SetDead(atkActor, sync))
        {
            IsRecoveryState = false;
            return true;
        }

        return false;
    }

    /// <summary>
    /// 메인 플레이어 상태 변경시 호출
    /// </summary>
    protected void ChangeMainPlayer()
    {
        if (mIsMainPlayer)
        {
            // 기존 메인 플레이어의 패스정보를 복제한다
            GameActor otherActor = ActorManager.Instance.MainPlayer;
            if (otherActor != null)
            {
                mPathController.Copy(otherActor.GetPathController());
            }
            // 매니저에 메인 플레이어 등록
            ActorManager.Instance.MainPlayer = this;

        }

        // 교체 이벤트 송신
        GetEvent<PlayerChangeEvent>()?.Invoke(mIsMainPlayer);
    }

    /// <summary>
    /// 기본 어그로(타겟팅) 우선순위 (선순 0 - 후순 100)
    /// </summary>
    /// <param name="actor"></param>
    /// <param name="priority"></param>
    /// <returns></returns>
    public override int GetAggroPriority()
    {
        int aggroPriority = base.GetAggroPriority();
        return aggroPriority;
    }

    /// <summary>
    /// 액터 데미지 처리
    /// </summary>
    /// <param name="hitData"></param>
    /// <returns></returns>
    public override bool SetDamage(int dmgHP)
    { 
        if (base.SetDamage(dmgHP) == false)
        {
            return false;
        }

        if (mAbility.IsDead())
        {
            IsRecoveryState = false;
        }
        else
        {
            IsRecoveryState = false;
            IsRecoveryState = true;
        }

        return true;
    }

    /// <summary>
    /// 배틀 종료 이벤트
    /// </summary>
    public override void OnBattleEnd()
    {      
        if (IsDead() == false)
        {
            mWeaponController?.weaponNormal?.CeaseFire();
            IsRecoveryState = false;

            // 액션 강제 종료
            if (mActionController != null)
                mActionController.SetForceAction(ActionCode.Idle);
        }

        base.OnBattleEnd();
    }


    /// <summary>
    /// 체력회복 호출
    /// </summary>
    private void HPRecoveryInvoke()
    {
        // 비활성 상태에서 중단
        if (IsActive() == false || IsDead())
        {
            IsRecoveryState = false;
            return;
        }

        // 1초마다 13% 씩 증가
        int curHP = GetAbility().CurHP;
        int maxHP = GetAbility().MaxHP;
        if (maxHP == curHP)
        {
            return;
        }

        int recoveryHP = Mathf.FloorToInt(maxHP * mHPRecoveryRate);
      
        // 힐 적용은 봇이나 메인플레이어만 가능
        if (IsMainPlayer() || IsBot())
        {   
            Heal(Mathf.FloorToInt(recoveryHP));
        }

        Debug.Log($"BattlePlayer.HPRecoveryInvoke() : [{recoveryHP}]만큼 체력회복을 하였습니다!");
    }

    /// <summary>
    /// 메인 플레이어 여부
    /// </summary>
    /// <returns></returns>
    public override bool IsMainPlayer() { return mIsMainPlayer; }

    /// <summary>
    /// 자신이 룸 호스트 플레이어 액터인지를 리턴 
    /// </summary>
    /// <returns></returns>
    public bool IsHostPlayer() => mIsHostPlayer;

    public override void RemoveCondition(ActorConditionType type)
    {
        base.RemoveCondition(type);
    }
}