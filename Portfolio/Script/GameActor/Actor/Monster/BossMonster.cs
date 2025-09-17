using UnityEngine;

using Portfolio.Extension;

/// <summary>
/// 보스급 몬스터 액터 클래스
/// </summary>
public class BossMonster : BattleMonster
{
    public override MonsterType MonsterType => MonsterType.NormalBoss;

    /// <summary>
    /// 게임 장면에 진입시 호출된다
    /// </summary>
    /// <param name="spawnEvent"></param>
    /// <returns></returns>
    public override bool OnSceneEnter()
    {
        //// 액터 컨트롤러 초기화
        //mAIController = gameObject.GetOrAddComponent<BossAIController>();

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
        {
            mActionController.SetCullingMode(AnimatorCullingMode.AlwaysAnimate);
        }
    }
}
