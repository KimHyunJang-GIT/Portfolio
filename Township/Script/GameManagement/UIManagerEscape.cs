using System;
using System.Linq;
using System.Collections.Generic;

using UnityEngine.Events;

namespace GameLogic.Management
{
    using Extension;

    /// <summary>
    /// UIManager 클래스 (partial) : Escape 키 및 특정 UI 처리 파트
    /// </summary>
    public partial class UIManager
    {
        /// <summary>
        /// 특정 UI를 조건에 따라 필터링할 수 있는 델리게이트 정의
        /// </summary>
        public delegate bool TargetUIFunc(UIBase targetUI);

        /// <summary>
        /// Escape 키 입력 시 실행되는 핸들러
        /// </summary>
        private void OnKeyEscapeExcute()
        {
            EscapeExcute();
        }

        /// <summary>
        /// Escape 키 입력 시 실행될 로직
        /// (Escape 키를 처리할 UI가 없다면 종료 다이얼로그를 띄움)
        /// </summary>
        private void EscapeExcute()
        {
            // SoundManager.Instance.PlaySound(101); // 효과음 실행 예시

            if (!IsEscapeExcute())
            {
                if (!QuitDialogLocked)
                {
                    CallApplicationQuitDialog();
                }
            }
        }

        /// <summary>
        /// 최상단 UI들 중 지정 조건에 맞는 UI를 찾아 실행
        /// </summary>
        /// <param name="isTarget">대상 UI 조건</param>
        /// <param name="execute">조건을 만족할 때 실행할 로직</param>
        /// <returns>실행 여부</returns>
        private bool FindTargetAndExcuteOnTopUI(TargetUIFunc isTarget, UnityAction<UIBase> execute = null)
        {
            if (mActiveUIList.Count == 0 || isTarget == null)
                return false;

            var layerEnumerator = mActiveUIList.OrderByDescending(i => i.Key).GetEnumerator();
            List<UIBase> windowList;

            while (layerEnumerator.MoveNext())
            {
                windowList = layerEnumerator.Current.Value;
                if (!windowList.IsNullOrEmpty())
                {
                    for (int i = windowList.Count - 1; i >= 0; --i)
                    {
                        if (windowList[i] != null && isTarget(windowList[i]))
                        {
                            execute?.Invoke(windowList[i]);
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Escape 키 처리가 가능한 UI가 존재하고, 해당 UI가 처리를 완료했는지 여부
        /// </summary>
        /// <returns>true: 처리됨, false: 처리할 UI 없음</returns>
        private bool IsEscapeExcute()
        {
            if (mActiveUIList.Count == 0)
                return false;

            return FindTargetAndExcuteOnTopUI((window) =>
            {
                return window != null && window.OnKeyEscapeExcute();
            });
        }

        /// <summary>
        /// Escape 처리가 가능한 최상단 UI를 반환
        /// </summary>
        /// <returns>UIBase: 최상단 UI</returns>
        public UIBase GetTopUI()
        {
            UIBase topUI = null;

            FindTargetAndExcuteOnTopUI(
                (window) =>
                {
                    // 페이드 중인 화면은 무시
                    if (window is UIFullFade)
                        return false;

                    return window != null && window.IsKeyEscapeExcute();
                },
                (window) =>
                {
                    topUI = window;
                });

            return topUI;
        }
    }
}
