using GameCore.Utils;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace GameLogic.SceneManagement
{
    using Datas;
    using Types;
    using Extension;
    using Management;

    /// <summary>
    /// 로비 씬 처리 클래스
    /// </summary>
    public class LobbyScene : GameScene
    {
        public LobbyScene(GameSceneType type) : base(type)
        {
        }

        /// <summary>
        /// 로비 씬 진입 시 처리
        /// </summary>
        public override IEnumerator EnterScene(SceneData stageData)
        {
            yield return base.EnterScene(stageData);
        }

        /// <summary>
        /// 로비 씬 종료 시 처리
        /// </summary>
        public override IEnumerator ExitScene()
        {
            yield return base.ExitScene();
        }

        /// <summary>
        /// 씬 로딩 시작 처리
        /// </summary>
        protected override IEnumerator LoadSceneBegin()
        {
            yield return base.LoadSceneBegin();

            if (StageData == null)
            {
                DLogger.Error("로비 씬 진입 시 StageData가 존재하지 않습니다!");
                yield break;
            }

            // 실제 씬 로드
            yield return LoadScene(StageData.sceneName);
        }

        /// <summary>
        /// 씬 로딩 완료 시 처리
        /// </summary>
        protected override IEnumerator LoadSceneComplete()
        {
            yield return base.LoadSceneComplete();
            yield return base.LoadSceneBegin();

            // 이전 UI 삭제
            UIManager.Instance.RemoveUISubTopLayer();
            yield return LobbyUIShow();

            // 메모리 정리
            StartCoroutine(UnloadUnusedAssets());

            yield return null;
        }

        /// <summary>
        /// 로비 UI 표시 처리
        /// </summary>
        private IEnumerator LobbyUIShow()
        {
            // 로비 BGM 재생
            //SoundManager.Instance.PlaySound(SoundManager.mLobbyBgm);

            LobbyEnterShowUI();
            CreatePlancement();
            UIFade.FadeIn(0.7f);
            yield return new WaitForSeconds(0.7f);
            CameraManager.Instance.SetUpdateable(true);

            yield return null;
        }

        private void CreatePlancement()
        {
            var list = CachingManager.Instance.GetPlaceableData();

            foreach (PlaceableData data in list)
            {
                if(data is WorkPlaceData workData)
                    Farm.CreateFarm(workData);
            }
        }

        /// <summary>
        /// 로비 최초 진입 시 표시할 UI 초기화 처리
        /// </summary>
        private void LobbyEnterShowUI()
        {
            UIManager.Instance.OpenModalWindow<UIFullMenu>("UI/Menu", SortingLayerType.Interface);

        }

        /// <summary>
        /// 메시지 수신 처리
        /// </summary>
        public override bool OnMessage(ISceneMessage msg)
        {
            return base.OnMessage(msg);
        }
    }
}
