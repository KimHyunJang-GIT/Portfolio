using System.Text;
using System.Linq;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;

using GameCore.Utils;

/// <summary>
/// 게임로직 확장 클래스
/// </summary>

namespace GameLogic.Extension
{
    /// <summary>
    /// 클래스 복사 인터페이스
    /// </summary>
    public interface ICopyable<T>
    {
        void CopyTo(T other);
    }

    /// <summary>
    /// 제네릭 확장 클래스
    /// </summary>
    public static class GenericExtensions
    {
        /// 랜덤 위치의 배열 요소를 넘긴다
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="to"></param>
        /// <returns></returns>
        public static T GetRandomItem<T>(this List<T> list)
        {
            if (list.IsNullOrEmpty())
            {
                return default(T);
            }
            return list[UnityEngine.Random.Range(0, list.Count)];
        }

        /// 제외 아이템을 포함하지않는 나머지 아이템의 랜덤 위치의 배열 요소를 넘긴다
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="to"></param>
        /// <returns></returns>
        public static T GetRandomWithoutItem<T>(this List<T> list, T exclude)
        {
            if (list.IsNullOrEmpty())
            {
                return default(T);
            }

            T value = default(T);

            if (list.Contains(exclude))
            {
                var copy = new List<T>(list);
                copy.Remove(exclude);

                if (copy.Count > 0)
                {
                    value = copy[UnityEngine.Random.Range(0, copy.Count)];
                }
            }
            else
            {
                value = list[UnityEngine.Random.Range(0, list.Count)];
            }

            return value;
        }

        /// <summary>
        /// 널을 제외한 유효한 아이템 등록
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="to"></param>
        /// <param name="collection"></param>
        public static void AddRangeIfNotNull<T>(this List<T> to, IEnumerable<T> collection)
        {
            if (to == null)
            {
                DLogger.Error($"GenericExtensions.AddRangeIfNotNull() : [{typeof(T)}] 리스트가 널입니다!");
                return;
            }
            // 컨테이너 아이템 등록
            if (collection != null)
            {
                var items = collection.GetEnumerator();
                while (items.MoveNext())
                {
                    if (items.Current != null)
                    {
                        to.Add(items.Current);
                    }
                }
            }
            else
            {
                DLogger.Error($"GenericExtensions.AddRangeIfNotNull() : [{typeof(T)}] 인자로 넘긴 컨테이너가 널입니다!");
            }
        }

