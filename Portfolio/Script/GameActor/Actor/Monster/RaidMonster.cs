using UnityEngine;

using Portfolio.Define;

using Portfolio.Utils;
using Portfolio.Extension;

// 레이드 보스 몬스터 액터 클래스
public class RaidMonster : BattleMonster
{
    public override MonsterType MonsterType => MonsterType.RaidBoss;

    /// <summary>
    /// 게임 장면에 진입시 호출된다
    /// </summary>
    /// <param name="spawnEvent"></param>
    /// <returns></returns>
    public override bool OnSceneEnter()
    {
        return base.OnSceneEnter();
    }

    /// <summary>
    /// 액터 객체 초기화
    /// 필요한 컴포넌트를 생성(초기화) 한다
    /// </summary>  
    protected override void onInit()
    {
        base.onInit();

        // 보스급 몬스터는 등장 연출때문에 AlwaysAnimate로 설정
        if (mActionController != null)
            mActionController.SetCullingMode(AnimatorCullingMode.AlwaysAnimate);
    }

    /// <summary>
    /// 액터 사망 처리
    /// </summary>
    /// <param name="deadEvent"></param>
    public override bool SetDead(GameActor atkActor, bool sync)
    {
        if (base.SetDead(atkActor, sync))
        {
            // 액터 사망 HP 동기화
            if (IsInvoking("SyncRaidMonster"))
                CancelInvoke("SyncRaidMonster");

            return true;
        }

        return false;
    }
}
