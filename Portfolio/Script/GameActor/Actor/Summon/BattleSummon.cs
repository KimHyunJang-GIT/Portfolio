using UnityEngine;

using Portfolio.Extension;

/// <summary>
/// 배틀 소환수 액터 클래스
/// </summary>
public class BattleSummon : BattleActor
{
    public override ActorType ActorType => ActorType.Summon;
    public override ActorAbility GetAbility() => mAbility;

    public SummonAbility GetAbilityEx() => mAbility;
    protected SummonAbility mAbility;

    // 스폰 상태 시간
    protected float mSpawnTime = 0f;
    // 소환사 액터 참조
    protected GameActor mOwnerActor = null;

    /// <summary>
    /// 액터 객체 초기화 	
    /// 필요한 컴포넌트를 생성(초기화) 한다
    /// </summary>
    protected override void onInit()
    {
        base.onInit();

        // 네이비 에이전트 정보 설정
        if (mNavMeshAgent != null)
        {
            mNavMeshAgent.avoidancePriority -= 5;
        }

        mSpawnTime = Time.time + 1.5f;
    }

    /// <summary>
    /// 게임 장면에 진입시 호출된다.
    /// 필요한 컴포넌트를 생성(초기화) 한다
    /// </summary>
    /// <param name="spawnEvent"></param>
    /// <returns></returns>
    public override bool OnSceneEnter()
    {
        mAbility = new SummonAbility();
        mAbility.Init();

        base.OnSceneEnter();

        return true;
    }


    /// <summary>
    /// 자신이 메인 플레이어 액터인지를 리턴 
    /// </summary>
    /// <returns></returns>
    public override bool IsMainPlayer()
    {
        if (mOwnerActor != null)
        {
            return (mOwnerActor.IsMainPlayer() || mOwnerActor.IsBot());
        }

        return false;
    }

    /// <summary>
    /// 소환사 액터 설정
    /// </summary>
    /// <param name="actor"></param>
    public void SetOwnerActor(GameActor actor)
    {
        mOwnerActor = actor;
    }

    /// <summary>
    /// 소환자의 이름 가져오는 함수
    /// </summary>
    /// <returns></returns>
    public GameActor GetOwner()
    {
        return mOwnerActor;
    }
}