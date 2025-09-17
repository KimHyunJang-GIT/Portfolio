//#define INPUT_NONTARGET

using System.Collections.Generic;
using UnityEngine;
using Portfolio.Utils;
using Portfolio.Define;
using Portfolio.Extension;


public interface IUIActorController
{
    void Init(GameActor actor);
    void OnAffectCasting();
    void OnSceneLeaveActor();
    void SetInputState();

    void OnPlayerChange(bool isMainPlayer);
    void OnDamage();
    void OnHeal(int heal);
    void OnHp(bool Immediately);
    void OnDead();
    void OnResurrect();
    void OnSkillStateEvent(UltimateSkill skill);
    void OnRefreshEvent();
    void OnDropItemGain();

}

/// <summary>
/// 액터 UI 컨트롤러
/// </summary>
public class UIController : ActorController
{
    private BaseUIController mController = null;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="actor"></param>
    public override void Init(GameActor actor)
    {
        base.Init(actor);

        // 액터타입에 맞는 컨토를러 생성
        mController = CreateUIActorController();

        // 컨트롤러 초기화
        mController.Init(actor);

        // 액터 이벤트 등록
        SetActorEvent();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    private BaseUIController CreateUIActorController()
    {
        if (mActor.ActorType == ActorType.Player)
        {            
            return new PlayerUIController();
        }
        else if (mActor.ActorType == ActorType.Monster)
        {
            BattleMonster monster = mActor as BattleMonster;
            switch (monster.MonsterType)
            {
                case MonsterType.NormalMonster:
                case MonsterType.EliteMonster:
                    return new MonsterUIController();
                default:
                    return new BossUIController();
            }
        }
        else if (mActor.ActorType == ActorType.Npc)
        {
            return new NpcUIContoller();
        }
        else
        {
            // TODO : 코드 리뉴얼 주석 처리
            // 임시로 몬스터 컨트롤러로 설정
            return new MonsterUIController();
            //return new BattleProbUIController();
        }
    }

    /// <summary>
    /// 액터 이벤트 핸들링
    /// </summary>
    private void SetActorEvent()
    {
        mActor.GetEvent<HealEvent>()?.AddListener(OnHeal);
        mActor.GetEvent<PlayerChangeEvent>()?.AddListener(OnPlayerChange);
    }

    /// <summary>
    /// 장면에서 제거 될때 호출되는 이벤트
    /// </summary>
    protected override void OnSceneLeaveActor()
    {
        mController.OnSceneLeaveActor();
        base.OnSceneLeaveActor();
    }


    /// <summary>
    /// 장면 일시 정지상태 이벤트
    /// </summary>
    /// <param name="type"></param>
    public void SetInputState()
    {
        if (mController != null)
        {
            mController.SetInputState();
        }
    }

    /// <summary>
    /// 액터 사망 이벤트
    /// </summary>
    /// <param name="deadData"></param>
    void OnDeadEvent()
    {
        mController.OnDead();
    }


    /// <summary>
    /// 액터 부활 이벤트
    /// </summary>
    /// <param name="resurrectData"></param>
    void OnResurrect()
    {
        mController.OnResurrect();
    }

    /// <summary>
    /// 액터 상태효과 이벤트
    /// status : 해당 상태이상 인스턴스 IsCasting() 함수로 시전 / 해제 비교
    /// </summary>
    /// <param name="affectData"></param>
	void OnAffectCasting()
    {
        mController.OnAffectCasting();
    }

    /// <summary>
    /// 메인 플레이어 교체 이벤트
    /// </summary>
    /// <param name="isMainPlayer"></param>
    private void OnPlayerChange(bool isMainPlayer)
    {
        mController.OnPlayerChange(isMainPlayer);
    }

    /// <summary>
    /// hp 힐 호출 이벤트
    /// </summary>
    /// <param name="heal"></param>
    private void OnHeal(int heal)
    {
        mController.OnHeal(heal);
    }

    /// <summary>
    /// 피격 호출 이벤트
    /// </summary>
    /// <param name="damageData"></param>
    private void OnDamage()
    {
        mController.OnDamage();
    }

    /// <summary>
    /// 피격 호출 이벤트
    /// </summary>
    /// <param name="damageData"></param>
    private void OnDropItemGain()
    {
        mController.OnDropItemGain();
    }

    /// <summary>
    /// HP 갱신 이벤트
    /// </summary>
    /// <param name="Immediately">연출 없이 즉시 갱신 할것인지 값</param>
    public void OnHP(bool Immediately = false)
    {
        mController.OnHp(Immediately);
    }

    /// <summary>
    /// 액티브 스킬 상태 변경 이벤트
    /// </summary>
    /// <param name="skill"></param>
    private bool OnActiveSkillStateInfoEvent(object[] args)
    {
        if (args.IsInOfRange(0) && args[0] is EventData_ActiveSkill activeSkillEvent)
        {
            mController.OnActiveSkillStateEvent(activeSkillEvent);
        }
        
        return false;
    }

    /// <summary>
    /// 덤블링 스킬 상태 변경 이벤트
    /// </summary>
    /// <param name="skill"></param>
    private bool OnTumblingSkillStateInfoEvent(object[] args)
    {
        if (args.IsInOfRange(0) && args[0] is EventData_TumblingSkill tumblingSkillEvent)
        {
            mController.OnTumblingSkillStateEvent(tumblingSkillEvent);
        }

        return false;
    }


    /// <summary>
    /// 덤블링 스킬 상태 변경 이벤트
    /// </summary>
    /// <param name="skill"></param>
    private bool OnMagazinStateInfoEvent(object[] args)
    {
        return false;
    }
}



/// <summary>
/// 기본 UI 컨트롤러
/// </summary>
public class BaseUIController
{
    protected GameActor mActor = null;
    protected ActorAbility mActorAbility = null;

