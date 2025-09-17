using GameCore.Pattern;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace GameLogic.Management
{
    using Datas;
    using GameLogic.Message;
    using Types;

    /// <summary>
    /// UI를 관리하는 메인 클래스 (partial 정의)
    /// </summary>
    public sealed partial class UIManager : Singleton<UIManager>
    {
        public UIMessage mMessage = new UIMessage();
        // 종료 확인 팝업이 띄워진 상태에서 다시 띄우지 않도록 잠그는 용도
        public bool QuitDialogLocked { private get; set; } = false;
        // 정렬 레이어별 UI 부모 트랜스폼 저장소
        private Dictionary<SortingLayerType, Transform> mParentList = new Dictionary<SortingLayerType, Transform>();
        // 정렬 레이어별 현재 활성화된 UI 리스트
        private Dictionary<SortingLayerType, List<UIBase>> mActiveUIList = new Dictionary<SortingLayerType, List<UIBase>>();
        // UI 풀링용 - 경로별 UI 윈도우 풀 리스트
        private Dictionary<string, List<UIBase>> mWindowPoolList = new Dictionary<string, List<UIBase>>();
        // UI 호출 이력 (뒤로 가기 기능 등에 활용)
        private Stack<List<UICreateData>> mHistory = new Stack<List<UICreateData>>();

        /// <summary>
        /// UI 매니저 초기화
        /// </summary>
        public void Initialize()
        {
            // SortingLayerType 별로 UI 부모 오브젝트 생성
            Array array = Enum.GetValues(typeof(SortingLayerType));
            if (0 < array.Length)
            {
                foreach (SortingLayerType sortingLayer in array)
                {
                    CreateParentObject(sortingLayer);
                }
            }

#if UNITY_ANDROID || UNITY_EDITOR || UNITY_STANDALONE
            // 모바일/에디터 환경에서 뒤로가기 이벤트 등록 (예: 안드로이드 뒤로 버튼)
            GetOrAddEvent<UIEscapeMessage>().AddListener(OnKeyEscapeExcute);
#endif
        }

        public T GetOrAddEvent<T>() where T : UnityEventBase, new()
        {
            T events = mMessage.GetEvent<T>();
            if (events == null)
                events = mMessage.AddEvent<T>();

            return events;
        }

        /// <summary>
        /// UI 생성 파라미터 객체 생성
        /// </summary>
        /// <param name="path">UI 경로</param>
        /// <param name="sortingLayer">정렬 레이어</param>
        /// <param name="param">UI에 전달할 데이터</param>
        /// <param name="successCallback">생성 완료 콜백</param>
        /// <returns>UICreateData 객체</returns>
        private UICreateData CreateParam(string path,
                                         SortingLayerType sortingLayer,
                                         HistoryDataBase param,
                                         UnityAction successCallback)
        {
            UICreateData createData = new UICreateData();

            createData.mPathName = path;
            createData.mSortingLayer = sortingLayer;
            createData.mParam = param;
            createData.mSuccessCallback = successCallback;

            return createData;
        }

        /// <summary>
        /// 모든 UI 제거 (윈도우, HUD 등 포함)
        /// </summary>
        public void RemoveAllUI()
        {
            RemoveAllDestroy();
        }

        /// <summary>
        /// 상단 레이어 제외한 하위 UI 제거
        /// 예: 어태치~팝업 레이어 제거
        /// </summary>
        public void RemoveUISubTopLayer()
        {
            RemoveUI(SortingLayerType.Attachment, SortingLayerType.Popup);
        }

        /// <summary>
        /// 지정한 범위의 정렬 레이어 UI 제거
        /// </summary>
        /// <param name="startDepth">시작 레이어</param>
        /// <param name="endDepth">끝 레이어</param>
        public void RemoveUI(SortingLayerType startDepth, SortingLayerType endDepth)
        {
            RemoveDestroy((int)startDepth, (int)endDepth);
        }

        /// <summary>
        /// 종료 확인 다이얼로그 호출
        /// </summary>
        /// <param name="cancelCallBack">취소 버튼 콜백</param>
        public static void CallApplicationQuitDialog(UnityAction cancelCallBack = null)
        {
            // UIPopupCommon.SystemMessageOpen(100000089, (DialogButtonClickType clickButton) =>
            // {
            //     if (DialogButtonClickType.Confirm == clickButton)
            //     {
            //         GameSceneManager.QuitGame();
            //     }
            //     else if (DialogButtonClickType.Cancel == clickButton)
            //     {
            //         cancelCallBack?.Invoke();
            //     }
            // });
        }
    }
}