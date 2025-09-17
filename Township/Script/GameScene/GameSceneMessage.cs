using UnityEngine;

using GameCore.Pattern;
using GameCore.Utils;

namespace GameLogic.SceneManagement
{
    using Extension;

    /// <summary>
    /// 게임 장면 메세지 수신처리
    /// </summary>
    public sealed partial class GameSceneManager : MonoSingleton<GameSceneManager>
    {
        /// <summary>
        /// 게임 메세지를 다음 프레임에서 수신
        /// </summary>
        /// <param name="msg"></param>
        public void PostMessage(ISceneMessage msg)
        {
            if (msg != null)
            {
                mMessageQue.Enqueue(msg);
            }
        }

        /// <summary>
        /// 게임 메세지를 즉시 수신
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        public bool SendMessage(ISceneMessage msg)
        {
            if (msg == null)
            {
                DLogger.Log($"[{msg.ToString()}] 게임 메세지 수신 에러!");
                return false;
            }
            return OnMessage(msg);
        }

        /// <summary>
        /// 게임 메세지 핸들링
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        public bool OnMessage(ISceneMessage msg)
        {
            if (CurrentScene.OnMessage(msg))
            {
                return true;
            }
            return false;
        }
    }
}