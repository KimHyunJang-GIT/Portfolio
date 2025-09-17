using Portfolio.Management;
using Portfolio.Pattern;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class UIManager : Singleton<UIManager>
{
    private Transform mCanvas;                                      // UI 생성 뿌리 위치
    private Dictionary<UILayerType, Transform> mLayers;             // UI 생성 레이어 위치 부모 오브젝트

    private Dictionary<UILayerType, List<UIBase>> mActives;         // 현재 활성화된 UI정보         
    private Dictionary<Type, Queue<UIBase>> mDeActives;             // 현재 비활성된 UI정보

    private Stack<IDictionary> mRestorations;                       // UI 히스토리 복구 데이터 

    private UIEvent mEvents = new UIEvent();                                       // UI에 보낼 메세지 오브젝트

    public void Initialize()
    {
        InitializeRoot();
        InitializeLayer();
        InitializeMessage();
    }

    private void InitializeRoot()
    {
        mCanvas = new GameObject("UIRoot").transform;
    }

    private void InitializeLayer()
    {
        mLayers = new Dictionary<UILayerType, Transform>();
        var values = Enum.GetValues(typeof(UILayerType));
        if(values != null)
        {
            foreach(UILayerType layer in values)
            {
                mLayers.Add(layer, new GameObject(layer.ToString()).transform);
                mLayers[layer].parent = mCanvas.transform;
            }
        }
    }

    private void InitializeMessage()
    {
        GetOrAddEvent<UICloseEvent>()?.AddListener(OnCloseUI);
    }

    public T Create<T>(UILayerType layer, bool isResourceFolder, UIDisplayDataBase uIDisplayDataBase = null) where T : UIBase
    {
        return Create(new UIInfoData(typeof(T), layer, isResourceFolder, uIDisplayDataBase)) as T;
    }

    private UIBase Create(UIInfoData infoData)
    {
        UIBase uiBase = null;

        if (infoData != null && infoData.mCreateData != null)
        {
            GameObject gameObject = null;
            Type type = infoData.mCreateData.mType;
            UILayerType layer = infoData.mCreateData.mLayer;
            bool isResourceFolder = infoData.mCreateData.mIsResourceFolder;

            if (mDeActives.ContainsKey(type) && mDeActives[type].Count > 0)
            {
                uiBase = mDeActives[type].Dequeue();
                if (uiBase != null)
                    gameObject = uiBase.gameObject;
            }
            else
            {
                Component component = null;
                string path = string.Empty;

                if (UIPrefabPath.mUIprefabPath.ContainsKey(type))
                    path = UIPrefabPath.mUIprefabPath[type];

                gameObject = ResourcesManager.Load<GameObject>(path, isResourceFolder);
                if (gameObject != null)
                {
                    component = gameObject.GetComponent(type);
                    uiBase = component as UIBase;
                }
            }

            if (!AddActives(layer, uiBase))
                GameObject.Destroy(gameObject);

            if (uiBase != null)
                uiBase.SetInfoData(infoData);
        }

        return uiBase;
    }

    protected bool AddActives(UILayerType layer, UIBase uibase)
    {
        if (uibase != null)
        {
            Transform transform = uibase.transform;
            uibase.gameObject.SetActive(true);

            transform.parent = mLayers[layer];
            transform.SetAsLastSibling();

            if (!mActives.ContainsKey(layer))
                mActives.Add(layer, new List<UIBase>());

            mActives[layer].Add(uibase);
            return true;
        }

        return false;
    }

    public void SaveHistory()
    {
        Dictionary<UILayerType, Queue<UIInfoData>> RestorationData = new Dictionary<UILayerType, Queue<UIInfoData>>();
        var keyEnumerator = mActives.Keys.GetEnumerator();
        while (keyEnumerator.MoveNext())
        { 
            var layer = keyEnumerator.Current;
            var uiBaseList = new List<UIBase>(mActives[layer]);

            if (uiBaseList != null && uiBaseList.Count > 0)
            {
                if (!RestorationData.ContainsKey(layer))
                    RestorationData.Add(layer, new Queue<UIInfoData>());

                foreach (UIBase uiBase in uiBaseList)
                {
                    RestorationData[layer].Enqueue(uiBase.GetInfoData());
                    OnCloseUI(uiBase);
                }

                mRestorations.Push(RestorationData);
            }
        }
    }

    public void ShowHistoryData()
    {
        if(mRestorations.Count > 0)
        {
            IDictionary dictionary = mRestorations.Pop();   
            if(dictionary is Dictionary<UILayerType, Queue<UIInfoData>> RestorationData)
            {
                var keyEnumerator = RestorationData.Keys.GetEnumerator();
                while (keyEnumerator.MoveNext())
                {
                    var layer = keyEnumerator.Current;
                    while(RestorationData[layer] != null && RestorationData[layer].Count > 0)
                    {
                        UIInfoData data = RestorationData[layer].Dequeue();
                        Create(data);
                    }
                }
            }
        }
    }

    public void ClearHistory()
    {
        if (mRestorations.Count > 0)
            mRestorations.Clear();
    }

    protected void OnCloseUI(UIBase uiBase)
    {
        if (uiBase == null)
            return;

        UIInfoData mData = uiBase.GetInfoData();

        if (mData != null && mData.mCreateData != null)
        {
            if (mActives.ContainsKey(mData.mCreateData.mLayer))
                mActives[mData.mCreateData.mLayer].Remove(uiBase);
        }

        if (!mDeActives.ContainsKey(uiBase.GetType()))
            mDeActives.Add(uiBase.GetType(), new Queue<UIBase>());

        mDeActives[uiBase.GetType()].Enqueue(uiBase);
    }

    public T AddEvent<T>() where T : UnityEventBase, new()
    {
        return mEvents.AddEvent<T>();
    }

    public T GetEvent<T>() where T : UnityEventBase
    {
        return mEvents.GetEvent<T>();
    }

    public T GetOrAddEvent<T>() where T : UnityEventBase, new()
    {
        T events = GetEvent<T>();
        if (events == null)
            events = AddEvent<T>();

        return events;
    }
}
