
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

using Portfolio.Management;
public enum ActorType
{
    Player = 1,         // 캐릭터
    Summon,             // 소환수
    Monster,            // 몬스터
    Npc,                // NPC
    Prop,               // 프랍
    DropItem,           // 드랍아이템
};

// 몬스터 타입
public enum MonsterType
{
    NormalMonster = 1,      // 일반
    EliteMonster,           // 정예
    NormalBoss,             // 일반보스
    EliteBoss,              // 정예보스
    RaidBoss,               // 레이드보스
}

/// <summary>
/// 게임 액터 클래스
/// </summary>
public abstract partial class GameActor : MonoBehaviour
{
    public abstract ActorType ActorType { get; }         // 액터 타입
    public abstract ActorAbility GetAbility();
    protected abstract void onInit();


    public int ID { get; protected set; } = 0;                          // 액터 인스턴스 ID                      
    public ulong UUID { get; protected set; } = 0UL;                    // 유저식별아이디
    public int Level { get; protected set; } = 1;                       // 레벨
    public int Team { get; protected set; } = 1;                        // 액터 팀정보
    public string NickName { get; protected set; } = string.Empty;      // 닉네임
    public float Radius { get; protected set; } = 0.05f;                // 액터 반경


    public ActorNodes DummyNodes { get; private set; } = new ActorNodes();  // 액터 노드 관리자            


    public ActorConditions Conditions => mConditions;
    ActorConditions mConditions = new ActorConditions();

    // 사망상태 체크
    protected bool mIsDead = false;

    // 액터 컨트롤러 컴포넌트 변수
    protected Transform mTransform = null;
    protected NavMeshAgent mNavMeshAgent = null;
    protected AnimEventController mAnimEventController = null;
    protected SkillController mSkillController = null;
    protected MoveController mMoveController = null;
    protected ActionController mActionController = null;
    protected AffectController mAffectController = null;
    protected UIController mUIController = null;
    protected PathController mPathController = null;
    protected WeaponController mWeaponController = null;

    // 액터 이벤트 리스너
    private ActorEvent mEvents = new ActorEvent();

    /// <summary>
    /// Awake 호출 함수
    /// </summary>
    protected virtual void Awake()
    {
        ID = gameObject.GetInstanceID();

        mTransform = transform;
        DummyNodes.Init(transform, false);
    }

    protected virtual void Update()
    {
    }

    public virtual void Clear()
    {
        Conditions.Clear();
        mEvents.RemoveAllListeners();
    }

    public virtual bool OnSceneEnter()
    {
        return true;
    }

    /// <summary>
    /// 액터 객체 초기화
    /// 필요한 컴포넌트를 생성(초기화) 한다
    /// </summary>  
    public void Init()
    {
        mIsDead = false;

        mActionController?.Init(this);
        mAffectController?.Init(this);
        mMoveController?.Init(this);
        mPathController?.Init(this);
        mSkillController?.Init(this);
        mUIController?.Init(this);
        mWeaponController?.Init(this);

        onInit();
    }

    /// <summary>
    /// 게임 장면에 진입시 호출된다
    /// </summary>
    /// <param name="spawnEvent"></param>
    /// <returns></returns>
    public virtual bool OnSceneEnter(bool isMainPlayer)
    {
        // 장면 관리자에 등록
        AddSceneManager(isMainPlayer);

        if (mUIController == null)
            mUIController = gameObject.GetComponent<UIController>();

        return true;
    }

    /// <summary>
    /// 장면에서 소멸 되기전 호출되는 이벤트
    /// </summary>
    /// <param name="delayTime"></param>
    public virtual void OnSceneLeave(float delayTime)
    {
        mEvents.RemoveAllListeners();
        ActorManager.Instance.Remove(this, delayTime);
    }


    /// <summary>
    /// 장면 관리자에 등록
    /// </summary>
    /// <param name="isMainPlayer"></param>
    private void AddSceneManager(bool isMainPlayer)
    {
        ActorManager.Instance.AddActor(this);

        // 메인 액터 등록
        if (isMainPlayer)
        {
            ActorManager.Instance.MainPlayer = this;
        }
    }

    /// <summary>
    /// 장면 그래프에 중계 이벤트 등록 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public T GetBrodCast<T>() where T : UnityEventBase
    {
        return ActorManager.Instance.GetBrodCast<T>();
    }


    /// <summary>
    /// 액터 위치 리턴
    /// </summary>
    /// <returns></returns>
    public Vector3 GetPosition()
    {
        if (mTransform == null)
            mTransform = transform;

        return mTransform.position;
    }

    /// <summary>
    /// 지정한 좌표로 워프 이동
    /// </summary>
    /// <param name="pos"></param>
    public void SetPosition(Vector3 pos)
    {
        bool navAgentActive = false;
        if (mNavMeshAgent != null)
        {
            navAgentActive = mNavMeshAgent.enabled;
            mNavMeshAgent.enabled = false;
        }
        mTransform.position = pos;
        if (mNavMeshAgent != null)
            mNavMeshAgent.enabled = navAgentActive;
    }

    /// <summary>
    /// 액터 회전 리턴
    /// </summary>
    /// <returns></returns>
    public Quaternion GetRotate()
    {
        if (mTransform == null)
            mTransform = transform;

        return mTransform.rotation;
    }

    /// <summary>
    /// 지정한 방향으로 회전
    /// </summary>
    /// <param name="rotation"></param>
    public void SetRotate(Quaternion rotation)
    {
        if (mTransform != null)
            mTransform.rotation = rotation;
    }

