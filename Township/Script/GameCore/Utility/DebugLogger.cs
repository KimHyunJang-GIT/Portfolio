#define DEBUG_LOG

using System;

using UnityEngine;
using UnityEngine.Assertions;

namespace GameCore.Utils
{
    public static partial class DLogger
    {

#if (!UNITY_STANDALONE_WIN || !PUZZLE_SIMULATOR)
        [System.Diagnostics.Conditional("DEBUG_LOG")]
        public static void Log(string format, params object[] args)
        {
            format = $"[DLogger] {format}";
            if (args != null && args.Length != 0)
                Debug.LogFormat(format, args);
            else
                Debug.Log(format);
        }

        [System.Diagnostics.Conditional("DEBUG_LOG")]
        public static void TLog(string format, params object[] args)
        {
            string append = $"[DLogger] <color=green>[{DateTime.Now.ToString("yyyy-MM-dd-HH:mm:ss")}]</color> {format}";

            if (args != null && args.Length != 0)
                Debug.LogFormat(append, args);
            else
                Debug.Log(append);
        }

        [System.Diagnostics.Conditional("NETWORK_LOG")]
        public static void TLogNetwork(string format, params object[] args)
        {
            string append = $"[DLogger] <color=blue>[{DateTime.Now.ToString("yyyy-MM-dd-HH:mm:ss")}]</color> {format}";

            if (args != null && args.Length != 0)
                Debug.LogFormat(append, args);
            else
                Debug.Log(append);
        }

        [System.Diagnostics.Conditional("DEBUG_LOG")]
        public static void Warning(string format, params object[] args)
        {
            format = $"[DLogger] {format}";
            if (args != null && args.Length != 0)
                Debug.LogWarningFormat(format, args);
            else
                Debug.LogWarning(format);
        }

        [System.Diagnostics.Conditional("DEBUG_LOG")]
        public static void Error(string format, params object[] args)
        {
            string append = $"[DLogger] <color=red>{format}</color>";

            if (args != null && args.Length != 0)
                Debug.LogErrorFormat(append, args);
            else
                Debug.LogError(append);
        }

        [System.Diagnostics.Conditional("DEBUG_LOG")]
        public static void TError(string format, params object[] args)
        {
            string append = $"[DLogger] <color=red>[{DateTime.Now.ToString("yyyy-MM-dd-HH:mm:ss")}]</color> {format}";

            if (args != null && args.Length != 0)
                Debug.LogErrorFormat(append, args);
            else
                Debug.LogError(append);
        }

        [System.Diagnostics.Conditional("DEBUG_LOG")]
        public static void LogAssertion(string format, params object[] args)
        {
            string append = $"[DLogger] <color=red>{format}</color>";

            if (args != null && args.Length != 0)
            {
                Debug.LogAssertionFormat(append, args);
            }
            else
            {
                Debug.LogAssertionFormat(append);
            }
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
        public static void Assert(bool condition, string format, params object[] args)
        {
            if (args != null && args.Length != 0)
                Debug.AssertFormat(condition, format, args);

            else
                Debug.Assert(condition, format);
        }
#endif
        /// <summary>
        /// 실행된 함수 이름을 가져온다.
        /// </summary>
        /// <returns></returns>
        public static string CurrnetFuncName()
        {
            return GetCallStackTrace(4);
        }

        /// <summary>
        /// 실행된 함수를 호출한 상위 함수명을 가져온다.
        /// </summary>
        /// <returns></returns>
        public static string CallStackFuncName()
        {
            return GetCallStackTrace(5);
        }

        /// <summary>
        /// 주어진 스텝에 해당하는 콜스택 정보를 가져온다.
        /// </summary>
        /// <param name="stack"></param>
        /// <returns></returns>
        public static string GetCallStackTrace(int stack)
        {
            string[] callStacks = Environment.StackTrace.Split(new string[] { " at " },
                StringSplitOptions.RemoveEmptyEntries);

            if (callStacks != null && callStacks.Length > stack)
            {
                string[] myStacks = callStacks[stack].Split(new string[] { "()" },
                    StringSplitOptions.RemoveEmptyEntries);

                if (myStacks != null && myStacks.Length > 0)
                {
                    return myStacks[0];
                }
            }

            return string.Empty;
        }
    }
}

