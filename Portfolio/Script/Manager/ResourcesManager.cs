//#define CHECK_MISSING_SCRIPT

using UnityEngine;

using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;

using Portfolio.Bundle;
using Portfolio.Utils;
using Portfolio.Pattern;

using static Portfolio.Utils.ResourceUtils;
using Portfolio.Extension;
using Portfolio.Datas;

/// <summary>
/// Resources 폴더 경로 에셋 관리 
/// </summary>

namespace Portfolio.Management
{    
    public sealed class ResourcesManager : Singleton<ResourcesManager>
    {
        Dictionary<Type, IDictionary> mAssetCaches = new Dictionary<Type, IDictionary>();
        bool mPreloaded = false;

        // 동적 교체될 블록 이미지 컨테이너
        Dictionary<string, Sprite> mBlockSpriteAtlas = new Dictionary<string, Sprite>();

        /// <summary>
        /// 
        /// </summary>
        public void Initialize()
        {
            DLogger.Log("리소스 매니져 초기화.");

            if (mAssetCaches != null)
            {
                mAssetCaches.AddNotContains(typeof(Texture), new Dictionary<string, Texture>());
                mAssetCaches.AddNotContains(typeof(GameObject), new Dictionary<string, GameObject>());
                mAssetCaches.AddNotContains(typeof(AudioClip), new Dictionary<string, AudioClip>());
                mAssetCaches.AddNotContains(typeof(Shader), new Dictionary<string, Shader>());
                mAssetCaches.AddNotContains(typeof(Material), new Dictionary<string, Material>());
                mAssetCaches.AddNotContains(typeof(PhysicsMaterial), new Dictionary<string, PhysicsMaterial>());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public void Terminate()
        {
            DLogger.Log("리소스 매니져 종료.");

            foreach (KeyValuePair<Type, IDictionary> pair in mAssetCaches)
            {
                pair.Value.Clear();
            }

            mAssetCaches.Clear();
        }

        /// <summary>
        /// 번들 | 리소스 데이터 로드 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="bundle"></param>
        /// <param name="filePath"></param>
        /// <returns></returns>
        static public T Load<T>(string filePath, bool bundle) where T : UnityEngine.Object
        {
#if NOT_USED_BUNDLE_RESOURCES

            /* =================================================== */
            // TODO : 임시 빌드 코드
            /* =================================================== */
            if (bundle)
            {
                if (!filePath.Contains(DATA_DIR))
                {
                    filePath = $"{DATA_DIR}/{filePath}";
                }
            }
            return LoadResource<T>(filePath, false);

#else

            if (bundle)
            {
                return LoadBundle<T>(filePath, false);
            }
            return LoadResource<T>(filePath, false);

#endif
        }

        /// <summary>
        /// 번들 | 리소스 데이터 캐싱 로드
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="filePath"></param>
        /// <param name="bundle"></param>
        /// <returns></returns>
        static public T LoadCache<T>(string filePath, bool bundle) where T : UnityEngine.Object
        {
#if NOT_USED_BUNDLE_RESOURCES

            /* =================================================== */
            // TODO : 임시 빌드 코드
            /* =================================================== */
            if (bundle)
            {
                if (!filePath.Contains(DATA_DIR))
                {
                    filePath = $"{DATA_DIR}/{filePath}";
                }
            }            
            return LoadResource<T>(filePath, true);

#else

            if (bundle)
            {
                return LoadBundle<T>(filePath, true);
            }
            return LoadResource<T>(filePath, true);

#endif
        }

        /// <summary>
        /// 번들 데이터 로드
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="filePath"></param>
        /// <returns></returns>
        static public T LoadBundle<T>(string filePath, bool cache) where T : UnityEngine.Object
        {
            if (null == filePath || true == string.IsNullOrEmpty(filePath))
                return null;

#if NOT_USED_BUNDLE_RESOURCES
            /* =================================================== */
            // TODO : 임시 빌드 코드
            /* =================================================== */
            if (!filePath.Contains(DATA_DIR))
            {
                filePath = $"{DATA_DIR}/{filePath}";
            }
            return LoadResource<T>(filePath, true);
#endif            
            return AssetBundleManager.Instance.DataResourceLoad<T>(filePath);            
        }

        /// <summary>
        /// 리소스 데이터 로딩 (동기방식)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="filePath"></param>
        /// <returns></returns>
        static public T LoadResource<T>(string filePath, bool cache) where T : UnityEngine.Object
        {

            // 확장자 문자 제거
            string fileExtension = Path.GetExtension(filePath);
            if (false == string.IsNullOrEmpty(fileExtension))
            {
                filePath = filePath.Replace(fileExtension, "");
            }

#if (UNITY_STANDALONE_WIN && PUZZLE_SIMULATOR)
            return Resources.Load(filePath, typeof(T)) as T;
#endif

            if (!cache)
            {
                if (typeof(T) == typeof(Shader))
                {
                    return Shader.Find(filePath) as T;
                }
                return Resources.Load(filePath, typeof(T)) as T;
            }

            return Instance.GetCache<T>(filePath);
        }

        /// <summary>
        /// 비동기 리소스 로딩
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="filePath"></param>
        /// <returns></returns>
        static public IEnumerator LoadResourceAsync<T>(string filePath) where T : UnityEngine.Object
        {
            var request = Resources.LoadAsync<T>(filePath);
            while (!request.isDone)
            {
                yield return null;
            }

            T resource = request.asset as T;
            if (resource == null)
            {
                DLogger.Error($"RersourcesManger.LoadAsync() : {filePath} 리소스 로드 실패!");
            }

            // 여기에 로드된 리소스 저장 로직 추가

        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="filePath"></param>
        /// <returns></returns>
        private T GetCache<T>(string filePath) where T : UnityEngine.Object
        {
            T assetObject = null;

            // 키 등록을 위해 소문자로 치환 한다.
            string path = filePath.ToLower();

            Type type = typeof(T);
            if (mAssetCaches.ContainsKey(type) &&
                mAssetCaches[type].Contains(path))
            {
                assetObject = mAssetCaches[type][path] as T;
            }
            else
            {
                // 해당 키가 등록되어 있지 않다면 새로 등록 한다.
                if (typeof(Shader) == type)
                {
                    assetObject = Shader.Find(filePath) as T;
                }
                else
                {
                    assetObject = Resources.Load<T>(filePath);
                }

                if (assetObject != null)
                {
                    if (!mAssetCaches.ContainsKey(type))
                    {
                        mAssetCaches.Add(type, new Dictionary<string, T>());
                        DLogger.Log($"ResourcesManager.GetCache() : [{type}] 에셋타입 캐싱풀에 신규 등록!");
                    }
                    mAssetCaches[type].Add(path, assetObject);

#if UNITY_EDITOR && CHECK_MISSING_SCRIPT
                    if (typeof(GameObject) == type)
                    {
                        // Check Warning : The referenced script on this Behaviour is missing!
                        if (Debug.isDebugBuild)
                            CheckMissingScript(assetObject as GameObject);
                    }
#endif
                }
                else
                {
                    Debug.LogErrorFormat($"ResourcesManager.GetAsset() : [{filePath}] 리소스 로딩 에러!");
                }
            }

            return assetObject;
        }
        /// <summary>
        /// 
        /// </summary>
        private void ClearAssetCache()
        {
            if (mAssetCaches != null)
            {
                var enumerator = mAssetCaches.GetEnumerator();
                while (enumerator.MoveNext())
                {
                    if (enumerator.Current.Value != null)
                        enumerator.Current.Value.Clear();
                }
            }
        }      

        /// <summary>
        /// 로드된 사용않하는 에셋 초기화 
        /// </summary>
        /// <param name="GCCollect"></param>
        /// <returns></returns>
        public IEnumerator UnloadUnusedAssets(bool GCCollect = true)
        {
            ClearAssetCache();

            // 번들 캐시 정리
            AssetBundleManager.Instance.ClearAssetCache();

            yield return null;

            AsyncOperation asyncOperation = Resources.UnloadUnusedAssets();
            while (!asyncOperation.isDone) { yield return null; }

            if (GCCollect)
            {
                yield return null;
                System.GC.Collect();
            }
            yield return null;
        }

        /// <summary>
        /// 장면 전환시 호출되는 리소스 초기화 이벤트
        /// </summary>
        /// <returns></returns>
        public IEnumerator UnloadUnusedSceneAssets()
        {
            // 블록 리소스 초기화
            ClearBlockSpriteAtlas();

            yield return UnloadUnusedAssets();
        }

        /// <summary>
        /// 블록 동적 교체 이미지 캐싱처리
        /// </summary>
        /// <returns></returns>
        private bool LoadBlockSpriteAtlas()
        {
            if (mBlockSpriteAtlas.IsNullOrEmpty())
            {
                var spriteArray = Resources.LoadAll<Sprite>("block_sprite_collect_0");
                if (spriteArray.IsAny())
                {
                    foreach (Sprite sprite in spriteArray)
                    {
                        // 동적교체 사용되는 이미지인지 체크
                        //if (!spr.name.Contains("_sprite_"))
                        //{
                        //    continue;
                        //}
                        mBlockSpriteAtlas[sprite.name] = sprite;
                    }
                }
            }
            return mBlockSpriteAtlas.IsAny();
        }

        /// <summary>
        /// 블록 동적 교체 이미지 캐싱 초기화
        /// </summary>
        private void ClearBlockSpriteAtlas()
        {
            if (mBlockSpriteAtlas.IsAny())
            {
                //foreach(var spr in mBlockSpriteAtlas)
                //{
                //    Resources.UnloadAsset(spr.Value.texture);
                //}

                mBlockSpriteAtlas.Clear();
            }
        }

        /// <summary>
        /// 블록 이미지 캐싱에서 이미지 가져오기
        /// </summary>
        /// <param name="sprName"></param>
        /// <returns></returns>
        public Sprite GetBlockSprite(string sprName)
        {
            if (!LoadBlockSpriteAtlas())
            {
                return null;
            }
            // 캐싱에서 이미지 찾기
            if (!mBlockSpriteAtlas.ContainsKey(sprName))
            {
                DLogger.Error($"ResourcesManager.GetBlockSprite() : 블록 이미지 캐싱에서 [{sprName}] 이미지를 찾을 수 없습니다!");
                return null;
            }
            return mBlockSpriteAtlas[sprName];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="go"></param>
        /// <returns></returns>
        // Check Warning : The referenced script on this Behaviour is missing!
        public bool CheckMissingScript(GameObject go)
        {
            if (go == null)
            {
                return false;
            }

            bool missing = false;
            MonoBehaviour[] monoBehaviours = go.GetComponentsInChildren<MonoBehaviour>();
            int count = monoBehaviours.Length;
            for (int i = 0; i < count; ++i)
            {
                if (monoBehaviours[i] == null)
                {
                    DLogger.Error($"ResourcesManager.GetAsset() : {go.name} Have a missing script in gameobject.");
                    missing = true;
                }
            }
            return missing;
        }
    }
}