    /// <summary>
    /// 지정한 방향으로 회전
    /// </summary>
    /// <param name="rotation"></param>
    public void SetRotate(Vector3 eulerAngles)
    {
        if (mTransform != null)
            mTransform.rotation = Quaternion.Euler(eulerAngles);
    }

    /// <summary>
    /// 액터 방향 벡터 리턴
    /// </summary>
    /// <returns></returns>
    public Vector3 GetForward()
    {
        if (mTransform == null)
            mTransform = transform;

        return mTransform.forward;
    }

    /// <summary>
    /// 액터 오브젝트 스케일 설정
    /// </summary>
    /// <param name="scale"></param>
    public void SetScale(float scale)
    {
        if (scale < float.Epsilon)
        {
            Debug.Log($"GameActor.SetScale() : {scale} 스케일 밸류 허용수치 오류!");
            return;
        }
        if (mTransform != null)
        {
            mTransform.localScale = Vector3.one * scale;
        }
    }

    /// <summary>
    /// 액터객체 활성처리
    /// </summary>
    /// <param name="value"></param>
    public void SetActive(bool value)
    {
        if (gameObject != null &&
            gameObject.activeSelf != value)
        {
            gameObject.SetActive(value);
        }
    }

    /// <summary>
    /// 패스 파인트 방향을 넘겨준다
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
    public Vector3 FindPathDir(Vector3 position)
    {
        if (mPathController != null)
        {
            return mPathController.FindPathDir(position);
        }
        return GetDistVec(position).normalized;
    }


    /// <summary>
    /// 기본 어그로(타겟팅) 우선순위 (선순 0 - 후순 100)
    /// </summary>
    /// <returns></returns>
    public virtual int GetAggroPriority() { return 50; }

    /// <summary>
    /// 액터 인스턴스 소멸 체크
    /// </summary>
    /// <returns></returns>
    public bool IsDestroy() => (gameObject == null || !gameObject.activeSelf);

    /// <summary>
    /// 액터 오브젝트 활성 체크
    /// </summary>
    /// <returns></returns>
    public bool IsActive() => (IsDestroy() || IsDead()) ? false : true;

    /// <summary>
    /// 액터 사망 상태 체크
    /// </summary>
    /// <returns></returns>
    public bool IsDead()
    {
        if (mIsDead)
        {
            return true;
        }
        return (GetAbility() != null && GetAbility().IsDead());
    }

    public bool IsDontAttack()
    {
        if (IsActive() == false)
        {
            return true;
        }
        return Conditions.HasCondition(ActorConditionType.DontAttack);
    }

    /// <summary>
    /// 봇 여부
    /// </summary>
    /// <returns></returns>
    public bool IsBot() => UUID == 0L;

    /// <summary>
    /// 행동불능 상태이상 효과 적용상태 확인
    /// </summary>
    /// <returns></returns>
    public bool IsCC()
    {
        if (!IsActive())
        {
            return true;
        }
        if (Conditions.HasCondition(ActorConditionType.CC))
        {
            return true;
        }
        return false;
    }

    public bool IsDontMove()
    {
        if (IsActive() == false)
        {
            return true;
        }
        if (Conditions.HasCondition(ActorConditionType.CC)
            || Conditions.HasCondition(ActorConditionType.DontMove))
        {
            return true;
        }
        return false;
    }

    /// <summary>
    /// 상태이상 효과 적용상태 확인
    /// </summary>
    /// <param name="affectType"></param>
    /// <returns></returns>
    public bool HasCastingAffect(StatType affectType)
    {
        if (mAffectController == null)
        {
            return false;
        }
        return mAffectController.HasAppliedAffect(affectType);
    }

    /// <summary>
    /// 자신이 메인 플레이어 액터인지를 리턴 
    /// </summary>
    /// <returns></returns>
    public virtual bool IsMainPlayer() => false;

    /// <summary>
    /// 패스 네이비 이동 상태
    /// </summary>
    /// <returns></returns>
    public virtual bool IsPathNavMove() { return false; }

    /// <summary>
    /// 더미 노드 찾기
    /// </summary>
    /// <param name="nodeType"></param>
    /// <returns></returns>
    public Transform GetActorNode(ActorNodeType nodeType) => DummyNodes.GetNode(nodeType);
   
    /// <summary>
    /// 액터 컨트롤러 컴포넌트 참조 함수
    /// (액터 상속 클래스별 생성 조건이 달라서 널 참조 체크 바람)
    /// </summary>
    /// <returns></returns>
    public MoveController GetMoveController() => mMoveController;
    public ActionController GetActionController() => mActionController;
    public AnimEventController GetAnimEventController() => mAnimEventController;
    public PathController GetPathController() => mPathController;
    public AffectController GetAffectController() => mAffectController;
    public SkillController GetSkillController() => mSkillController;
    public NavMeshAgent GetNavAgent() => mNavMeshAgent;
    public Transform GetTransform() => mTransform;
    public UIController GetUIController() => mUIController;
    public WeaponController GetWeaponController() => mWeaponController;


    public virtual void AddCondition(ActorConditionType type)
    {
        Conditions.AddCondition(type);
    }


    public virtual void RemoveCondition(ActorConditionType type)
    {
        Conditions.RemoveCondition(type);
    }

    public void AddEvent<T>() where T : UnityEventBase, new ()
    {
        mEvents.AddEvent<T>();
    }

    public T GetEvent<T>() where T : UnityEventBase
    {
        return mEvents.GetEvent<T>();
    }
};