        /// <summary>
        /// List Add 확장 클래스
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="to"></param>
        /// <param name="from"></param>
        public static bool AddNotNull<T>(this List<T> to, T from)
        {
            if (from != null && to != null)
            {
                to.Add(from);
                return true;
            }
            return false;
        }
        /// <summary>
        /// List Add 확장 클래스
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="to"></param>
        /// <param name="from"></param>
        public static bool AddIfNotContains<T>(this List<T> to, T from)// where T : class
        {
            if (from != null && to != null && !to.Contains(from))
            {
                to.Add(from);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Dictionary Add 확장 클래스
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="to"></param>
        /// <param name="from"></param>
        public static void AddNotContains<TKey, TValue>(this Dictionary<TKey, TValue> to, TKey key, TValue value)
        {
            if (to != null && !to.ContainsKey(key))
            {
                to.Add(key, value);
            }
        }

        /// <summary>
        /// Dictionary Add 확장 클래스
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="to"></param>
        /// <param name="from"></param>
        public static void AddValueOrKey<TKey, TValue>(this Dictionary<TKey, TValue> to, TKey key, TValue value)
        {
            if (to != null)
            {
                if (to.ContainsKey(key))
                {
                    to[key] = value;
                }
                else
                {
                    to.Add(key, value);
                }
            }
        }

        /// <summary>
        /// Dictionary Add / Override 확장 클래스
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="to"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public static void AddOrOverride<TKey, TValue>(this Dictionary<TKey, TValue> to, TKey key, TValue value)
        {
            if (to != null && !to.ContainsKey(key))
            {
                to.Add(key, value);
            }
            else
            {
                if (to[key] is IList)
                {
                    var list = (to[key] as IList);
                    if (list.Count > 0)
                    {
                        list.Clear();
                    }
                }
                to[key] = value;
            }
        }
        /// <summary>
        /// Dictionary에서 키를 포함 할때만 제거처리
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="to"></param>
        /// <param name="key"></param>
        public static void RemoveIfContainsKey<TKey, TValue>(this Dictionary<TKey, TValue> to, TKey key)
        {
            if (!to.IsNullOrEmpty() && to.ContainsKey(key))
            {
                to.Remove(key);
            }
        }

        /// <summary>
        /// AddRange 확장 클래스
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="to"></param>
        /// <param name="from"></param>
        public static void AddRangeNotContains<T>(this List<T> to, List<T> from)
        {
            if (to == null || from.IsNullOrEmpty())
            {
                return;
            }
            // 아이템 포함 여부 검사
            var Iterator = from.GetEnumerator();
            while (Iterator.MoveNext())
            {
                if (Iterator.Current != null && !to.Contains(Iterator.Current))
                {
                    to.Add(Iterator.Current);
                }
            }
        }

        /// <summary>
        /// 주워진 밸류로 개수 만큼 리스트에 추가
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="to"></param>
        /// <param name="value"></param>
        /// <param name="count"></param>
        public static void AddRange<T>(this List<T> to, T value, int count)
        {
            if (to == null)
            {
                return;
            }
            for (int i = 0; i < count; ++i)
            {
                to.Add(value);
            }
        }

        /// <summary>
        /// 리스트에서 아이템을 포함할때만 제거처리
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="to"></param>
        /// <param name="item"></param>
        public static void RemoveIfContains<T>(this List<T> to, T item)
        {
            if (!to.IsNullOrEmpty() && to.Contains(item))
            {
                to.Remove(item);
            }
        }

        /// <summary>
        /// 매칭되는 아이템 제거
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="to"></param>
        /// <param name="from"></param>
        public static void RemoveRange<T>(this List<T> to, List<T> from)
        {
            if (to.IsNullOrEmpty() || from.IsNullOrEmpty())
            {
                return;
            }
            var Iterator = from.GetEnumerator();
            while (Iterator.MoveNext() && to.Count > 0)
            {
                if (to.Contains(Iterator.Current))
                {
                    to.Remove(Iterator.Current);
                }
            }
        }
        /// <summary>
        /// 배열 데이터를 주워진 위치 부터 리스트에 복사
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <param name="pos"></param>
        /// <param name="array"></param>
        /// <returns></returns>
        public static bool SetRangeItem<T>(this List<T> list, int pos, T[] array)
        {
            if (list == null || array == null)
                return false;

            pos = Mathf.Max(0, pos);
            int end = pos + array.Length;
            // 리스트 컨테이너 카운트 유효검사
            if (end > list.Count) return false;
            // 배열 데이터 복사
            for (int i = pos, j = 0; i < end; ++i, ++j)
            {
                list[i] = array[j];
            }
            return true;
        }

        /// <summary>
        /// 주어진 컨테이너가 비어있지 않으면 클리어한다.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        public static void ClearIfNotEmpty<T>(this List<T> list)
        {
            if (!list.IsNullOrEmpty())
            {
                list.Clear();
            }
        }

        /// <summary>
        /// 주어진 컨테이너가 비어있지 않으면 클리어한다.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dic"></param>
        public static void ClearIfNotEmpty<TKey, TValue>(this Dictionary<TKey, TValue> dic)
        {
            if (!dic.IsNullOrEmpty())
            {
                dic.Clear();
            }
        }

        /// <summary>
        /// Dictionary의 KeyCollection을 배열로 변환
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="key"></param>
        /// <returns></returns>
        public static TKey[] ToKeyArray<TKey, TValue>(this Dictionary<TKey, TValue> dic)
        {
            return new List<TKey>(dic.Keys).ToArray();
        }

        /// <summary>
        /// Dictionary의 ValueCollection 배열로 변환
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="value"></param>
        /// <returns></returns>
        public static TValue[] ToValArray<TKey, TValue>(this Dictionary<TKey, TValue> dic)
        {
            return new List<TValue>(dic.Values).ToArray();
        }

        /// <summary>
        /// A utility class that contains an extension method to shuffle lists.
        /// </summary>
        private static readonly System.Random rng = new System.Random();

        /// <summary>
        /// 리스트 Shuffles 랜덤
        /// </summary>
        /// <param name="list">The list to shuffle.</param>
        /// <typeparam name="T">Generic type argument.</typeparam>
        public static void ShuffleRandom<T>(this IList<T> list)
        {
            var n = list.Count;
            while (n > 1)
            {
                n--;
                var k = rng.Next(n + 1);
                var value = list[k];
                list[k] = list[n];
                list[n] = value;
            }
        }

        /// <summary>
        /// 리스트 아이템을 문자열로 변환
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <returns></returns>
        public static string ToString<T>(this List<T> list)
        {
            if (list == null || list.Count == 0)
            {
                return null;
            }
            var sb = new StringBuilder();
            list.ForEach(x =>
            {
                sb.Append(x);
            });
            return sb.ToString();
        }
    }

    /// <summary>
    /// 배열 확장 클래스
    /// </summary>
    public static class ArrayExtensions
    {
        /// <summary>
        /// 랜덤 위치의 배열 요소를 넘긴다
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="array"></param>
        /// <returns></returns>
        public static T GetRandomItem<T>(this T[] array)
        {
            if (array.IsNullOrEmpty())
            {
                return default(T);
            }
            return array[UnityEngine.Random.Range(0, array.Length)];
        }

        /// <summary>
        /// 배열에서 특정 값이 속하는 인덱스를 알려준다.
        /// 배열에서 못찾았으면 -1를 반환한다.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="array"></param>
        /// <returns></returns>
        public static int GetIndexOf<T>(this T[] array, T target)
        {
            if (array.IsNullOrEmpty())
            {
                return -1;
            }
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i].Equals(target))
                {
                    return i;
                }
            }
            return -1;
        }

