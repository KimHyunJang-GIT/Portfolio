using GameCore.Pattern;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameLogic.SceneManagement
{
    using Datas;
    using Types;
    using Extension;
    using Management;

    /// <summary>
    /// 게임 씬의 상태를 관리하는 베이스 클래스
    /// </summary>
    public class GameScene : FsmState
    {
        public bool IsLoading { get; protected set; }           // 씬 로딩 중 여부
        public bool IsGameOver { get; protected set; }          // 게임 종료 상태 여부

        public SceneData StageData { get; protected set; }      // 현재 씬에 대한 데이터
        public GameObject SceneRoot { get; private set; }       // 씬 루트 오브젝트
        public GameSceneType SceneType { get; set; }            // 현재 씬 타입

        /// <summary>
        /// 씬 생성자
        /// </summary>
        public GameScene(GameSceneType type) : base()
        {
            SceneType = type;
            IsLoading = false;
            IsGameOver = false;
            SceneRoot = null;
            StageData = null;
        }

        /// <summary>
        /// 씬 진입 시 처리
        /// </summary>
        public virtual IEnumerator EnterScene(SceneData stageData)
        {
            if (stageData != null)
            {
                GameSceneManager.Instance.BeginSample($"EnterScene - {stageData.sceneName}");
            }

            base.OnEnter();

            IsLoading = true;
            IsGameOver = false;

            SceneRoot = null;
            StageData = stageData;

            yield return LoadSceneBegin();
            yield return LoadSceneComplete();

            if (stageData != null)
            {
                GameSceneManager.Instance.EndSample();
            }
        }

        /// <summary>
        /// 씬 종료 시 처리
        /// </summary>
        public virtual IEnumerator ExitScene()
        {
            StageData = null;
            SceneRoot = null;

            OnExit();

            // 메모리 최적화를 위한 리소스 언로드
            yield return UnloadUnusedAssets();
        }

        public override bool OnExit()
        {
            return base.OnExit();
        }

        /// <summary>
        /// 씬 로딩 시작 처리 (오버라이드용)
        /// </summary>
        protected virtual IEnumerator LoadSceneBegin()
        {
            yield return null;
        }

        /// <summary>
        /// 씬 로딩 완료 처리 (오버라이드용)
        /// </summary>
        protected virtual IEnumerator LoadSceneComplete()
        {
            yield return null;
            IsLoading = false;
        }

        /// <summary>
        /// 게임 재시작 처리 (오버라이드용)
        /// </summary>
        public virtual void RetryGame() { }

        /// <summary>
        /// 게임 종료 처리 (오버라이드용)
        /// </summary>
        public virtual void ExitGame() { }

        /// <summary>
        /// 게임 일시정지 처리 (오버라이드용)
        /// </summary>
        public virtual void PauseGame() { }

        /// <summary>
        /// 사용되지 않는 리소스를 언로드
        /// </summary>
        public IEnumerator UnloadUnusedAssets()
        {
            yield return ResourcesManager.Instance.UnloadUnusedSceneAssets();
        }

        /// <summary>
        /// 메시지 수신 처리
        /// </summary>
        public virtual bool OnMessage(ISceneMessage msg) => false;

        /// <summary>
        /// 네트워크 대전 모드 여부 (기본 true)
        /// </summary>
        public virtual bool IsNetBattelMode() => true;

        #region 씬 로딩 관련

        /// <summary>
        /// 지정된 씬을 로드
        /// </summary>
        protected IEnumerator LoadScene(string sceneName, LoadSceneMode mode = LoadSceneMode.Single)
        {
            if (!sceneName.IsLowerEquals("none"))
            {
                AsyncOperation asyncOper = SceneManager.LoadSceneAsync(sceneName, mode);
                while (!asyncOper.isDone)
                {
                    yield return null;
                }

                // 아래 기능은 필요 시 주석 해제
                // asyncOper.allowSceneActivation = true;
                // Scene additiveScene = SceneManager.GetSceneByName(sceneName);
                // if (additiveScene != null && additiveScene.IsValid())
                // {
                //     SceneRoot = additiveScene.FindTagRootObject("SceneRoot");
                //     if (SceneRoot != null)
                //         SceneRoot.SetActive(true);
                // }
            }

            yield return null;
        }

        #endregion

        #region 코루틴 실행기 (GameSceneManager를 통해 실행)

        /// <summary>
        /// 코루틴 시작 (GameSceneManager를 통해 실행)
        /// </summary>
        public Coroutine StartCoroutine(IEnumerator routine)
        {
            if (!GameSceneManager.IsInstance())
                return null;

            return GameSceneManager.Instance.StartCoroutine(routine);
        }

        /// <summary>
        /// 코루틴 정지
        /// </summary>
        public void StopCoroutine(Coroutine routine)
        {
            if (GameSceneManager.IsInstance())
            {
                GameSceneManager.Instance.StopCoroutine(routine);
            }
        }

        #endregion
    }
}
