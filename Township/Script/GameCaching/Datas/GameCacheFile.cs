
// 실수 방지를 위해서 암호화 해제는 UnityEditor에서 풀수있도록 안전장치.
#if UNITY_EDITOR
//#define UNUSED_FILE_CRYPTO_STREAM
#endif

using System.IO;
using System.Security.Cryptography;

using UnityEngine;

using GameCore.Utils;

using GameDevWare.Serialization;

namespace GameLogic
{
    using Extension;
    using Management;

    /// <summary>
    /// 캐시 데이터 파일
    /// </summary>
    public abstract class GameCacheFile
    {
        public long syncId = 0L;    // 동기화 싱크 ID

        /// <summary>
        /// 생성자 선언
        /// </summary>
        public GameCacheFile()
        {

        }

        /// <summary>
        /// 생성자 선언
        /// </summary>
        public GameCacheFile(long sid)
        {
            syncId = sid;
        }

        /// <summary>
        /// 캐시 파일명
        /// </summary>
        protected abstract string GetFileName();

        /// <summary>
        /// 싱크 아이디 동기화 체크
        /// </summary>
        /// <param name="sid"></param>
        /// <returns></returns>
        public bool IsAnsync(long sid) => (syncId != sid);

        /// <summary>
        /// 데이터 무효성(만료) 체크
        /// </summary>
        /// <param name="sid"></param>
        /// <returns></returns>
        public virtual bool Invalide() => (syncId <= 0L);

        /// <summary>
        /// 캐시 초기화
        /// </summary>
        public virtual void Reset()
        {
            syncId = 0L;
        }

        /// <summary>
        /// 캐시 데이터 삭제
        /// </summary>
        /// <returns></returns>
        public virtual void Delete()
        {
            // 캐시 초기화
            Reset();

            string fullPath = GetCachingPath(GetFileName());
            // 로컬 캐시 데이터 유효성 체크
            if (!File.Exists(fullPath))
            {
                return;
            }

            DLogger.TLog($"GameCacheFile:DeleteCache(): 지정된 경로의 로컬 캐싱 데이터를 삭제합니다.[{fullPath}]");

            File.Delete(fullPath);
        }

        /// <summary>
        /// 로컬 저장소에 저장된 캐싱 데이터 불러오기
        /// </summary>
        /// <returns></returns>
        public static T ReadFile<T>(string fileName) where T : GameCacheFile
        {
            string fullPath = GetCachingPath(fileName);

            // 로컬 캐시 데이터 유효성 체크
            if (!File.Exists(fullPath))
            {
                return null;
            }
            DLogger.TLog($"GameCacheFile:ReadFile(): 로컬 저장소에서 캐싱 데이터 불러오기 시작...");

            T caching = null;

#if UNUSED_FILE_CRYPTO_STREAM

            caching = FileUtils.LoadJsonFile<T>(fullPath);

#else

            // 파일 스트림 생성
            using (FileStream fs = File.OpenRead(fullPath))
            {
                using (var cs = new CryptoStream(fs, new MD5CryptoServiceProvider(), CryptoStreamMode.Read))
                {
                    // 스트림 버퍼 채워 넣기
                    try
                    {
                        byte[] buffer = null;
                        using (var ms = new MemoryStream())
                        {
                            int count = 0;
                            do
                            {
                                byte[] bytes = new byte[1024];
                                count = cs.Read(bytes, 0, 1024);
                                ms.Write(bytes, 0, count);
                            } while (cs.CanRead && count > 0);
                            buffer = ms.ToArray();
                        }
                        caching = buffer.ToDeserialize<T>(SerializationOptions.None);
                    }
                    catch (System.Exception e)
                    {
                        DLogger.TError($"GameCacheFile.ReadFile() : 로컬 저장소에서 캐싱 데이터 불러오는 중 예외처리 발생![{e.Message}]");
                    }
                }
            }

#endif

            DLogger.TLog($"GameCacheFile:ReadFile(): 로컬 저장소에서 캐싱 데이터 불러오기 종료...");
            return caching;
        }

