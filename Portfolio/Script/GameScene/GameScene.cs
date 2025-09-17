using Portfolio.Enumerate;
using Portfolio.Extension;
using Portfolio.Management;
using Portfolio.Pattern;
using System;
using System.Collections;
using UnityEditor.Overlays;
using UnityEditor.VersionControl;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
// Game state abstract class
public class GameScene : FsmState
{
    public bool IsLoading { get; protected set; }
    public bool IsGameOver { get; protected set; }           
    public GameSceneType SceneType { get; set; }

    public SceneEvent mEvents = new SceneEvent();

    public GameScene(GameSceneType type) : base()
    {
        SceneType = type;

        IsLoading = false;
        IsGameOver = false;
    }
    public virtual IEnumerator EnterScene()
    {
        base.OnEnter();

        IsLoading = true;
        IsGameOver = false;

        yield return LoadSceneBegin();
        yield return LoadSceneComplete();

        yield return Preload();
    }

    /// <summary>
    /// 장면 데이터 로딩
    /// </summary>
    /// <returns></returns>
    protected virtual IEnumerator LoadSceneBegin()
    {
        yield return null;
    }

    /// <summary>
    /// 장면 데이터 로딩완료
    /// </summary>
    /// <returns></returns>
    protected virtual IEnumerator LoadSceneComplete()
    {
        yield return null;

        IsLoading = false;
    }

    protected IEnumerator LoadScene(string sceneName, LoadSceneMode mode = LoadSceneMode.Single/*, bool allowSceneActivation = true, bool isSceneRootActive = true*/)
    {
        if (!sceneName.IsLowerEquals("none"))
        {
            AsyncOperation asyncOper = SceneManager.LoadSceneAsync(sceneName, mode);
            while (!asyncOper.isDone)
            {
                yield return null;
            }
        }
        yield return null;
    }

    /// <summary>
    /// 프리 로드 처리
    /// </summary>
    protected IEnumerator Preload()
    {
        yield return null;
    }

    public virtual IEnumerator ExitScene()
    {
        OnExit();
        // 에셋 캐쉬 정리
        yield return UnloadUnusedAssets();
    }

    public override bool OnExit()
    {
        mEvents.RemoveAllListeners();
        return base.OnExit();
    }

    public IEnumerator UnloadUnusedAssets()
    {
        yield return ResourcesManager.Instance.UnloadUnusedAssets();
    }

    public void AddEvent<T>() where T : UnityEventBase, new()
    {
        mEvents.AddEvent<T>();
    }

    public T GetEvent<T>() where T : UnityEventBase
    {
        return mEvents.GetEvent<T>();
    }
}