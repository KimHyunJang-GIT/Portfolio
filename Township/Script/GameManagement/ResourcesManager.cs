//#define CHECK_MISSING_SCRIPT

using UnityEngine;
using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;

using GameCore.Utils;
using GameCore.Pattern;
using GameLogic.Extension;
using UnityEngine.Events;

/// <summary>
/// Resources 관련 리소스를 관리하는 매니저
/// </summary>
namespace GameLogic.Management
{
    public sealed class ResourcesManager : Singleton<ResourcesManager>
    {
        /// <summary>
        /// 초기화
        /// </summary>
        public void Initialize()
        {
            DLogger.Log("ResourcesManager 초기화 완료");
        }

        /// <summary>
        /// 종료 처리
        /// </summary>
        public void Terminate()
        {
            DLogger.Log("ResourcesManager 종료");
        }

        /// <summary>
        /// 리소스 동기 로드
        /// </summary>
        /// <typeparam name="T">로드할 타입</typeparam>
        /// <param name="filePath">파일 경로</param>
        /// <returns>로드된 오브젝트</returns>
        public static T Load<T>(string filePath) where T : UnityEngine.Object
        {
            // 확장자 제거
            string fileExtension = Path.GetExtension(filePath);
            if (!string.IsNullOrEmpty(fileExtension))
            {
                filePath = filePath.Replace(fileExtension, "");
            }

            if (typeof(T) == typeof(Shader))
            {
                return Shader.Find(filePath) as T;
            }

            return Resources.Load(filePath, typeof(T)) as T;
        }


        public static T[] LoadAll<T>(string filePath) where T : UnityEngine.Object
        {
            // 확장자 제거
            string fileExtension = Path.GetExtension(filePath);
            if (!string.IsNullOrEmpty(fileExtension))
            {
                filePath = filePath.Replace(fileExtension, "");
            }

            // 스프라이트 시트에서 해당 스프라이트 이름을 가진 스프라이트를 반환
            return Resources.LoadAll(filePath, typeof(T)) as T[];
        }

        /// <summary>
        /// 리소스 비동기 로드
        /// </summary>
        /// <typeparam name="T">로드할 타입</typeparam>
        /// <param name="filePath">파일 경로</param>
        /// <param name="onLoaded">로드 완료 시 콜백</param>
        public static IEnumerator LoadAsync<T>(string filePath, UnityAction<T> onLoaded) where T : UnityEngine.Object
        {
            var request = Resources.LoadAsync<T>(filePath);
            while (!request.isDone)
            {
                yield return null;
            }

            T resource = request.asset as T;
            if (resource == null)
            {
                onLoaded(null);
                DLogger.Error($"ResourcesManager.LoadAsync() : {filePath} 리소스 로드 실패!");
            }
            else
            {
                onLoaded(resource);
            }
        }

        /// <summary>
        /// 사용하지 않는 리소스 언로드
        /// </summary>
        /// <param name="GCCollect">GC 수집 여부</param>
        public IEnumerator UnloadUnusedAssets(bool GCCollect = true)
        {
            AsyncOperation asyncOperation = Resources.UnloadUnusedAssets();
            while (!asyncOperation.isDone)
            {
                yield return null;
            }

            if (GCCollect)
            {
                yield return null;
                GC.Collect();
            }
            yield return null;
        }

        /// <summary>
        /// 사용하지 않는 리소스 언로드
        /// </summary>
        public IEnumerator UnloadUnusedSceneAssets()
        {
            yield return UnloadUnusedAssets();
        }

        /// <summary>
        /// Missing Script가 있는지 검사
        /// </summary>
        /// <param name="go">대상 GameObject</param>
        /// <returns>true = missing script 존재</returns>
        public bool CheckMissingScript(GameObject go)
        {
            if (go == null)
                return false;

            bool missing = false;
            MonoBehaviour[] monoBehaviours = go.GetComponentsInChildren<MonoBehaviour>();

            foreach (var mb in monoBehaviours)
            {
                if (mb == null)
                {
                    DLogger.Error($"ResourcesManager.GetAsset() : {go.name} 에 missing script 존재");
                    missing = true;
                }
            }
            return missing;
        }
    }
}
