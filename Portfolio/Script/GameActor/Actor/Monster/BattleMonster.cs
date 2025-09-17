using UnityEngine;

using Portfolio.Define;

using Portfolio.Utils;
using Portfolio.Extension;

/// <summary>
/// 몬스터 액터 클래스
/// </summary>
public abstract class BattleMonster : BattleActor
{
    public abstract MonsterType MonsterType { get; }

    public override ActorType ActorType => ActorType.Monster;
    public override ActorAbility GetAbility() => mAbility;
    public MonsterAbility GetAbilityEx() => mAbility;
    protected MonsterAbility mAbility = null;

    /// <summary>
    /// 게임 장면에 진입시 호출된다
    /// </summary>
    /// <param name="spawnEvent"></param>
    /// <returns></returns>
    public override bool OnSceneEnter()
    {
        // 회피 이동 컨트롤러 적용
        if (mMoveController == null)
            mMoveController = gameObject.GetOrAddComponent<RVOMovement>();
        // 액터 컨트롤러 초기화
        if (mPathController == null)
            mPathController = gameObject.GetOrAddComponent<PathController>();

        base.OnSceneEnter();

        mAbility = new MonsterAbility();
        mAbility.Init();
        // NPC | 프랍 > 플레이어 > 보스 몬스터 > 일반몹
        {
            if (mNavMeshAgent != null)
                mNavMeshAgent.avoidancePriority -= 4;
        }

        return true;
    }

    /// <summary>
    /// 게임 장면 진입 이후 호출되는 초기화 함수
    /// </summary>
    protected override void onInit()
    {
        base.onInit();
    }

    /// <summary>
    /// 액터 사망 처리
    /// </summary>
    /// <param name="deadEvent"></param>
    public override bool SetDead(GameActor atkActor, bool sync)
    {
        if (base.SetDead(atkActor, sync) == false)
        {
            return false;
        }

        return true;
    }

    /// <summary>
    /// 패스 네이비 이동 상태
    /// </summary>
    /// <returns></returns>
    public override bool IsPathNavMove() { return true; }
}