using UnityEngine;

using System.Linq;
using System.Text;

using System.Collections;
using System.Collections.Generic;

using System.Text.RegularExpressions;

using Portfolio.Utils;

/// <summary>
/// 문자열 확장 클래스
/// </summary>

namespace Portfolio.Extension
{
    /// <summary>
    /// String 확장 클래스
    /// </summary>
    public static class StringExtension
    {
        /// <summary>
        /// 문자열 널 체크
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool IsNullOrEmpty(this string value)
        {
            return string.IsNullOrEmpty(value);
        }

        /// <summary>
        /// 두 문자열이 동일한지 체크
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool IsEquals(this string value, string compare)
        {
            if (string.IsNullOrEmpty(value) || string.IsNullOrEmpty(compare))
            {
                return false;
            }
            return value.Equals(compare);
        }

        /// <summary>
        /// 문자열 소문자로 변환후 비교
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool IsLowerEquals(this string value, string compare)
        {
            if (string.IsNullOrEmpty(value) || string.IsNullOrEmpty(compare))
            {
                return false;
            }
            return value.ToLower().Equals(compare.ToLower());
        }
        /// <summary>
        /// 문자열에서 byte형으로 변환
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static byte ToByte(this string value)
        {
            byte number = 0;
            if (string.IsNullOrEmpty(value))
                return number;

            if (false == byte.TryParse(value, out number))
            {
                Debug.LogErrorFormat("StringExtension.ToByte() : {0} Parsing Error!", value);
            }
            return number;
        }
        /// <summary>
        /// 문자열에서 int형으로 변환
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static int ToInt(this string value)
        {
            int number = 0;
            if (string.IsNullOrEmpty(value))
                return number;

            if (false == int.TryParse(value, out number))
            {
                Debug.LogErrorFormat("StringExtension.ToInt() : {0} Parsing Error!", value);
            }
            return number;
        }

        /// <summary>
        /// 문자열에서 uint형으로 변환
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static uint ToUint(this string value)
        {
            uint number = 0;
            if (string.IsNullOrEmpty(value))
                return number;

            if (false == uint.TryParse(value, out number))
            {
                Debug.LogErrorFormat("StringExtension.ToInt() : {0} Parsing Error!", value);
            }
            return number;
        }
        /// <summary>
        /// 문자열에서 float형으로 변환
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
		public static float ToFloat(this string value)
        {
            float number = 0f;
            if (string.IsNullOrEmpty(value))
                return number;

            if (false == float.TryParse(value, out number))
            {
                Debug.LogErrorFormat("StringExtension.ToFloat() : {0} Parsing Error!", value);
            }
            return number;
        }
        /// <summary>
        /// 문자열에서 double형으로 변환
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static double ToDouble(this string value)
        {
            double number = 0f;
            if (string.IsNullOrEmpty(value))
                return number;

            if (false == double.TryParse(value, out number))
            {
                Debug.LogErrorFormat("StringExtension.ToFloat() : {0} Parsing Error!", value);
            }
            return number;
        }
        /// <summary>
        /// 문자열에서 ulong형으로 변환
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static ulong ToULong(this string value)
        {
            ulong number = 0UL;
            if (string.IsNullOrEmpty(value))
                return number;

            if (false == ulong.TryParse(value, out number))
            {
                Debug.LogErrorFormat("StringExtension.ToULong() : {0} Parsing Error!", value);
            }
            return number;
        }
        /// <summary>
        /// 문자열에서 long형으로 변환
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
		public static long ToLong(this string value)
        {
            long number = 0L;
            if (string.IsNullOrEmpty(value))
                return number;

            if (false == long.TryParse(value, out number))
            {
                Debug.LogErrorFormat("StringExtension.ToLong() : {0} Parsing Error!", value);
            }
            return number;
        }

