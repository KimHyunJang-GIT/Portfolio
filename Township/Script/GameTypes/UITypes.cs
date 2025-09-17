using UnityEngine;

/// <summary>
/// UI 타입 선언
/// </summary>
namespace GameLogic.Types
{
    public enum SortingLayerType
    {
        Attachment = 0,   // 맨뒤 – 배경 및 어태치 오브젝트 (비주얼 데코용)
        Interface = 1,    // 미들 – 일반 UI (상점, 메뉴, HUD)
        Popup = 2,        // 포어그라운드 – 게임 상태 팝업, 로딩 화면
        Overlay = 3       // 최상단 – 시스템 메시지, 페이드 인/아웃
    }
}


