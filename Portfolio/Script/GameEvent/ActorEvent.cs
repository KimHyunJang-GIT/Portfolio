using UnityEngine;
using UnityEngine.Events;


#region 액터 중계 이벤트 파라메터 선언   

/// <summary>
/// 액터 사망 중계 이벤트
/// </summary>
public class ActorDeadBrodCast : UnityEvent<GameActor> { }
/// <summary>
/// 액터 플레이 상태 중계 이벤트 (일시정지예외액터, 상태타입, 상태파라메터)
/// </summary>
public class PlayStateBrodCast : UnityEvent<GameActor, float> { }
/// <summary>
///  플레이어 변경 중계 이벤트
/// </summary>
public class PlayerChangeBrodCast : UnityEvent<GameActor> { }
/// <summary>
/// 액터 보임/숨김 상태 중계 이벤트 (액터타입, 상태값)
/// </summary>
public class VisibleStateBrodCast : UnityEvent<GameActor, ActorType, bool> { }

#endregion

#region 액터 이벤트 파라메터 선언

/// <summary>
///  이벤트 클래스
/// </summary>
public class BattleStartedEvent : UnityEvent { }       // 게임 시작 메세지
public class HealEvent : UnityEvent<int> { }
public class PlayerChangeEvent : UnityEvent<bool> { }
public class RenderStateEvent : UnityEvent<GameActor> { }
public class SceneLeaveEvent : UnityEvent { }
public class KillActorEvent : UnityEvent<GameActor> { }  // 다른 액터가 사망
public class CollectEvent : UnityEvent<int> { }  // 아이템 수집 이벤트    

public class BattleEndEvent : UnityEvent { }    // 배틀종료이벤트

#endregion

public class ActorEvent : GameEventBase
{

}
