using System;
using System.Collections.Generic;

using UnityEngine;

/// <summary>
/// PlayPrefs 범용 함수를 관리하는 클래스 
/// </summary>

namespace Portfolio.Utils
{
    public static class LocalPrefs
    {
        /// <summary>
        /// 로컬 캐시 정보 초기화
        /// </summary>
        /// <param name="uid"></param>
        public static void InitPrefs(string uid)
        {

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        private static void DeleteKey(string key)
        {
            PlayerPrefs.DeleteKey(key);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static bool HasKey(string key)
        {
            return PlayerPrefs.HasKey(key);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        private static string GetKey(string key, params object[] args)
        {
            return string.Format(key, args);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static int GetIntFromKey(string key, int defaultValue)
        {
            if (!PlayerPrefs.HasKey(key))
            {
                PlayerPrefs.SetInt(key, defaultValue);
            }

            return PlayerPrefs.GetInt(key);
        }       
        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public static void SetIntFromKey(string key, int value)
        {
            PlayerPrefs.SetInt(key, value);
        }
        /// <summary>
        /// 롱형을 PlayerPrefs 에서 가져온다.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static long GetLongFromKey(string key, long defaultValue)
        {
            long longVal = defaultValue;
            if (PlayerPrefs.HasKey(key))
            {
                string str;
                str = PlayerPrefs.GetString(key, string.Empty);

                if (!long.TryParse(str, out longVal))
                {
                    PlayerPrefs.SetString(key, string.Empty);
                }
            }

            return longVal;
        }
        /// <summary>
        /// 롱형을 PlayerPrefs 에 저장한다.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public static void SetLongFromKey(string key, long value)
        {
            PlayerPrefs.SetString(key, value.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static float GetFloatFromKey(string key, float value = 0.0f)
        {
            if (!PlayerPrefs.HasKey(key))
            {
                PlayerPrefs.SetFloat(key, value);
            }

            return PlayerPrefs.GetFloat(key);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public static void SetFloatFromKey(string key, float value)
        {
            PlayerPrefs.SetFloat(key, value);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string GetStringFromKey(string key)
        {
            if (!PlayerPrefs.HasKey(key))
            {
                PlayerPrefs.SetString(key, string.Empty);
            }

            return PlayerPrefs.GetString(key);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public static void SetStringFromKey(string key, string value)
        {
            PlayerPrefs.SetString(key, value);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static bool GetBoolFromKey(string key, bool value = false)
        {
            if (!HasKey(key))
            {
                SetBoolFromKey(key, value);
            }

            int result = PlayerPrefs.GetInt(key, (value) ? 1 : 0);
            return (result == 1) ? true : false;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public static void SetBoolFromKey(string key, bool value)
        {
            PlayerPrefs.SetInt(key, (value) ? 1 : 0);
        }
    }
}
