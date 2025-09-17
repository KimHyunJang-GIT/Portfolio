using GameLogic.SceneManagement;
using GameLogic.Types;
using UnityEngine;

/// <summary>
/// 게임 수식 확장 클래스
/// </summary>

namespace GameLogic.Extension
{

    /// <summary>
    /// 메시지 인터페이스: 모든 메시지는 이 인터페이스를 상속받아야 함
    /// </summary>
    public interface ISceneMessage { }

    #region 게임 전환 관련 메시지

    /// <summary>
    /// 씬 변경 요청 메시지
    /// </summary>
    public struct ChangeStage : ISceneMessage
    {
        public GameSceneType sceneType;
    }

    #endregion

    /// <summary>
    /// 메시지 전송을 위한 확장 메서드 정의
    /// </summary>
    public static class SceneMessageExtention
    {
        /// <summary>
        /// 즉시 메시지 전송 (수신자에게 바로 전달)
        /// </summary>
        /// <param name="msg">보낼 메시지</param>
        /// <returns>전송 성공 여부</returns>
        public static bool Send(this ISceneMessage msg)
        {
            if (GameSceneManager.IsInstance())
            {
                return GameSceneManager.Instance.SendMessage(msg);
            }
            return false;
        }

        /// <summary>
        /// 메시지를 지연 전송(Post 방식, 다음 프레임 또는 처리 큐에 쌓임)
        /// </summary>
        /// <param name="msg">보낼 메시지</param>
        public static void Post(this ISceneMessage msg)
        {
            if (GameSceneManager.IsInstance())
            {
                GameSceneManager.Instance.PostMessage(msg);
            }
        }
    }
}
