using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Portfolio.Utils;
using Portfolio.Define;


public class DotDamageController : ActorController
{
    private float mAffectStartTime = 1.5f;  // 첫번째 도트 경과시간
    private float mAffectDelayTime = 5.0f;  // 두번째 도트 경과시간
    private List<int> mAffectDamages = new List<int>() { 1000, 2000 };    // 도트데미지

    /// <summary>
    /// 컨트롤러 초기화
    /// </summary>
    /// <param name="actor"></param>
    public override void Init(GameActor actor)
    {
        base.Init(actor);

        // 배틀종료 이벤트
        mActor.GetEvent<BattleEndEvent>()?.AddListener(OnBattleEnd);
    }

    /// <summary>
    /// 배틀종료 이벤트
    /// </summary>
    private void OnBattleEnd()
    {
        // 상태해제
        CastClear();
    }

    /// <summary>
    /// 액터 세이프존 트리거 이벤트
    /// </summary>
    /// <param name="isEnter"></param>
    private void OnSafeZoneTrigger(bool isEnter)
    {
        // 액터 상태 체크
        if (mActor.IsActive() == false)
        {
            return;
        }

        // 진입시 캐스팅 해제
        if (isEnter)
        {
            CastClear();
        }
        // 이탈시 캐스팅 처리
        else
        {
            Casting();
        }
    }

    /// <summary>
    /// 상태캐스팅
    /// </summary>
    /// <param name="modeData"></param>
    public void Casting()
    {
        // 이미 캐스팅 상태인지 체크
        if (IsCasting())
        {
            return;
        }

        // 도트 데미지 프로세스
        InvokeRepeating("DotInvok", mAffectStartTime, 1f);
    }

    /// <summary>
    /// 상태해제
    /// </summary>
    public void CastClear()
    {
        if (IsCasting())
        {
            CancelInvoke("DotInvok");
        }
    }
    
    /// <summary>
    /// 도트 데미지 프로세스
    /// </summary>
    private void DotInvok()
    {
        var battleActor = mActor as BattleActor;

        // 액터 상태가 무효하면 캔슬처리
        if (battleActor == null || 
            battleActor.IsActive() == false)
        {
            CastClear();
            return;
        }

        // 도트는 봇이나 메인플레이어로만 제한
        if (battleActor.IsBot() == false &&
            battleActor.IsMainPlayer() == false)
        {
            CastClear();
            return;
        }

        int damage = mAffectDamages[0];        
        // 첫번째 도트시간이 만료되었으면 데미지 다음스텝으로 전환
        if (mAffectDelayTime <= 0f)
        {
            damage = mAffectDamages[1];
        }

        // 도트 데미지 처리
        battleActor.SetDamage(10);

        mAffectDelayTime -= 1f;
        DLogger.TLog($"DotDamageController.DotInvok() : [{battleActor.UUID}] 캐릭터에 [{damage}] 도트 데미지 적용!");     
    }

    /// <summary>
    /// 도트 Invoke 상태 체크
    /// </summary>
    /// <returns></returns>
    public bool IsCasting() => IsInvoking("DotInvok");
}
