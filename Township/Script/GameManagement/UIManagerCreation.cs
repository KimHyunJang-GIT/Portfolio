using GameCore.Utils;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace GameLogic.Management
{
    using Datas;
    using Define;
    using Extension;
    using Types;

    /// <summary>
    /// UI 매니저 클래스 (부분)
    /// </summary>
    public partial class UIManager
    {
        private UIBase mTopUI;

        /// <summary>
        /// 부모 객체 생성 (정렬 레이어에 맞춰서 UI의 부모 객체를 설정)
        /// </summary>
        /// <param name="sortingLayer">정렬 레이어</param>
        private void CreateParentObject(SortingLayerType sortingLayer)
        {
            string name = sortingLayer.ToString();

            GameObject parentObject = GameObject.Find(name);
            if (null == parentObject)
            {
                parentObject = new GameObject(name);
                parentObject.layer = LayerMask.NameToLayer("UI");
            }

            if (null != UIRoot.mRoot)
                parentObject.SetParent(UIRoot.mRoot);

            SetRectStretch(parentObject);

            if (mParentList.ContainsKey(sortingLayer) == false)
                mParentList.Add(sortingLayer, parentObject.transform);
        }

        private void SetRectStretch(GameObject parentObject)
        {
            RectTransform rectTransform = parentObject.AddComponent<RectTransform>();

            // 부모 전체 영역에 가로, 세로 모두 Stretch
            rectTransform.anchorMin = new Vector2(0, 0); // 왼쪽 아래
            rectTransform.anchorMax = new Vector2(1, 1); // 오른쪽 위

            rectTransform.offsetMin = Vector2.zero; // 왼쪽/아래 여백 0
            rectTransform.offsetMax = Vector2.zero; // 오른쪽/위 여백 0

            rectTransform.pivot = new Vector2(0.5f, 0.5f); // (선택) 중앙 피벗
        }


        /// <summary>
        /// 모달 창을 열기 위한 메서드 (모달 창 생성)
        /// </summary>
        /// <param name="path">UI 창 경로</param>
        /// <param name="LayerType">정렬 레이어 타입</param>
        /// <param name="param">UI에 전달할 파라미터</param>
        /// <param name="successCallback">성공 시 콜백</param>
        /// <returns>UIBase의 하위 클래스</returns>
        public T OpenModalWindow<T>(string path, SortingLayerType LayerType, HistoryDataBase param = null, UnityAction successCallback = null) where T : UIBase
        {
            UICreateData data = CreateParam(path, LayerType, param, successCallback);
            data.isModal = true;
            return OpenWindow<T>(data);
        }

        /// <summary>
        /// 모달리스 창을 열기 위한 메서드 (모달리스 창 생성)
        /// </summary>
        /// <param name="path">UI 창 경로</param>
        /// <param name="LayerType">정렬 레이어 타입</param>
        /// <param name="param">UI에 전달할 파라미터</param>
        /// <param name="successCallback">성공 시 콜백</param>
        /// <returns>UIBase의 하위 클래스</returns>
        public T OpenModelessWindow<T>(string path, SortingLayerType LayerType, HistoryDataBase param = null, UnityAction successCallback = null) where T : UIBase
        {
            UICreateData data = CreateParam(path, LayerType, param, successCallback);
            data.isModal = false;
            return OpenWindow<T>(data);
        }

        /// <summary>
        /// 인스턴스 ID로 UI 창을 찾기
        /// </summary>
        /// <param name="path">UI 창 경로</param>
        /// <param name="instanceID">UI 인스턴스 ID</param>
        /// <returns>UIBase의 하위 클래스</returns>
        public T FindUIWindow<T>(string path, int instanceID) where T : UIBase
        {
            List<UIBase> uiwindowList = GetPoolListClass(path);

            if (uiwindowList != null)
            {
                for (int i = uiwindowList.Count; i < uiwindowList.Count; ++i)
                {
                    if (null == uiwindowList[i] || null == uiwindowList[i].gameObject)
                    {
                        DLogger.Error($"UI 창이 잘못된 상태입니다. \n 경로: {path}");
                        uiwindowList.RemoveAt(i);
                        i--;
                        continue;
                    }

                    if (instanceID == uiwindowList[i].gameObject.GetInstanceID())
                    {
                        return uiwindowList[i] as T;
                    }
                }
            }

            DLogger.Error($"UI 창을 찾을 수 없습니다. \n 경로: {path} \n 인스턴스 ID: {instanceID}");
            return null;
        }

        /// <summary>
        /// 활성화된 UI 창을 찾기
        /// </summary>
        /// <param name="path">UI 창 경로</param>
        /// <param name="active">활성화된 UI만 찾을지 여부</param>
        /// <returns>UIBase의 하위 클래스</returns>
        public T FindUIWindow<T>(string path, bool active = false) where T : UIBase
        {
            List<UIBase> windowList = GetPoolListClass(path);
            if (!windowList.IsNullOrEmpty())
            {
                var enumerator = windowList.GetEnumerator();
                while (enumerator.MoveNext())
                {
                    if (null == enumerator.Current || null == enumerator.Current.gameObject)
                    {
                        continue;
                    }

                    if (!active)
                    {
                        return enumerator.Current as T;
                    }
                    else if (true == enumerator.Current.gameObject.activeSelf)
                    {
                        return enumerator.Current as T;
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// UI 창 풀에서 리스트 가져오기
        /// </summary>
        /// <param name="path">UI 창 경로</param>
        /// <returns>UIBase 리스트</returns>
        private List<UIBase> GetPoolListClass(string path)
        {
            if (false == mWindowPoolList.ContainsKey(path))
            {
                return null;
            }

            if (null == mWindowPoolList[path])
            {
                return null;
            }

            return mWindowPoolList[path];
        }

        /// <summary>
        /// UI 창 열기
        /// </summary>
        /// <param name="data">UI 창 생성 데이터</param>
        /// <returns>UIBase의 하위 클래스</returns>
        private T OpenWindow<T>(UICreateData data) where T : UIBase
        {
            if (true == string.IsNullOrEmpty(data.mPathName))
                return null;

            UIBase uiwindow = GetPoolWindow(data.mPathName, data.isModal);
            if (null == uiwindow)
            {
                uiwindow = CreateUIWindow(data);
                if (null == uiwindow)
                    return null;
                
                AddPoolUIWindow(uiwindow, data);
            }
            else
            {
                if (data.isModal && uiwindow.gameObject != null && uiwindow.gameObject.activeSelf)
                {
                    InActiveWindow(uiwindow);
                }

                SetWindowParent(uiwindow, data);
            }

            uiwindow.transform.SetAsLastSibling();
            uiwindow.SetActiveSelf(true);
            uiwindow.SetInfo(data);
            data.SuccessCallback();

            return uiwindow as T;
        }

        /// <summary>
        /// 비활성화된 UI 창을 풀에서 찾기
        /// </summary>
        /// <param name="path">UI 창 경로</param>
        /// <returns>UIBase의 하위 클래스</returns>
        private UIBase FindPoolInActiveUIWindow(string path)
        {
            if (false == mWindowPoolList.ContainsKey(path))
            {
                return null;
            }

            if (null == mWindowPoolList[path])
            {
                return null;
            }

            return GetPoolInActiveWindow(path);
        }

        /// <summary>
        /// 풀에서 비활성화된 UI 창을 가져오기
        /// </summary>
        /// <param name="path">UI 창 경로</param>
        /// <returns>UIBase</returns>
        private UIBase GetPoolInActiveWindow(string path)
        {
            return GetPoolWindow(path, false);
        }

        /// <summary>
        /// UI 창 풀에서 활성화된 창 가져오기
        /// </summary>
        /// <param name="path">UI 창 경로</param>
        /// <param name="activeSelf">활성화된 창만 가져올지 여부</param>
        /// <returns>UIBase</returns>
        private UIBase GetPoolWindow(string path, bool activeSelf)
        {
            if (false == mWindowPoolList.ContainsKey(path))
            {
                return null;
            }

            List<UIBase> uiwindowList = mWindowPoolList[path];

            if (uiwindowList.IsNullOrEmpty())
                return null;

            for (int i = uiwindowList.Count - 1; i >= 0; --i)
            {
                if (null == uiwindowList[i])
                {
                    DLogger.Error($"UI 창이 잘못된 상태입니다. \n 경로: {path}");
                    uiwindowList.RemoveAt(i);
                    continue;
                }
                else
                {
                    if (activeSelf == true)
                    {
                        return uiwindowList[i];
                    }
                    else
                    {
                        if (false == uiwindowList[i].gameObject.activeSelf)
                        {
                            return uiwindowList[i];
                        }
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// UI 창을 생성
        /// </summary>
        /// <param name="data">UI 창 생성 데이터</param>
        /// <returns>UIBase</returns>
        private UIBase CreateUIWindow(UICreateData data)
        {
            return CreateUIWindow(data.mPathName, data.mSortingLayer);
        }

        /// <summary>
        /// UI 창을 생성
        /// </summary>
        /// <param name="path">UI 경로</param>
        /// <returns>UIBase</returns>
        private UIBase CreateUIWindow(string path, SortingLayerType sortingLayerType)
        {
            GameObject resource = ResourcesManager.Load<GameObject>(path);
            if (null == resource)
            {
                DLogger.Error($"리소스가 없어서 UI 창을 생성할 수 없습니다: {path}");
                return null;
            }

            UIBase uIBase = resource.CreateAfterGetComponent<UIBase>(GetWindowParent(sortingLayerType));
            if (null == uIBase)
            {
                DLogger.Error($"UIBase를 찾을 수 없습니다. UI 경로: {path}");
                return null;
            }

            uIBase.gameObject.name = resource.name;
            uIBase.SetActiveSelf(false);
            return uIBase;
        }

        /// <summary>
        /// UI 창을 풀에 추가
        /// </summary>
        /// <param name="uiwindow">추가할 UI 창</param>
        private void AddPoolUIWindow(UIBase uiwindow, UICreateData data)
        {
            if (uiwindow == null)
                return;

            if (mWindowPoolList.ContainsKey(data.mPathName) == false)
            {
                mWindowPoolList.Add(data.mPathName, new List<UIBase>());
            }

            if (false == mWindowPoolList[data.mPathName].Contains(uiwindow))
            {
                mWindowPoolList[data.mPathName].Add(uiwindow);
            }
        }

        /// <summary>
        /// UI 창 부모 설정
        /// </summary>
        /// <param name="uiwindow">UI 창</param>
        /// <param name="data">UI 창 데이터</param>
        private void SetWindowParent(UIBase uiwindow, UICreateData data)
        {
            if (mParentList.ContainsKey(data.mSortingLayer))
            {
                uiwindow.gameObject.SetParent(mParentList[data.mSortingLayer]);
            }
        }

        /// <summary>
        /// UI 창 부모 설정
        /// </summary>
        /// <param name="uiwindow">UI 창</param>
        /// <param name="data">UI 창 데이터</param>
        private Transform GetWindowParent(SortingLayerType sortingLayerType)
        {
            if (mParentList.ContainsKey(sortingLayerType))
            {
                return mParentList[sortingLayerType];
            }

            return null;
        }

        /// <summary>
        /// UI 창을 비활성화
        /// </summary>
        /// <param name="window">비활성화할 UI 창</param>
        public void InActiveWindow(UIBase window)
        {
            if (window == null || window.GetInfoData() == null)
                return;

            UICreateData data = window.GetInfoData();
            SortingLayerType layer = data.mSortingLayer;

            List<UIBase> activeList;
            bool isLastUI = false;

            if (true == mActiveUIList.ContainsKey(layer))
            {
                activeList = mActiveUIList[layer];
                if (!activeList.IsNullOrEmpty() && activeList.Contains(window))
                {
                    isLastUI = activeList[activeList.Count - 1] != window;
                    activeList.Remove(window);
                }
            }

            window.gameObject.SetActiveSelf(false);
        }


        /// <summary>
        /// 탑레이어를 제외하 모든 UI 비활성화
        /// </summary>
        public void InActiveWindowSubTopLayer()
        {
            InActiveWindow(SortingLayerType.Attachment, SortingLayerType.Popup);
        }

        /// <summary>
        /// 활성된 윈도우에서 빼주는 함수
        /// </summary>
        /// <param name="startDepth">빼줄 시작 뎁스</param>
        /// <param name="endDepth">빼줄 마지막 뎁스</param>
        public void InActiveWindow(SortingLayerType startDepth, SortingLayerType endDepth)
        {
            InActiveWindow((int)startDepth, (int)endDepth);
        }

        /// <summary>
        /// 활성된 윈도우에서 빼주는 함수
        /// </summary>
        /// <param name="startDepth">빼줄 시작 뎁스</param>
        /// <param name="endDepth">빼줄 마지막 뎁스</param>
        private void InActiveWindow(int startDepth, int endDepth)
        {
            List<UIBase> uiList;
            SortingLayerType sortingLayer;

            for (int i = startDepth; i <= endDepth; ++i)
            {
                sortingLayer = (SortingLayerType)i;
                if (true == mActiveUIList.ContainsKey(sortingLayer))
                {
                    if (false == mActiveUIList[sortingLayer].IsNullOrEmpty())
                    {
                        uiList = mActiveUIList[sortingLayer];
                        for (int j = uiList.Count - 1; j >= 0; --j)
                        {
                            if (uiList[j] != null)
                                uiList[j].gameObject.SetActiveSelf(false);

                            uiList.RemoveAt(j);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 윈도우 오브젝트 삭제
        /// </summary>
        /// <param name="startDepth">빼줄 시작 뎁스</param>
        /// <param name="endDepth">빼줄 마지막 뎁스</param>
        private void RemoveDestroy(int startLayer, int endLayer)
        {
            int windowDepth;
            List<UIBase> uiwindow;
            var enumerator = mWindowPoolList.GetEnumerator();

            while (enumerator.MoveNext())
            {
                uiwindow = enumerator.Current.Value;

                if (uiwindow.IsNullOrEmpty())
                {
                    continue;
                }

                for (int i = uiwindow.Count - 1; i >= 0; --i)
                {
                    if (null == uiwindow[i] || uiwindow[i].GetInfoData() == null)
                    {
                        DLogger.Error("UIManager.RemoveDestroy : The prefab has already been deleted elsewhere.");
                        uiwindow.RemoveAt(i);
                    }
                    else
                    {
                        windowDepth = (int)uiwindow[i].GetInfoData().mSortingLayer;

                        if (startLayer <= windowDepth && endLayer >= windowDepth)
                        {
                            // 셀프 소멸 타입만 소멸처리
                            if (uiwindow[i].isSelfDestroy)
                            {
                                InActiveWindow(uiwindow[i]);
                                UnityEngine.Object.Destroy(uiwindow[i].gameObject);
                            }

                            uiwindow.Remove(uiwindow[i]);
                        }
                    }
                }
            }
        }

        public void RemoveUI(UIBase window)
        {
            if (window == null || window.GetInfoData() == null)
                return;

            UICreateData data = window.GetInfoData();

            if (mWindowPoolList.ContainsKey(data.mPathName))
            {
                List<UIBase> windowList = mWindowPoolList[data.mPathName];

                if (windowList.IsNullOrEmpty())
                {
                    return;
                }

                windowList.Remove(window);
                UnityEngine.Object.Destroy(window.gameObject);
            }
        }

        // <summary>
        /// 윈도우 오브젝트 삭제
        /// </summary>
        /// <param name="startDepth">빼줄 시작 뎁스</param>
        /// <param name="endDepth">빼줄 마지막 뎁스</param>
        public void RemovePoolDestroy(UIBase window)
        {
            if (window != null && window.gameObject != null)
            {
                if (window.gameObject.activeSelf == true)
                {
                    InActiveWindow(window);
                }

                if (window.GetInfoData() != null)
                {
                    UICreateData data = window.GetInfoData();
                    if (mWindowPoolList.ContainsKey(data.mPathName))
                    {
                        var windowPool = mWindowPoolList[data.mPathName];
                        if (windowPool.Contains(window))
                        {
                            windowPool.Remove(window);
                        }
                    }
                }

                if (window.isSelfDestroy)
                {
                    UnityEngine.Object.Destroy(window.gameObject);
                }
            }
        }

        /// <summary>
        /// 모든 윈도우 삭제 처리
        /// </summary>
        private void RemoveAllDestroy()
        {
            RemoveDestroy((int)SortingLayerType.Attachment, (int)SortingLayerType.Overlay);
        }
    }
}
