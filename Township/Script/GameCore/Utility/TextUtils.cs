using System;
using System.Text;
using System.Collections.Generic;

using GameLogic.Extension;

namespace GameCore.Utils
{
    /// <summary>
    /// 스트링 범용 함수를 관리하는 클래스 
    /// </summary>
    public class TextUtils
    {
        /// <summary>
        /// 테이블 인덱스(int 형)으로 유효성검사 후 구분처리를 하여 배열로 넘겨준다
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static int[] Split2Index(string str)
        {
            if (string.IsNullOrEmpty(str))
                return null;

            string[] splits = str.Split(',');
            if (splits == null || splits.Length == 0)
                return null;

            int value;

            List<int> intArr = new List<int>();
            for (int i = 0; i < splits.Length; ++i)
            {

                // 인덱스 유효성 검사
                if (!System.Int32.TryParse(splits[i], out value))
                    continue;

                // 밸류가 0번 이상만 유효처리!
                if (value > 0) intArr.Add(value);
            }

            if (intArr.Count == 0) return null;
            return intArr.ToArray();
        }
        /// <summary>
        /// int 형으로 유효성검사 후 구분처리를 하여 배열로 넘겨준다
        /// </summary>
        /// <param name="str"></param>
        /// <param name="separator"></param>
        /// <returns></returns>
        public static int[] Split2Int(string str, params char[] separator)
        {
            if (string.IsNullOrEmpty(str))
                return null;

            string[] splits = str.Split(separator);
            if (splits == null || splits.Length == 0)
                return null;

            int value;

            List<int> intArr = new List<int>();
            for (int i = 0; i < splits.Length; ++i)
            {

                // 인덱스 유효성 검사
                if (System.Int32.TryParse(splits[i], out value))
                    intArr.Add(value);
            }

            return intArr.ToArray();
        }
        /// <summary>
        /// float 형으로 유효성검사 후 구분처리를 하여 배열로 넘겨준다
        /// </summary>
        /// <param name="str"></param>
        /// <param name="separator"></param>
        /// <returns></returns>
        public static float[] Split2Float(string str, params char[] separator)
        {
            if (string.IsNullOrEmpty(str))
                return null;

            string[] splits = str.Split(separator);
            if (splits == null || splits.Length == 0)
                return null;

            float value;

            List<float> floatArr = new List<float>();
            for (int i = 0; i < splits.Length; ++i)
            {

                // 인덱스 유효성 검사
                if (float.TryParse(splits[i], out value))
                    floatArr.Add(value);
            }

            return floatArr.ToArray();
        }
        /// <summary>
        /// string 형으로 유효성검사 후 구분처리를 하여 배열로 넘겨준다
        /// </summary>
        /// <param name="str"></param>
        /// <param name="separator"></param>
        /// <returns></returns>
        public static string[] Split2Str(string str, params char[] separator)
        {
            if (string.IsNullOrEmpty(str))
                return null;

            string[] splits = str.Split(separator);
            if (splits == null || splits.Length == 0)
                return null;

            List<string> strArr = new List<string>();
            for (int i = 0; i < splits.Length; ++i)
            {

                // 인덱스 유효성 검사
                if (!string.IsNullOrEmpty(splits[i]))
                    strArr.Add(splits[i]);
            }

            return strArr.ToArray();
        }
        /// <summary>
        /// StringBuilder Format
        /// </summary>
        /// <param name="format"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        public static string Format(string format, params object[] args)
        {
            string output = format;
            if (args != null && args.Length != 0)
            {
                StringBuilder sb = new StringBuilder();
                output = sb.AppendFormat(format, args).ToString();
            }

            return output;
        }

        /// <summary>
        /// 스트링 빌더로 스트링 만들기
        /// </summary>
        /// <param name="main"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        public static string StringBuild(string main, params System.Object[] args)
        {
            StringBuilder sb = new StringBuilder(main);
            if (!args.IsNullOrEmpty())
            {
                for (int i = 0; i < args.Length; ++i)
                {
                    sb.Append(args[i]);
                }
            }
            return sb.ToString();
        }