        /// <summary>
        /// 배열에 주워진 인덱스에 해당하는 유효한 값을 넘긴다.
        /// </summary>
        /// <param name="array"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public static bool GetValueTry<T>(this T[] array, int index, out T value)
        {
            // 인덱스 유효성 체크
            if (array.IsInOfRange(index) == false)
            {
                value = default(T);
                return false;
            }
            value = array[index];
            return true;
        }

        /// <summary>
        /// 배열 카운트 범위 유효성 체크
        /// </summary>
        /// <param name="array"></param>
        /// <returns></returns>
        public static bool IsInOfCount<T>(this T[] array, int count)
        {
            if (array == null || array.Length < count)
                return false;
            return true;
        }

        /// <summary>
        /// 배열 인덱스 범위 유효성 체크
        /// </summary>
        /// <param name="array"></param>
        /// <returns></returns>
        public static bool IsInOfRange<T>(this T[] array, int index)
        {
            if (array.IsNullOrEmpty())
                return false;
            if (array.Length <= index || index < 0)
                return false;
            return true;
        }

        /// <summary>
        /// 리스트 인덱스 범위 유효성 체크
        /// </summary>
        /// <param name="array"></param>
        /// <returns></returns>
        public static bool IsInOfRange<T>(this List<T> list, int index)
        {
            if (list.IsNullOrEmpty())
                return false;
            if (list.Count <= index || index < 0)
                return false;
            return true;
        }

        /// <summary>
        /// 배열 null / count 체크
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="array"></param>
        /// <returns></returns>
        public static bool IsNullOrEmpty<T>(this T[] array)
        {
            if (array == null || array.Length == 0)
                return true;
            return false;
        }
        /// <summary>
        /// 리스트 null / count 체크
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <returns></returns>
        public static bool IsNullOrEmpty<T>(this List<T> list)
        {
            if (list == null || list.Count == 0)
                return true;
            return false;
        }
        /// <summary>
        /// Dictionary null / count 체크
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dic"></param>
        /// <returns></returns>
        public static bool IsNullOrEmpty<TKey, TValue>(this Dictionary<TKey, TValue> dic)
        {
            if (dic == null || dic.Count == 0)
                return true;
            return false;
        }

        /// <summary>
        /// byte형 배열 유효성 검사
        /// </summary>
        /// <param name="array"></param>
        /// <returns></returns>
        public static bool IsValide(this byte[] array)
        {
            if (array.IsNullOrEmpty())
            {
                return false;
            }
            if (array.Length == 1 && array[0] == 0)
            {
                return false;
            }
            return true;
        }
        /// <summary>
        /// int형 배열 유효성 검사
        /// </summary>
        /// <param name="array"></param>
        /// <returns></returns>
        public static bool IsValide(this int[] array)
        {
            if (array.IsNullOrEmpty())
            {
                return false;
            }
            if (array.Length == 1 && array[0] == 0)
            {
                return false;
            }
            return true;
        }
        /// <summary>
        /// float형 배열 유효성 검사
        /// </summary>
        /// <param name="array"></param>
        /// <returns></returns>
        public static bool IsValide(this float[] array)
        {
            if (array.IsNullOrEmpty())
            {
                return false;
            }
            if (array.Length == 1 && array[0] == 0f)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// Dictionary 아이템 유효성 체크
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="dic"></param>
        /// <returns></returns>
        public static bool IsAny<TKey, TValue>(this Dictionary<TKey, TValue> dic)
        {
            if (dic == null || dic.Count == 0)
                return false;
            return true;
        }

        /// <summary>
        /// 리스트 아이템 유효성 체크
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <returns></returns>
        public static bool IsAny<T>(this List<T> list)
        {
            if (list == null || list.Count == 0)
                return false;
            return true;
        }

        /// <summary>
        /// 배열 아이템 유효성 체크
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <returns></returns>
        public static bool IsAny<T>(this T[] array)
        {
            if (array == null || array.Length == 0)
                return false;
            return true;
        }

        /// <summary>
        /// 스택 아이템 유효성 체크
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <returns></returns>
        public static bool IsAny<T>(this Stack<T> stack)
        {
            if (stack == null || stack.Count == 0)
                return false;
            return true;
        }

        /// <summary>
        /// 배열 내부의 원소들을 나열해서 스트링으로 만들어주는 함수
        /// { , , ... }
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="array"></param>
        /// <returns></returns>
        public static string ToStringShowInner<T>(this T[] array)
        {
            if (array == null || array.Length == 0)
                return "It is null or empty";
            string result = "{";
            for (int i = 0; i < array.Length; i++)
            {
                result += array[i];
                if (i < array.Length - 1)
                    result += ",";
            }
            result += "}";
            return result;
        }
    }
}