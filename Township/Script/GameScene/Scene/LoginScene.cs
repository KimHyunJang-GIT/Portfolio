//#define USED_GAME_TESTER

using GameCore.Utils;
using System;
using System.Collections;
using UnityEngine;

namespace GameLogic.SceneManagement
{
    using Datas;
    using Define;
    using Extension;
    using GameLogic.Message;
    using Management;    
    using Types;

    /// <summary>
    /// 로그인 장면
    /// </summary>
    public class LoginScene : GameScene
    {
        public LoginScene(GameSceneType type) : base(type)
        {

        }

        /// <summary>
        /// 장면 상태 진입 함수
        /// </summary>
        /// <param name="stageData"></param>
        /// <returns></returns>
        public override IEnumerator EnterScene(SceneData stageData)
        {
            yield return base.EnterScene(stageData);
        }

        /// <summary>
        /// 장면 상태 해제 함수
        /// </summary>
        /// <returns></returns>
        public override IEnumerator ExitScene()
        {
            UIManager.Instance.RemoveUISubTopLayer();
            yield return base.ExitScene();
        }

        /// <summary>
        /// 장면 데이터 로딩
        /// </summary>
        protected override IEnumerator LoadSceneBegin()
        {
            yield return base.LoadSceneBegin();            

            if (null == StageData)
            {
                DLogger.Error("로비 스테이지 데이터를 찾을 수 없습니다!");
                yield break;
            }

            // 장면파일 로딩
            yield return LoadScene(StageData.sceneName);

            /*
             * 씬파일 로드 후처리 코드를 여기에 추가
             */
            yield return null;
        }

        /// <summary>
        /// 장면 데이터 로드 완료 후 호출
        /// </summary>
        /// <returns></returns>
        protected override IEnumerator LoadSceneComplete()
        {
            // 페이드 아웃 되었으면 페이드 인 처리
            if (UIFade.IsEqualPalyingType(Fade.Out))
            {
                UIFade.FadeIn();
            }

            yield return base.LoadSceneComplete();

            ShowLogin();
        }

        public static void ShowLogin()
        {
            //SoundManager.Instance.PlaySound(SoundManager.mLoginBgm);

            UIManager.Instance.OpenModalWindow<UIFullLogin>("UI/Login", SortingLayerType.Interface);
        }

        /// <summary>
        /// 게임 메세지 수신
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        public override bool OnMessage(ISceneMessage msg)
        {
            return base.OnMessage(msg);
        }
    }
}