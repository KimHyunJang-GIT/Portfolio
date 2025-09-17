using Portfolio.Enumerate;
using Portfolio.Management;
using Portfolio.Pattern;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Overlays;
using UnityEngine;

// 게임 상태 관리 메니저
public sealed partial class GameSceneManager : MonoSingleton<GameSceneManager>
{
	Dictionary<GameSceneType, GameScene> mSceneDic = null;

    private GameConfig mConfigData = null; //게임 설정 데이터
    public GameConfig Config { get { return mConfigData; } }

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
        if (CurrentScene != null)
            return CurrentScene.SceneType;

        return GameSceneType.None;
    }
    private void Awake()
	{
        mSceneDic = new Dictionary<GameSceneType, GameScene>();

        InitializeManager();

        // 장면 클래스 등록
        AddScene(new GameScene(GameSceneType.SplashScene));

        ChangeScene(GameSceneType.SplashScene);

    }

    private void InitializeManager()
    {
        ResourcesManager.Instance.Initialize();
        UIManager.Instance.Initialize();
    }


    private void Update()
	{        
		if (CurrentScene != null && CurrentScene.IsLoading == false)
		{
            CurrentScene.Update();
		}
	}

	// 게임 상태 추가
	bool AddScene(GameScene scene)
	{
		if (mSceneDic.ContainsKey(scene.SceneType)) 
		{
			Debug.LogFormat("GameSceneManager.AddScene() : [{0}] Stage already exist.", scene.SceneType);
			return false;
		}

        mSceneDic.Add(scene.SceneType, scene);
        return true;
	}

    /// <summary>
    /// 게임 장면 변경
    /// </summary>
    /// <param name="sceneType"></param>
    /// <param name="force"></param>
    public void ChangeScene(GameSceneType sceneType, bool force = false)
    {
        if (!mSceneDic.ContainsKey(sceneType))
        {
            Debug.Log($"[{sceneType}] 동록되지 않은 장면타입이 입력됨");
            return;
        }
        if (sceneType == GetCurSceneType() && force == false)
        {
            Debug.Log($"[{sceneType}] 현재 장면과 동일한 장면타입이 입력됨");
            return;
        }
        // 게임 상태 전환 코루틴 구동
        StartCoroutine(AsyncChangeScene(sceneType));
    }

    // 게임 상태 전환 코루틴
    IEnumerator AsyncChangeScene(GameSceneType sceneType)
	{
        if (CurrentScene != null)
        {
            yield return CurrentScene.ExitScene();
        }

        CurrentScene = mSceneDic[sceneType];
        yield return CurrentScene.EnterScene();
    }
}