    protected Transform mHitNode = null;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="actor"></param>
    /// <param name="listener"></param>
    public virtual void Init(GameActor actor)
    {
        mActor = actor;
        mActorAbility = actor.GetAbility();

        mHitNode = mActor.GetActorNode(ActorNodeType.Head);
        if (mHitNode == null)
        {
            mHitNode = mActor.GetTransform();
        }        
    }

    /// <summary>
    /// 닉네임 HUD
    /// </summary>
    /// <param name="value"></param>
    protected void CreateNickNameHUD(string value)
    {
        Transform actorHeadNode = mActor.GetActorNode(ActorNodeType.Head);

        if (actorHeadNode == null)
        {
            DLogger.Error("UIController.CreateNickNameHUD() : Head dummy node is null!");
            actorHeadNode = mActor.GetTransform();
        }

        // TODO: 코드 리뉴얼 주석 처리
        //UIHudManager.Instance.CreateNickNameHUD(mActor, actorHeadNode, value);
    }

    /// <summary>
    /// HP BAR HUD 추가 
    /// </summary>
    protected void CreateActorInfoBar()
    {
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="type"></param>
    public void SetInputState()
    {
    }

    /// <summary>
    /// Status 아이콘 출력
    /// </summary>
    /// <param name="status"></param>
    public void OnAffectCasting()
    {
    }

    /// <summary>
    /// 장면에서 제거될때 호출되는 이벤트
    /// </summary>
    public virtual void OnSceneLeaveActor()
    {
        if (!mActor.IsDead())
        {
        }
    }

    /// <summary>
    /// 캐릭터 변경 처리
    /// </summary>
    /// <param name="isMainPlayer"></param>
    public virtual void OnPlayerChange(bool isMainPlayer)
    {
        if (isMainPlayer)
        {
            // TODO: 코드 리뉴얼 주석 처리
            //WidgetCommandHelper.InGame.OnCmdChangePlayer(mActor);

            ConnectInputEvent(true);
        }
    }

    /// <summary>
    /// 데미지 처리
    /// </summary>
    /// <param name="damageData"></param>
    public virtual void OnDamage() { }

    /// <summary>
    /// HP 회복
    /// </summary>
    /// <param name="heal"></param>
    public virtual void OnHeal(int heal) { }


    /// <summary>
    /// 아이템 수집 
    /// </summary>
    /// <param name="heal"></param>
    public virtual void OnDropItemGain() 
    {
    }

    /// <summary>
    /// HP 동기화
    /// </summary>
    public virtual void OnHp(bool Immediately)
    {
    }

    /// <summary>
    /// 사망 처리
    /// </summary>
    public virtual void OnDead() 
    {
    }

    /// <summary>
    /// 부활 처리
    /// </summary>
    /// <param name="data"></param>
    public virtual void OnResurrect()
    {
    }

    /// <summary>
    /// 액티브 스킬 변경 처리
    /// </summary>
    /// <param name="activeSkillEvent"></param>
    public void OnActiveSkillStateEvent(EventData_ActiveSkill activeSkillEvent)
    {
    }

    /// <summary>
    /// 덤블링 스킬 변경 처리
    /// </summary>
    /// <param name="TumblingSkillEvent"></param>
    public void OnTumblingSkillStateEvent(EventData_TumblingSkill TumblingSkillEvent)
    {
    }

    /// <summary>
    /// 덤블링 스킬 변경 처리
    /// </summary>
    /// <param name="magazineInfo"></param>
    public void OnMagazineSkillStateEvent()
    {
    }

    public void OnRespawnInfo(int state)
    {
    }

    /// <summary>
    /// 정보 갱신 처리
    /// </summary>
    /// <param name="skill"></param>
    public void OnRefreshEvent()
    {
        if (mActor.IsMainPlayer() == true)
        {
            // TODO: 코드 리뉴얼 주석 처리
            //WidgetCommandHelper.InGame.OnCmdRefesh();
        }
        OnHp(false);
    }


    /// <summary>
    /// 인풋 연결/해제
    /// </summary>
    /// <param name="connect"></param>
    private void ConnectInputEvent(bool connect)
    {
    }   
}