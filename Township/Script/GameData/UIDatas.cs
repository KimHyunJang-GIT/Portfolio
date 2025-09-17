using System;
using UnityEngine.Events;

/// <summary>
/// UI 데이터 정의
/// </summary>
namespace GameLogic.Datas
{
    using GameLogic.Define;
    using Types;

    /// <summary>
    /// UI 생성 요청 데이터
    /// </summary>
    public class UICreateData
    {
        public SortingLayerType mSortingLayer;      // 정렬 레이어

        public bool isModal;                        // 모달 여부
        public string mPathName;                    // 프리팹 경로

        public HistoryDataBase mParam;              // 파라미터 정보
        public UnityAction mSuccessCallback;        // 성공 시 콜백

        public void SuccessCallback()
        {
            mSuccessCallback?.Invoke();
        }
    }

    public class HistoryDataBase { }

    /// <summary>
    /// UI 페이드 데이터를 정의하는 클래스
    /// </summary>
    public class UIFadeData
    {
        public FadeState mState;                 // 페이드 상태
        public Fade mFadeActionType;             // 페이드 동작 유형 (예: 페이드 인, 페이드 아웃)
        public float mDuration;                  // 페이드 지속 시간
        public float mStartDelay;                // 페이드 시작 전 대기 시간 (0일 경우 즉시 시작)
        public float mDelayTillEnd;              // 페이드 종료 후 대기 시간
        public UnityAction mFadeInCallBack;      // 페이드 인 완료 시 콜백
        public UnityAction mFadeOutCallBack;     // 페이드 아웃 완료 시 콜백
    }
}