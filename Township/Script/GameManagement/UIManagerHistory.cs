using System;
using System.Linq;
using System.Collections.Generic;

using GameCore.Utils;

namespace GameLogic.Management
{
    using Datas;
    using Types;
    using Define;
    using Extension;

    /// <summary>
    /// UIManager 클래스 (partial) : UI 히스토리(창 기록) 관리 기능
    /// </summary>
    public partial class UIManager
    {
        /// <summary>
        /// 현재 활성화된 UI를 히스토리에 저장하고 상단 UI를 비활성화
        /// </summary>
        public void HistorySave()
        {
            SaveHistory();
            InActiveWindowSubTopLayer();
        }

        /// <summary>
        /// 현재 UI 레이어 상태를 기록하여 히스토리 스택에 저장
        /// (Overlay 레이어는 저장하지 않음)
        /// </summary>
        private void SaveHistory()
        {
            List<UICreateData> historyDatas = new List<UICreateData>();
            var sortingLayerEnumerator = mActiveUIList.OrderBy(i => i.Key).GetEnumerator();

            while (sortingLayerEnumerator.MoveNext())
            {
                if (sortingLayerEnumerator.Current.Key == SortingLayerType.Overlay)
                    continue; // Overlay는 저장 대상 아님

                if (!sortingLayerEnumerator.Current.Value.IsNullOrEmpty())
                {
                    foreach (var ui in sortingLayerEnumerator.Current.Value)
                    {
                        if (ui != null)
                        {
                            historyDatas.Add(ui.GetInfoData());
                        }
                    }
                }
            }

            mHistory.Push(historyDatas);
        }

        /// <summary>
        /// 가장 최근 UI 히스토리를 꺼내 다시 열기
        /// </summary>
        public void LoadHistory()
        {
            // UI 페이드 효과로 감싸고 싶을 경우 사용
            // UIFade.FadeInOut(FadeState.ALPHA, () => {

            InActiveWindowSubTopLayer();

            if (mHistory.Count == 0)
                return;

            List<UICreateData> historyList = mHistory.Pop();

            foreach (var data in historyList)
            {
                data.mSuccessCallback = null; // 복원시 콜백 제거
                OpenWindow<UIBase>(data);
            }

            // }, 0.2f);
        }

        /// <summary>
        /// 마지막 히스토리 하나만 남기고 모두 삭제한 뒤 마지막 히스토리를 복원
        /// </summary>
        public void LoadLastHistory()
        {
            while (mHistory.Count > 1)
            {
                mHistory.Pop();
            }

            LoadHistory();
        }

        /// <summary>
        /// 모든 히스토리 기록을 제거
        /// </summary>
        public void ClearHistory()
        {
            mHistory.Clear();
        }

        /// <summary>
        /// 저장된 UI 히스토리가 존재하는지 확인
        /// </summary>
        /// <returns>true면 히스토리 있음</returns>
        public bool HaveSaveHistory()
        {
            return mHistory.Count > 0;
        }
    }
}