        /// <summary>
        /// 캐시 데이터 저장
        /// </summary>
        /// <returns></returns>
        public static bool WriteFile<T>(T caching) where T : GameCacheFile
        {
            string fullPath = GetCachingPath(caching.GetFileName());

            // 로컬 캐시 데이터 유효성 체크
            string cacheFolderPath = Path.GetDirectoryName(fullPath);
            if (!Directory.Exists(cacheFolderPath))
            {
                Directory.CreateDirectory(cacheFolderPath);
            }
            DLogger.TLog($"GameCacheFile:WriteFile() : 로컬 저장소에 캐싱 데이터 저장 시작...[{fullPath}]");

            // 파일 스트림 생성(overwrites)
            bool isWrited = false;

#if UNUSED_FILE_CRYPTO_STREAM

            isWrited = true;
            FileUtils.SaveJsonFile<T>(fullPath, caching);

#else

            try
            {
                using (FileStream fs = File.Create(fullPath))
                {
                    // 암호화 스트림 생성
                    using (var cs = new CryptoStream(fs, new MD5CryptoServiceProvider(), CryptoStreamMode.Write))
                    {
                        // 스트림 버퍼 쓰기
                        var buffer = caching.ToSerialize(SerializationOptions.None);
                        if (buffer.IsAny())
                        {
                            isWrited = true;
                            cs.Write(buffer, 0, buffer.Length);
                        }
                        else
                        {
                            DLogger.TError($"GameCacheFile.WriteFile() : 로컬 저장소에 저장할 캐싱 데이터가 무효합니다!");
                        }
                    }
                }
            }
            catch (System.Exception e)
            {
                isWrited = false;
                DLogger.TError($"GameCacheFile.WriteFile() : 로컬 저장소에 캐싱 데이터 저장 중 예외처리 발생![{e.Message}, ({e.HResult})]");

                CachingManager.Instance.OpenCacheWriteFailPopup(e.HResult);
            }

#endif

            DLogger.TLog($"GameCacheFile:WriteFile(): 로컬 저장소에 캐싱 데이터 저장 종료...");
            return isWrited;
        }

        /// <summary>
        /// 캐시 데이터 오버라이트
        /// </summary>
        /// <returns></returns>
        public static T OverwriteFile<T>(T caching) where T : GameCacheFile
        {
            string fullPath = GetCachingPath(caching.GetFileName());

            // 로컬 캐시 데이터 유효성 체크
            string cacheFolderPath = Path.GetDirectoryName(fullPath);
            if (!Directory.Exists(cacheFolderPath))
            {
                Directory.CreateDirectory(cacheFolderPath);
            }
            DLogger.TLog($"GameCacheFile:OverwriteFile() : 로컬 저장소에 캐싱 데이터 저장 시작...[{fullPath}]");

            // 파일 스트림 생성(overwrites)
            T newCaching = null;

#if UNUSED_FILE_CRYPTO_STREAM

            FileUtils.SaveJsonFile<T>(fullPath, caching);
            newCaching = FileUtils.LoadJsonFile<T>(fullPath);

#else

            bool isWrited = false;
            try
            {
                using (FileStream fs = File.Create(fullPath))
                {
                    // 암호화 스트림 생성
                    using (var cs = new CryptoStream(fs, new MD5CryptoServiceProvider(), CryptoStreamMode.Write))
                    {
                        // 스트림 버퍼 쓰기
                        var buffer = caching.ToSerialize(SerializationOptions.None);
                        if (buffer.IsAny())
                        {
                            isWrited = true;
                            cs.Write(buffer, 0, buffer.Length);

                            // 저장 데이터 복제
                            if (isWrited)
                            {
                                newCaching = buffer.ToDeserialize<T>(SerializationOptions.None);
                            }
                        }
                        else
                        {
                            DLogger.TError($"GameCacheFile.OverwriteFile() : 로컬 저장소에 저장할 캐싱 데이터가 무효합니다!");
                        }
                    }
                }
            }
            catch (System.Exception e)
            {
                isWrited = false;
                DLogger.TError($"GameCacheFile.WriteFile() : 로컬 저장소에 캐싱 데이터 저장 중 예외처리 발생![{e.Message}, ({e.HResult})]");

                CachingManager.Instance.OpenCacheWriteFailPopup(e.HResult);
            }

#endif

            DLogger.TLog($"GameCacheFile:OverwriteFile(): 로컬 저장소에 캐싱 데이터 저장 종료...");
            return newCaching;
        }

        /// <summary>
        /// 캐싱 데이터 경로
        /// </summary>
        /// <returns></returns>
        protected static string GetCachingPath(string fileName)
        {
            const string LOCAL_CACHE_DIR = "local";

            // 단일 계정 방식이라 UDID로만 폴더 생성
            string userKey = SystemManager.DeviceID;

            string filePath = Path.Combine(LOCAL_CACHE_DIR, userKey, fileName);
            return ToCacheAssetsPath(filePath);
        }

        /// <summary>
        /// 캐싱 데이터 경로
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static string ToCacheAssetsPath(string path)
        {
            var sb = new System.Text.StringBuilder();
            sb.Append(Application.persistentDataPath);
            if (!string.IsNullOrEmpty(path))
            {
                sb.Append(Path.AltDirectorySeparatorChar);
                sb.Append(path);
            }
            return sb.ToString();
        }

        /// <summary>
        /// 로컬 저장소에 저장된 캐싱 데이터가 있는지 리턴
        /// </summary>
        /// <returns></returns>
        public static bool IsExistCache<T>(string fileName) where T : GameCacheFile
        {
            string fullPath = GetCachingPath(fileName);
            return File.Exists(fullPath);
        }
    }
}
