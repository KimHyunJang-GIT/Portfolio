using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

using Portfolio.Extension;
using Portfolio.Datas;
using Portfolio.Management;

/// <summary>
/// 전투장면 액터 기본 클래스
/// </summary>
public abstract partial class BattleActor : GameActor
{
    // 소환수 액터 usn
    public ulong SummonUID { get; private set; } = 0UL;

    protected Dictionary<Type, ActorController> mControllers = new Dictionary<Type, ActorController>();


    /// <summary>
    /// 게임 장면에 진입시 호출된다
    /// </summary>
    /// <param name="spawnEvent"></param>
    /// <returns></returns>
    public override bool OnSceneEnter()
    {
        base.OnSceneEnter();

        // 네이비 에이전트 정보 설정
        if (gameObject.GetComponent<NavMeshObstacle>() == null)
        {
            mNavMeshAgent = gameObject.GetOrAddComponent<NavMeshAgent>();
            mNavMeshAgent.SetDefaultAgent(this);
        }

        // 액터 이벤트 등록
        AddEvent<HealEvent>();
        AddEvent<KillActorEvent>();
        AddEvent<CollectEvent>();
        AddEvent<RenderStateEvent>();
        AddEvent<BattleStartedEvent>();

        // 장면 이벤트 등록
        if (GetBrodCast<PlayStateBrodCast>() != null)
            GetBrodCast<PlayStateBrodCast>().AddListener(OnBrodCastPlayState);
        if (GetBrodCast<ActorDeadBrodCast>() != null)
            GetBrodCast<ActorDeadBrodCast>().AddListener(OnBrodCastActorDead);

        // 액터 컨트롤러 등록         
        mActionController = gameObject.GetOrAddComponent<ActionController>();
        mAffectController = gameObject.GetOrAddComponent<AffectController>();
        mWeaponController = gameObject.GetOrAddComponent<WeaponController>();

        return true;
    }

    /// <summary>
    /// 게임 장면에서 떠날때 호출된다
    /// </summary>
    /// <param name="delayTime"></param>
    public override void OnSceneLeave(float delayTime)
    {
        // 장면 중계 이벤트 해제
        if (GetBrodCast<PlayStateBrodCast>() != null)
            GetBrodCast<PlayStateBrodCast>().RemoveListener(OnBrodCastPlayState);

        if (GetBrodCast<ActorDeadBrodCast>() != null)
            GetBrodCast<ActorDeadBrodCast>().RemoveListener(OnBrodCastActorDead);

        base.OnSceneLeave(delayTime);
    }

    /// <summary>
    /// 게임 장면 진입 이후 호출되는 초기화 함수
    /// </summary>
    protected override void onInit()
    {
    }


    public void Damage(int dmgHP)
    {
        GetAbility().CurHP -= dmgHP;
        GetUIController()?.OnHP();
    }


    /// <summary>
    /// 액터 HP 설정
    /// </summary>
    /// <param name="hp"> 양수,음수 구분 </param>
    public void Heal(int hp)
    {
        if (IsDead())
        {
            return;
        }

        // HP 업데이트
        GetAbility().CurHP += hp;
        GetUIController()?.OnHP();

        // hp 힐 이벤트 전송
        if (hp > 0)
        {
            GetEvent<HealEvent>()?.Invoke(hp);
        }
    }


    /// <summary>
    /// 현재 체력을 최대치로 복원
    /// </summary>
    public virtual void RestoreStats()
    {
        GetAbility().CurHP = GetAbility().MaxHP;
        GetAbility().SkillGauge = 0f;
        GetUIController()?.OnHP(true);
    }


    /// <summary>
    /// 액터 데미지 처리
    /// </summary>
    /// <param name="hitData"></param>
    public virtual bool SetDamage(int dmgHP)
    {
        if (IsDead())
        {
            return false;
        }

        // 데미지로 체력을 감소
        if (dmgHP > 0)
        {
            Damage(dmgHP);

            // 피격음 출력
        }

        return true;
    }

    /// <summary>
    /// 액터사망 처리
    /// </summary>
    /// <param name="deadEvent"></param>
    public virtual bool SetDead(GameActor atkActor, bool sync)
    {
        // 이미 사망인 상태인지 체크
        if (mIsDead)
        {
            return false;
        }

        mIsDead = true;
        GetAbility().CurHP = 0;

        // 길찾기 컴포넌트 비활성화
        if (mNavMeshAgent != null)
        {
            mNavMeshAgent.enabled = false;
        }

        // 장면 그래프에 사망 이벤트 중계
        ActorManager.BrodCastEvent<ActorDeadBrodCast>(this);
        return true;
    }

    /// <summary>
    /// 액터부활 처리
    /// </summary>
    /// <param name="resurrectEvent"></param>
    public virtual void SetResurrect()
    {
        mIsDead = false;

        // 상태해제
        if (mAffectController != null)
            mAffectController.ClearAppliedAffects();   

        // 사망시 부활 처리
        if (IsDead())
        {
            // 현재 체력을 최대치로 설정
            RestoreStats();

            // 부활 액션 재생
            if (mActionController != null)
            {
                mActionController.PlayResurrectAction();
            }
            // NavMeshAgent 활성
            if (mNavMeshAgent != null)
            {
                mNavMeshAgent.enabled = true;
            }            
        }
        else
        {
            // 사망 상태가 아니면 체력만 최대치로 설정
            RestoreStats();
        }
    }

    /// <summary>
    /// 배틀 종료 이벤트
    /// </summary>
    public virtual void OnBattleEnd()
    {
        // 액터 이벤트 호출
        GetEvent<BattleEndEvent>()?.Invoke();
    }


    /// <summary>
    /// 장면 일시 정지상태 이벤트
    /// </summary>
    /// <param name="actor"></param>
    /// <param name="type"></param>
    /// <param name="param"></param>
    /// <param name="delay"></param>
    private void OnBrodCastPlayState(GameActor actor, float delay)
    {
    }

    /// <summary>
    /// 장면에서 다른 액터객체가 죽었을때 중계되는 이벤트
    /// </summary>
    /// <param name="killActor"></param>
    protected void OnBrodCastActorDead(GameActor killActor)
    {
        // 다른액터 사망 이벤트 전송
        GetEvent<KillActorEvent>()?.Invoke(killActor);
    }

    /// <summary>
    /// 상태효과 시전 처리
    /// </summary>
    /// <param name="attacker"></param>
    /// <param name="affectTID"></param>
    /// <param name="affectData"></param>
    public void SetAffectCasting(ActorSkill skill, GameActor attacker, int[] affectTID)
    {
        if (null != affectTID && null != mAffectController)
        {
            for (int i = 0; i < affectTID.Length; ++i)
            {
                if (affectTID[i] > 0)
                    mAffectController.SetAffect(skill, new AffCastData(affectTID[i]), attacker);
            }
        }
    }
}