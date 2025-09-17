using Portfolio.Define;


/// <summary>
/// 보스 몬스터 UI 컨트롤러
/// </summary>
public class BossUIController : BaseUIController
{
    public override void Init(GameActor actor)
    {
        base.Init(actor);

        if (actor is RaidMonster)
        {
            InitRaidBossMonster();
        }
        else
        {
            InitBossMonster();
        }
    }

    /// <summary>
    /// 보스 몬스터 초기화
    /// </summary>
    private void InitBossMonster()
    {
    }

    /// <summary>
    /// 레이드 보스 몬스터 초기화
    /// </summary>
    private void InitRaidBossMonster()
    {
    }

    /// <summary>
    /// HP 갱신 이벤트
    /// </summary>
    public override void OnHp(bool InitHp)
    {
    }

    /// <summary>
    /// 데미지 이벤트
    /// </summary>
    /// <param name="damageData"></param>
    public override void OnDamage()
    {
        BattleMonster monster = mActor as BattleMonster;

        base.OnDamage();
    }

    /// <summary>
    /// 힐 이벤트
    /// </summary>
    /// <param name="heal"></param>
    public override void OnHeal(int heal)
    {
    }

    /// <summary>
    /// 사망 이벤트
    /// </summary>
    public override void OnDead()
    {
        base.OnDead();
    }
}