        /// <summary>
        /// 문자열에 등록된 문자를 리스트를 변환
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <param name="sp"></param>
        /// <returns></returns>
        public static List<byte> ToByteList(this string value, params char[] separator)
        {
            var list = new List<byte>();
            if (!value.IsNullOrEmpty())
            {   
                if (separator.IsAny())
                {
                    string[] splits = value.Trim().Split(separator);
                    if (splits.IsAny())
                    {
                        foreach (var str in splits)
                        {
                            list.Add(str.ToByte());
                        }
                    }
                }
                else
                {
                    var trim = value.Trim();
                    if (!trim.IsNullOrEmpty())
                    {
                        for (int i = 0; i < trim.Length; ++i)
                        {
                            var str = string.Format("{0}", trim[i]);
                            list.Add(str.ToByte());
                        }
                    }
                }
            }
            return list;
        }

        /// <summary>
        /// 컬러 태그가 조합된 문자열 리턴 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="color"></param>
        /// <returns></returns>
        public static string ToColorTag(this string value, Color color)
        {
            if (string.IsNullOrEmpty(value))
                return "EmptyException";

            var hexTag = string.Format("#{0:X2}{1:X2}{2:X2}FF", (byte)(color.r * 255f), (byte)(color.g * 255f), (byte)(color.b * 255f));
            return string.Format(@"<color={0}>{1}</color>", hexTag, value);
        }

        /// <summary>
        /// 카멜 문법 키워드를 GUI 상에서 가독성이 향상된 문자열로 반환한다.
        /// ex) camelCaseText -> camel case text
        /// </summary>
        /// <param name="camelCase">The original, camel case string.</param>
        /// <returns>The readable version of the original string.</returns>
        public static string ToDisplayCamelCase(this string camelCase)
        {
            var chars = new List<char> { camelCase[0] };
            foreach (var c in camelCase.Skip(1))
            {
                if (char.IsUpper(c))
                {
                    chars.Add(' ');
                    chars.Add(char.ToLower(c));
                }
                else
                {
                    chars.Add(c);
                }
            }

            return new string(chars.ToArray());
        }

        /// <summary>
        /// 스트링 빌더로 스트링 만들기
        /// </summary>
        /// <param name="main"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        public static string ToStringBuilder(this string main, params System.Object[] args)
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

        /// <summary>
        /// 문자열에서 열거형으로 타입 변환
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <returns></returns>
        public static T ToEnum<T>(this string value)
        {
            T result = default(T);
            if (string.IsNullOrEmpty(value))
                return result;

            if (false == EnumUtil.TryParse<T>(value, out result))
            {
                DLogger.Error(typeof(T).Name + " Parsing Error " + value);
            }
            return result;
        }
        /// <summary>
        /// 영문/숫자체크
        /// </summary>
        /// <param name="letter"></param>
        /// <returns></returns>
        public static bool IsAlphaNumeric(this string letter)
        {
            if (string.IsNullOrEmpty(letter))
                return false;

            Regex regex = new Regex("^[a-zA-Z0-9]*$");
            return regex.IsMatch(letter);
        }
        /// <summary>
        /// 영문/숫자/한글 체크
        /// </summary>
        /// <param name="letter"></param>
        /// <returns></returns>
        public static bool IsAlphaNumericKorean(this string letter)
        {
            if (string.IsNullOrEmpty(letter))
                return false;

            Regex regex = new Regex("^[a-zA-Z0-9가-힣]*$");
            return regex.IsMatch(letter);
        }

        /// <summary>
        /// 서버 URL 관련 데이타 셋팅
        /// </summary>
        /// <param name="letter"></param>
        /// <returns></returns>
        public static string GetApplicationVersionURL(this string url, string settingURL)
        {
            if (string.IsNullOrEmpty(settingURL))
                return string.Empty;

            return $"{url}?cversion={Application.version}";
        }
    }

    /// <summary>
    /// StringBuilder 확장 클래스
    /// </summary>
    public static class StringBuilderExtensions
    {
        /// <summary>
        /// 리스트 아이템을 SB에 추가
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <returns></returns>
        public static void Append<T>(this StringBuilder sb, List<T> list)
        {
            if (list == null || list.Count == 0)
            {
                return;
            }
            list.ForEach(x =>
            {
                sb.Append(x);
            });
        }
    }
}