using GameCore.Utils;
using System.Collections;
using UnityEngine;

namespace GameLogic.SceneManagement
{
    using Datas;
    using GameLogic.Define;
    using GameLogic.Management;
    using GameLogic.Message;
    using Types;

    /// <summary>
    /// 게임 시작 씬 처리 클래스 (인트로 또는 초기화 담당)
    /// </summary>
    public class StartScene : GameScene
    {
        public StartScene(GameSceneType type) : base(type)
        {
        }

        /// <summary>
        /// 씬 진입 시 처리
        /// </summary>
        public override IEnumerator EnterScene(SceneData stageData)
        {
            yield return base.EnterScene(stageData);
        }

        /// <summary>
        /// 씬 종료 시 처리
        /// </summary>
        public override IEnumerator ExitScene()
        {
            yield return base.ExitScene();
        }

        /// <summary>
        /// 씬 로딩 완료 후 처리 (Splash → Login 또는 Lobby)
        /// </summary>
        protected override IEnumerator LoadSceneComplete()
        {
            float loadedTime = Time.time + 2f;
            //UIFullLoading.Show();

            yield return base.LoadSceneComplete();

            // 게임 캐시 초기화
            CachingManager.Instance.Initialize();

            FadeLoginScene();
        }

        /// <summary>
        /// 로그인 씬으로 자연스럽게 전환
        /// </summary>
        private void FadeLoginScene()
        {
            if (!UIFade.IsPalying())
            {
                UIFade.FadeOut(FadeState.ALPHA, () =>
                {
                    ChangeLoginScene();
                }, 0.1f);
            }
            else
            {
                ChangeLoginScene();
            }
        }

        /// <summary>
        /// 로그인 이후 로비 씬으로 전환
        /// </summary>
        private void ChangeLoginScene()
        {
            GameSceneManager.Instance.ChangeScene(GameSceneType.LoginScene);
        }
    }
}
