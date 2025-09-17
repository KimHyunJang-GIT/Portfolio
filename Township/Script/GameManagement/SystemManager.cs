using System;

using UnityEngine;

#if UNITY_IOS
using System.Runtime.InteropServices;
#endif

using GameCore.Utils;
using GameCore.Pattern;
using GameLogic.Extension;


namespace GameLogic.Management
{
    /// <summary>
    /// 네이티브 시스템 관리 클래스
    /// </summary>
    public sealed class SystemManager : Singleton<SystemManager>
    {
#if UNITY_IOS
        [DllImport("__Internal")]
        static extern string _Get_Device_id();

        [DllImport("__Internal")]
		private static extern long _iDiskSpace_TotalSpece(string path);

        [DllImport("__Internal")]
		private static extern long _iDiskSpace_FreeSpece(string path);
#endif

        // UUID 키체인 등록된 값 얻어오기.
        public static string DeviceID { get; private set; } = string.Empty;

        /// <summary>
        /// 시스템 매니져 초기화
        /// </summary>
        public void Initialize()
        {
            InitializeDeviceUniqueIdentifier();
        }

        /// <summary>
        /// UUID 키체인 등록된 값 설정 및 얻어오기.
        /// </summary>
        /// <returns></returns>
        private void InitializeDeviceUniqueIdentifier()
        {
            string fromClass = "SystemInfo";

#if UNITY_IOS && !UNITY_EDITOR
            DeviceID = _Get_Device_id();

            if (DeviceID.IsNullOrEmpty())
            {
                DeviceID = SystemInfo.deviceUniqueIdentifier;
            }
            else
            {
                fromClass = "Keychain";
            }
#else
            DeviceID = SystemInfo.deviceUniqueIdentifier;
#endif

            DLogger.TLog($"SystemManager.InitializeDeviceUniqueIdentifier(): Device unique identifier from {fromClass} [{DeviceID}]");
        }
    }
}
