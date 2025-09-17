#define DEBUG_LOG

using System;
using UnityEngine;
using UnityEngine.Assertions;

namespace Portfolio.Utils
{
    public static partial class DLogger
    {
    #if (UNITY_STANDALONE_WIN && PUZZLE_SIMULATOR) 
        
        [System.Diagnostics.Conditional("DEBUG_LOG")]
		public static void Log(string format, params object[] args)
	    {
            format = $"[DLogger] {format}";
            SendDebugLogEvent(SimulatorDebugLogType.Log, format, args);
        }

        [System.Diagnostics.Conditional("DEBUG_LOG")]
        public static void TLog(string format, params object[] args)
        { 
            string append = $"[DLogger] <color=green>[{DateTime.Now.ToString("yyyy-MM-dd-HH:mm:ss")}]</color> {format}";
            SendDebugLogEvent(SimulatorDebugLogType.Log, append, args);
        }
        [System.Diagnostics.Conditional("NETWORK_LOG")]
        public static void TLogNetwork(string format, params object[] args)
        {
            string append = $"[DLogger] <color=blue>[{DateTime.Now.ToString("yyyy-MM-dd-HH:mm:ss")}]</color> {format}";
            SendDebugLogEvent(SimulatorDebugLogType.Log, append, args);
        }

        [System.Diagnostics.Conditional("DEBUG_LOG")]
		public static void Warning(string format, params object[] args)
	    {
            format = $"[DLogger - Warning] {format}";
            SendDebugLogEvent(SimulatorDebugLogType.Warning, format, args);
	    }

		[System.Diagnostics.Conditional("DEBUG_LOG")]
		public static void Error(string format, params object[] args)
	    {
            string append = $"[DLogger - Error] <color=red>{format}</color>";
            SendDebugLogEvent(SimulatorDebugLogType.Error, format, args);
        }

        [System.Diagnostics.Conditional("DEBUG_LOG")]
        public static void TError(string format, params object[] args)
        {
            string append = $"[DLogger - Error] <color=red>[{DateTime.Now.ToString("yyyy-MM-dd-HH:mm:ss")}]</color> {format}";
            SendDebugLogEvent(SimulatorDebugLogType.Error, format, args);
        }

        [System.Diagnostics.Conditional("DEBUG_LOG")]
        public static void LogAssertion(string format, params object[] args)
        {
            string append = $"[DLogger - Assert] <color=red>{format}</color>";

           SendDebugLogEvent(SimulatorDebugLogType.Warning, format, args);
        }

        [System.Diagnostics.Conditional("DEBUG_LOG")]
        public static void Exception(System.Exception exception)
        {
            Debug.LogException(exception);
        }

        [System.Diagnostics.Conditional("DEBUG_LOG")]
        public static void Exception(System.Exception exception, UnityEngine.Object context)
        {
            Debug.LogException(exception, context);
        }

        [System.Diagnostics.Conditional("DEBUG_LOG")]
		public static void  Assert(bool condition, string format, params object[] args)
		{
            if (args != null && args.Length != 0)
                Debug.AssertFormat(condition, format, args);

            else
                Debug.Assert(condition, format);
		}


        /// <summary>
        /// 시뮬레이션 모드에서는 log를 캐치하여 UI에 보여주도록 처리..
        /// </summary>
        /// <param name="format"></param>
        /// <param name="args"></param>
        private static void SendDebugLogEvent(SimulatorDebugLogType eType, string format, params object[] args)
        {
             if (args != null && args.Length != 0)
                format = string.Format(format, args);

            SimulatorLogEventData StringEvent = new SimulatorLogEventData(){eLogType = eType , mValue = format};
            UIEvent.Invoke<DebugLogEvent>(StringEvent);
            return;
        }
    #endif
    }   

}
