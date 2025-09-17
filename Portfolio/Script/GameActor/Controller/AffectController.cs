using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Portfolio.Extension;
using Portfolio.Datas;

/// <summary>
/// 액터 오브젝트 상태효과 컨트롤러 컴포넌트
/// </summary>
public partial class AffectController : ActorController
{  
    // 액터에 적용된 상태효과 리스트
    private List<ActorAffect> mAppliedAffects = new List<ActorAffect>();

    /// <summary>
    /// 상태효과 컨트롤러 초기화 
    /// </summary>
    /// <param name="actor"></param>
	public override void Init(GameActor actor)
	{
		base.Init(actor);
    }

    /// <summary>
    /// 장면에서 제거 될때 호출되는 이벤트
    /// </summary>
    protected override void OnSceneLeaveActor()
    {
        base.OnSceneLeaveActor();
    }

    /// <summary>
    /// 시전된 상태효과 리스트에 등록
    /// </summary>
    /// <param name="affect"></param>
    public void Add(ActorAffect affect)
	{
        if (mAppliedAffects != null &&
            mAppliedAffects.Contains(affect) == false)
        {
            mAppliedAffects.Add(affect);
        }
	}

    /// <summary>
    /// 시전된 상태효과 리스트에서 해제
    /// </summary>
    /// <param name="affect"></param>
    public void Remove(ActorAffect affect)
	{
		if (mAppliedAffects != null &&
			mAppliedAffects.Contains(affect))
		{
			mAppliedAffects.Remove(affect);
        }
    }

    /// <summary>
    /// 액터 데미지 이벤트
    /// </summary>
    /// <param name="damageData"></param>
    private void OnDamageEvent(int damage)
    {        
        if (mAppliedAffects.IsAny())
        {
            foreach (var affect in mAppliedAffects)
            {
                if (affect != null)
                    affect.OnDamageEvent(damage);
            }
        }
    }

    /// <summary>
    /// 액터 공격 이벤트
    /// </summary>
    /// <param name="damageData"></param>
    private bool OnAttackEvent(object[] args)
    {
        bool isAttack = (bool)args[1];
        if (mAppliedAffects.IsAny())
        {
            foreach (var affect in mAppliedAffects)
            {
                if (affect != null)
                    affect.OnAttackEvent(isAttack);
            }
        }
        return false;
    }

    /// <summary>
    /// 액터 사망 이벤트
    /// </summary>
    /// <param name="deadData"></param>
    private void OnDeadEvent()
    {
        // 액티브형 상태이상 모두 해제
        if (mAppliedAffects != null)
        {
            mAppliedAffects.AllClear();
        }
    }

    /// <summary>
    /// 액터 부활 이벤트
    /// </summary>
    public void OnResurrectData()
    {
        // 무적 설정
        SetAffect(null, new AffCastData(0), mActor);
    }

    /// <summary>
    /// <param name="atkActor"></param>
    /// <returns></returns>
    public bool SetAffect(ActorSkill skill, AffCastData data, GameActor atkActor)
    {
        return true;
    }

    /// <summary>
    /// 적용된 모든 상태효과 해제
    /// </summary>
    public void ClearAppliedAffects()
    {
        if (mAppliedAffects != null)
        {
            mAppliedAffects.AllClear();
        }

        StopAllCoroutines();
    }

    /// <summary>
    /// 상태효과 적용가능 체크
    /// </summary>
    /// <param name="atkActor"></param>
    /// <returns></returns>
    private bool IsAffectApplicable(GameActor atkActor)
	{
        return true;
	}

    /// <summary>
    /// 적용된 상태효과 체크
    /// </summary>
    /// <param name="affectType"></param>
    /// <param name="isCast"></param>
    /// <returns></returns>
    public bool HasAppliedAffect(StatType affectType) => mAppliedAffects.Exists(x => x.GetAffectType() == affectType);

    /// <summary>
    /// 상태효과 타입으로 적용된 상태효과 받아오기
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    public ActorAffect GetAppliedAffect(StatType affectType) => mAppliedAffects.Find(x => x.GetAffectType() == affectType);

    /// <summary>
    /// 상태효과 인덱스로 적용된 상태효과 받아오기
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    public ActorAffect GetAppliedAffect(int index) => mAppliedAffects.Find(x => x.GetAffectData().index == index);


    #region  상태효과 시전 로직

    /// <summary>
    /// 상태효과 영역시전
    /// </summary>
    /// <param name="atkActor"></param>
    /// <returns></returns>
    public bool AffectRangeCasting(ActorSkill skill, AffCastData data, GameActor atkActor)
    {
        return true;
    }

    #endregion

}