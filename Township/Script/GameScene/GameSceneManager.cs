using GameCore.Pattern;
using GameCore.Utils;

using System;
using System.Text;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Profiling;

namespace GameLogic.SceneManagement
{
    using Datas;
    using Types;
    using Define;
    using Extension;
    using Management;

    /// <summary>
    /// 게임 장면 관리 메니저
    /// </summary>
    public sealed partial class GameSceneManager : MonoSingleton<GameSceneManager>
    {
        private Queue<ISceneMessage> mMessageQue = new Queue<ISceneMessage>();
        private Dictionary<GameSceneType, GameScene> mSceneMap = new Dictionary<GameSceneType, GameScene>();

        public bool mIsNonePreload { get; private set; }
        private StringBuilder mLogString = new StringBuilder();

        Stack<string> mStackPreload = new Stack<string>();

        private bool mIsPause = false;     // 앱이 백그라운드로 내려갔는지
        private bool mIsUserQuit = false;  // 유저가 정상적으로 종료한 것인지 저장

        /// <summary>
        /// 플레이 중인 장면인스턴스
        /// </summary>
        public GameScene CurrentScene { get; private set; } = null;

        /// <summary>
        /// 플레이 중인 장면타입
        /// </summary>
        /// <returns></returns>
        public GameSceneType GetCurSceneType()
        {
            return CurrentScene != null ? CurrentScene.SceneType : GameSceneType.None;
        }

        private void Awake()
        {
            // 내부 싱글톤 오브젝트 방지
            if (gameObject.name.Equals("_" + GetType().ToString()))
            {
                gameObject.SetActive(false);
                return;
            }

            DLogger.Log("GameSceneManager 초기화 시작");

            InitializeManager();

            // 씬 등록
            AddScene(new StartScene(GameSceneType.StartScene));
            AddScene(new LoginScene(GameSceneType.LoginScene));
            AddScene(new LobbyScene(GameSceneType.LobbyScene));

            // 시작 씬으로 전환
            ChangeScene(GameSceneType.StartScene);
        }

        private void InitializeManager()
        {
            Instance.Initialize();
            
            // 시스템 매니저 초기화 
            SystemManager.Instance.Initialize();
            // Resources 매니저 초기화 
            ResourcesManager.Instance.Initialize();
            // 테이블 매니져 초기화
            TableManager.Instance.Initialize();
            // UI 매니저 초기화
            UIManager.Instance.Initialize();
            // 카메라 매니져 초기화
            CameraManager.Instance.Initialize();
            // Input 매니져 초기화
            InputManager.Instance.Initialize();
            // GridPlacementManager 매니져 초기화
            GridPlacementManager.Instance.Initialize();
        }

        public void Initialize() { }

        private void Update()
        {
            if (CurrentScene != null && CurrentScene.IsLoading == false)
            {
                // 대기 메시지 처리
                while (mMessageQue.Count > 0)
                {
                    OnMessage(mMessageQue.Dequeue());
                }

                // 씬 상태 갱신
                CurrentScene.Update();
            }
        }

        /// <summary>
        /// 게임 장면 추가
        /// </summary>
        /// <param name="scene"></param>
        /// <returns></returns>
        private void AddScene(GameScene scene)
        {
            if (mSceneMap.ContainsKey(scene.SceneType))
            {
                DLogger.Log($"[{scene.SceneType}] 씬이 이미 등록되어 있음.");
                return;
            }

            mSceneMap.Add(scene.SceneType, scene);
        }

        /// <summary>
        /// 게임 장면 변경
        /// </summary>
        /// <param name="sceneType"></param>
        /// <param name="force"></param>
        public void ChangeScene(GameSceneType sceneType, SceneData stageData = null, bool force = false)
        {
            if (!mSceneMap.ContainsKey(sceneType))
            {
                DLogger.Log($"[{sceneType}] 등록되지 않은 씬입니다.");
                return;
            }

            if (sceneType == GetCurSceneType() && force == false)
            {
                DLogger.Log($"[{sceneType}] 현재 씬과 동일하여 무시합니다.");
                return;
            }

            StartCoroutine(ChangeSceneCorutine(sceneType, stageData));
        }

        private IEnumerator ChangeSceneCorutine(GameSceneType sceneType, SceneData stageData)
        {
            if (CurrentScene != null)
            {
                yield return CurrentScene.ExitScene();
            }

            CurrentScene = mSceneMap[sceneType];
            yield return CurrentScene.EnterScene(stageData);
        }

        /// <summary>
        /// 다음 프레임에 장면 전환 요청
        /// </summary>
        /// <param name="scene"></param>
        public void PostChangeScene(GameSceneType scene)
        {
            PostMessage(new ChangeStage { sceneType = scene });
        }

        /// <summary>
        /// 로비 장면으로 진입
        /// </summary>
        public void ChangeLobbyScene()
        {
            // TODO: 서버 응답에 따라 로비 씬명 변경 필요
            SceneData stageData = new SceneData();
            stageData.sceneName = "Lobby_Scene";
            ChangeScene(GameSceneType.LobbyScene, stageData);
        }

        /// <summary>
        /// 특정씬으로 이동하기위해 호출한다. 현재 스테이지씬이면 별도의 처리가 필요하다.
        /// </summary>
        public void ChangeTargetScene(GameSceneType targetScene, SceneData sceneData = null, Action callback = null)
        {
            UIFade.FadeOut(FadeState.ALPHA, () =>
            {
                callback?.Invoke();
                ChangeScene(targetScene, sceneData);
            });
        }

        public void Logout()
        {
            StartCoroutine(LogoutCoroutine());
        }

        public static void QuitGame()
        {
            if (IsInstance())
            {
                Instance.mIsUserQuit = true;
            }

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public static bool IsPlaying()
        {
            return !(IsInstance() && Instance.mIsUserQuit);
        }

        public IEnumerator LogoutCoroutine()
        {
            yield return new WaitForSeconds(0.5f);
        }

        private void OnApplicationPause(bool pause)
        {
            mIsPause = pause;

            if (pause && CurrentScene != null)
            {
                CurrentScene.PauseGame();
            }
        }

        public void BeginSample(string name)
        {
            string onOff = mIsNonePreload == true ? "Off" : "On";
            mLogString.Append($"TEST_PRELOAD({onOff}) - {name}");

#if TEST_PRELOAD_PROFILER
            if (mStackPreload.Count == 0)
            {
                mLogString.Replace("/", "_");
                mLogString.Replace(":", "-");

                Profiler.logFile = mLogString.ToString();
                Profiler.enableBinaryLog = true;
                Profiler.enabled = true;
            }
            Profiler.BeginSample(mLogString.ToString());
#endif
            mStackPreload.Push(mLogString.ToString());

            DLogger.TLog($"{mLogString.ToString()} : memory:{(float)Profiler.GetTotalAllocatedMemoryLong() / 1024f / 1024f}mb : time:{Time.realtimeSinceStartup}");

            mLogString.Clear();
        }

        public void EndSample()
        {
            mLogString.Append(mStackPreload.Pop());

#if TEST_PRELOAD_PROFILER
            Profiler.logFile = mLogString.ToString();
            Profiler.enableBinaryLog = Profiler.enabled = true;

            Profiler.EndSample();
            if (mStackPreload.Count == 0)
            {
                Profiler.enableBinaryLog = Profiler.enabled = false;
            }
#endif
            DLogger.TLog($"{mLogString.ToString()} : End : memory:{(float)Profiler.GetTotalAllocatedMemoryLong() / 1024f / 1024f}mb time:{Time.realtimeSinceStartup}");
            mLogString.Clear();
        }
    }
}
