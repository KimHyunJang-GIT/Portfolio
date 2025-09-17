using UnityEngine.Events;

using GameCore.Pattern;
using GameCore.Utils;

namespace GameLogic
{
    using Extension;
    using Management;
    using System;

    /// <summary>
    /// 게임 캐시 데이터 파일 관리 매니저
    /// </summary>
    public partial class CachingManager : MonoSingleton<CachingManager>
    {
        /// <summary>
        /// 게임 플레이 캐싱 데이터 저장
        /// </summary>
        /// <returns></returns>
        public void WriteGameCaching(bool changeId)
        {
            if (changeId)
            {
                var gamesId = GameCache.syncId;
                var tablesId = TableCache.syncId;
                GameCache.syncId = DateTime.UtcNow.GetElapsedSecondsSinceEpoch();
                DLogger.TError($"CachingManager.WriteGameCaching() : 게임 캐싱 데이터 동기화 정보 갱신...gsid:[{gamesId}->{GameCache.syncId}] tsid:[{tablesId}]");
            }

            GameCache.Write();
        }

        /// <summary>
        /// 게임 플레이 변환된 캐싱 데이터 저장
        /// </summary>
        /// <returns></returns>
        private void WriteDirtyCaching()
        {
            if (GameCache.IsDirty == false)
            {
                return;
            }

            var gamesId = GameCache.syncId;
            var tablesId = TableCache.syncId;
            GameCache.syncId = DateTime.UtcNow.GetElapsedSecondsSinceEpoch();
            DLogger.TError($"CachingManager.WriteDirtyCaching() : 변환된 게임 캐싱 데이터 동기화 정보 갱신...gsid:[{gamesId}->{GameCache.syncId}] tsid:[{tablesId}]");

            GameCache.Write();
        }

        private bool mIsOpenCacheWriteFailPopup = false;
        /// <summary>
        /// 캐싱 저장 실패했을때 경고 팝업 오픈
        /// </summary>
        public void OpenCacheWriteFailPopup(int errorCode)
        {
            const int HR_ERROR_HANDLE_DISK_FULL = unchecked((int)0x80070027);
            const int HR_ERROR_DISK_FULL = unchecked((int)0x80070070);
            if (HR_ERROR_HANDLE_DISK_FULL == errorCode
                || HR_ERROR_DISK_FULL == errorCode)
            {
                //if (true == mIsOpenCacheWriteFailPopup)
                //    return;

                //mIsOpenCacheWriteFailPopup = true;

                //UIWindowDialogCommon.SystemMessageOpen(DialogButtonOptionType.EdgeAndButtonOne
                //    , GameTableManager.GetText(100001103)
                //    , (buttonType) =>
                //    {
                //        UIWindowDialogCommon popup = UIManager.Instance.FindUIWindow<UIWindowDialogCommon>(true);
                //        if (popup != null)
                //            popup.InActive();

                //        mIsOpenCacheWriteFailPopup = false;
                //        CachingManager.Instance.DirtyCaching();
                //        UIEvent.Invoke<UIWriteCacingEvent>();
                //    })?.SetDontClose(true, true);
            }
        }
    }
}
