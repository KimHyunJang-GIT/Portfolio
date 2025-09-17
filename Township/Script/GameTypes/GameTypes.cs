using UnityEngine;

/// <summary>
/// 게임 타입 선언
/// </summary>
namespace GameLogic.Types
{
    /// <summary>
    /// 게임 장면 타입
    /// </summary>
    public enum GameSceneType 
    {
        None = 0,

        StartScene,         // 기동 장면
        LoginScene,         // 로그인 화면
        LobbyScene,         // 로비 장면
    }
}
