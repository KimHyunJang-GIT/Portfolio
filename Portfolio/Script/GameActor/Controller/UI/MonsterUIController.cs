using UnityEngine;


/// <summary>
/// 몬스터 UI 컨트롤러
/// </summary>
public class MonsterUIController : BaseUIController
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="actor"></param>
    /// <param name="listener"></param>
    public override void Init(GameActor actor)
    {
        base.Init(actor);
        CreateActorInfoBar();
    }

    /// <summary>
    /// 데미지 이벤트
    /// </summary>
    /// <param name="damageData"></param>
    public override void OnDamage()
    {        
        base.OnDamage();
    }

    /// <summary>
    /// 사망 처리
    /// </summary>
    public override void OnDead()
    {
        base.OnDead();
    }
}