        // CamelCase 으로 변환
        public static string ToCamelCase(string str)
        {
            if (!string.IsNullOrEmpty(str) && str.Length > 1)
            {
                return Char.ToLowerInvariant(str[0]) + str.Substring(1);
            }
            return str;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public static string FormatTime(int seconds)
        {
            if (seconds < 60)
                return $"{seconds}초";

            int min = seconds / 60;
            int sec = seconds % 60;
            if (sec == 0)
                return $"{min}분";
            return $"{min}분 {sec}초";
        }
    }

    /// <summary>
    /// 열거 형의 범용 함수를 관리하는 클래스 
    /// </summary>
    public class EnumUtil
    {
        // if (EnumCommon.TryParse("SORCERER", out job))

        /// < summary > 
        /// 지정된 문자열을 열거 형으로 변환합니다 
        /// </ summary > 
        /// < typeparam  name = " T " > 열거 형 </ typeparam > 
        /// < param  name = " value " > 변환 할 문자열 </ param > 
        /// < returns > 열거 형의 객체 </ returns > 
        public static T Parse<T>(string value)
        {
            return Parse<T>(value, true);
        }
        /// < summary > 
        /// 지정된 문자열을 열거 형으로 변환합니다 
        /// </ summary > 
        /// < typeparam  name = " T " > 열거 형 </ typeparam > 
        /// < param  name = " value " > 변환 할 문자열 </ param > 
        /// < param  name = " ignoreCase " > 대문자와 소문자를 구별하지 않는 경우는 true </ param > 
        /// < returns > 열거 형의 객체 </ returns > 
        public static T Parse<T>(string value, bool ignoreCase)
        {
            return (T)Enum.Parse(typeof(T), value, ignoreCase);
        }
        /// < summary > 
        /// 지정된 문자열을 열거 형으로 변환하여 성공 여부를 반환합니다 
        /// </ summary > 
        /// < typeparam  name = " T " > 열거 형 </ typeparam > 
        /// < param  name = " value " > 변환 할 문자열 </ param > 
        /// < param  name = " result " > 열거 형의 객체 </ param > 
        /// < returns > 성공적으로 변환 된 경우 true </ returns > 
        /// ActorType eActorType;
        ///if (EnumUtil.TryParse<ActorType> (actorData.actorTypeStr, out eActorType))
        public static bool TryParse<T>(string value, out T result)
        {
            return TryParse<T>(value, true, out result);
        }
        /// < summary > 
        /// 지정된 문자열을 열거 형으로 변환하여 성공 여부를 반환합니다 
        /// </ summary > 
        /// < typeparam  name = " T " > 열거 형 </ typeparam > 
        /// < param  name = " value " > 변환 할 문자열 </ param > 
        /// < param  name = " ignoreCase " > 대문자와 소문자를 구별하지 않는 경우는 true </ param > 
        /// < param  name = " result " > 열거 형의 객체 </ param > 
        /// < returns > 성공적으로 변환 된 경우 true </ returns > 
        public static bool TryParse<T>(string value, bool ignoreCase, out T result)
        {
            try
            {
                result = (T)Enum.Parse(typeof(T), value, ignoreCase);
                return true;
            }
            catch
            {
                result = default(T);
                return false;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <returns></returns>
        public static T Parse<T>(int value)
        {
            T result;

            if (Contains<T>(value, out result) == true)
            {
                return result;
            }

            return result;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public static bool TryParse<T>(int value, out T result)
        {
            if (Contains<T>(value, out result) == true)
            {
                return true;
            }

            return false;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        private static bool Contains<T>(int value, out T result)
        {
            result = default(T);

            foreach (var enumValue in Enum.GetValues(typeof(T)))
            {
                if ((int)enumValue == value)
                {
                    result = (T)enumValue;
                    return true;
                }
            }

            return false;
        }
    }
}
