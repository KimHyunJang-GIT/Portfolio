using System.Collections;
using System.Collections.Generic;

using UnityEngine;

using Portfolio.Datas;
using Portfolio.Extension;
using Portfolio.Management;

/// <summary>
/// 상태효과 베이스 클래스
/// </summary>
public partial class ActorAffect
{
    private static uint InstanceID = 0;
    
    public uint ID { get; private set; } = 0;               // 인스턴스 ID
    public bool IsCasting { get; private set; } = false;    // 현재 시전상태인지를 판단
    public int Level { get; private set; } = 0;             // 어펙트 레벨

    protected int mAtkActorID = 0;   

    public BattleActor Actor => mActor;
    protected BattleActor mActor = null;
    protected ActorSkill mSkill = null;

    public AffectData AffectData => mAffectData;
    protected AffectData mAffectData;

    protected ActorAbility mAbility = null;
    protected Transform mTransform = null;
    protected Vector3 mCenterPos;

    protected ActionController mActionController = null;
    protected AffectController mAffectController = null;

    protected AffectOption mAffectOption;
    protected Coroutine mTimeOutRoutine = null;  

    /// <summary>
    /// 상태효과 생성자
    /// </summary>
    /// <param name="actor"></param>
    public ActorAffect(BattleActor actor, ActorSkill skill)
    {
        ID = ++InstanceID;

        mActor = actor;
        mSkill = skill;
        if (mActor != null)
        {
            mAbility = mActor.GetAbility();
            mTransform = mActor.GetTransform();
            mActionController = mActor.GetActionController();
            mAffectController = mActor.GetAffectController();
        }
    }

    /// <summary>
    /// 상태이상 시전
    /// </summary>
    /// <param name="atkActor"></param>
    /// <param name="affectData"></param>
    /// <param name="castData"></param>
    /// <returns></returns>
    public virtual bool Init(GameActor atkActor, AffectData affectData, AffCastData castData)
    {
        // 액터가 비활성 상태이면 캐스팅 실패처리
        if (mActor == null || !mActor.IsActive())
        {
            return false;
        }

        mAtkActorID = 0;
        if (atkActor != null)
        {
            mAtkActorID = atkActor.ID;
        }

        Level = castData.level;
        mAffectData = affectData;
        mCenterPos = castData.centerPos;

        // 상태효과 리스트 등록
        if (mAffectController != null)
        {
            mAffectController.Add(this);
        }

        // 상태효과 시전
        return StartCasting();
    }

    /// <summary>
    /// 상태이상 시전
    /// </summary>
    /// <returns></returns>
    public virtual bool StartCasting()
    {
        // 기존 시전 호출 중단
        if (IsCasting)
        {   
            StopCastingRoutine();
        }

        var atkActor = GetAtkActor();

        // 상태해제 타임아웃 콜백 설정
        float duration = mAffectData.GetDurationLv(1);
        if (duration > Mathf.Epsilon)
        {
            mTimeOutRoutine = Invoke(CastingTimeOutRoutine, duration);
        }

        // 시전상태로 전환
        IsCasting = true;

        // 시전 이펙트 생성
        PlayCastingEffect();
        // 시전 사운드 출력
        PlayCastingSound();
        return true;
    }

    /// <summary>
    /// 상태이상 중첩 효과 시전
    /// </summary>
    /// <param name="addStatValue"></param>
    /// <returns></returns>
    public virtual bool OverlapCasting()
    {
        // 시전 이펙트 생성
        PlayCastingEffect();
        // 시전 사운드 출력
        PlayCastingSound();
        return true;
    }

    /// <summary>
    /// 상태이상 해제
    /// </summary>
    /// <returns></returns>
    public virtual bool StopCasting()
    {
        bool retValue = false;

        if (IsCasting)
        {
            retValue = true;
            IsCasting = false;

            // 이펙트 제거
            StopAllEffects();
        }

        // 상태해제 타임아웃 콜백 초기화
        if (mTimeOutRoutine != null)
        {
            CancelInvoke(mTimeOutRoutine);
            mTimeOutRoutine = null;
        }

        if (mAffectController != null)
            mAffectController.Remove(this);

        return retValue;
    }

    /// <summary>
    /// 상태이상 시전 이펙트 출력
    /// </summary>
    protected void PlayCastingEffect()
    {
        StopAllEffects();
    }

    /// <summary>
    /// 상태이상 시전 사운드 출력
    /// </summary>
    protected void PlayCastingSound() {}

    /// <summary>
    /// 상태이상 시전중인 모든 이펙트 제거
    /// </summary>
    protected virtual void StopAllEffects() {}

    /// <summary>
    /// 상태이상 해제 시간에 호출됨
    /// </summary>
    protected virtual void CastingTimeOutRoutine()
    {
        if (mTimeOutRoutine != null)
        {
            mTimeOutRoutine = null;
            // 상태이상 해제
            StopCasting();
        }
    }

    /// <summary>
    /// 시전 호출
    /// </summary>
    protected virtual void ProcCastingRoutine()  {}

    /// <summary>
    /// 시전 호출 중단
    /// </summary>
    protected virtual void StopCastingRoutine() {}

    /// <summary>
    /// 액터 데미지 이벤트
    /// </summary>
    /// <param name="damageData"></param>
    public virtual void OnDamageEvent(int damage) {}

    /// <summary>
    /// 액터 공격 이벤트
    /// </summary>
    /// <param name="damageData"></param>
    public virtual void OnAttackEvent(bool isAttack) {}

    /// <summary>
    /// 상태 효과 데이터
    /// </summary>
    /// <returns></returns>
    public AffectData GetAffectData() => mAffectData;

    /// <summary>
    /// 상태효과 옵션 데이터
    /// </summary>
    /// <returns></returns>
    public AffectOption GetAffectOption() => mAffectOption;

    /// <summary>
    /// 상태효과 타입
    /// </summary>
    /// <returns></returns>
    public StatType GetAffectType() => mAffectOption.affectName;


    public int GetAttackPower()
    {
        if (mSkill == null || mSkill.GetWeapon() == null)
            return 1;
        return 100;
    }

    /// <summary>
    /// 상태효과 버프타입
    /// </summary>
    /// <returns></returns>
    public BuffType GetBuffType() => mAffectOption.buffType;

    /// <summary>
    /// 상태효과 시전 대상 액터
    /// </summary>
    /// <returns></returns>
    protected BattleActor GetAtkActor()
    {
        if (mAtkActorID == 0)
        {
            return null;
        }

        GameActor atkActor = ActorManager.Instance.GetActor(mAtkActorID);
        if (atkActor == null)
        {
            mAtkActorID = 0;
            return null;
        }
        return atkActor as BattleActor;
    }
}