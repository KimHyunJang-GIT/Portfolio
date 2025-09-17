//#define CHECK_MISSING_SCRIPT

using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Events;

#if UNITY_EDITOR
using UnityEditor;
#endif

using System.Collections;
using System.Collections.Generic;
using System.IO;

using Portfolio.Pattern;
using Portfolio.Utils;

using static Portfolio.Utils.ResourceUtils;

namespace Portfolio.Bundle
{
    /// <summary>
    /// 에셋 번들 관리 클래스
    /// </summary>

    public partial class AssetBundleManager : MonoSingleton<AssetBundleManager>
    {
#if NOT_USED_BUNDLE_RESOURCES
        public const bool IsBundle = false;
#else
    #if UNITY_EDITOR
        public const bool IsBundle = false;
    #else
        public const bool IsBundle = true;
    #endif
#endif

        private Dictionary<string, AssetsObject> mAssetBundles = new Dictionary<string, AssetsObject>(); //다운 받은 에셋 번들      
        private Dictionary<string, AssetInfo> mAssetInfos = new Dictionary<string, AssetInfo>();

        Dictionary<System.Type, IDictionary> mAssetCaches = new Dictionary<System.Type, IDictionary>();

        private bool mPatchDownloading = false;

        AssetBundleManifest mAssetManifest = null;

        private string mBundleVersion = "0.0.0";
        public string BundleVersion { get { return mBundleVersion; } }

        private ulong mBundleVolume = 0;
        public ulong BundleVolume { get { return mBundleVolume; } }

        public float BundleVolumeMegabytes
        {
            get
            {
                return (float)(AssetBundleManager.Instance.BundleVolume / 1024d / 1024d);
            }
        }

        private int mBundleCount = 0;
        public int BundleCount { get { return mBundleCount; } }
        
        private int mPatchCount = 0;

        private List<VideoHash> mVideoPatchData = new List<VideoHash>();

        // 어셋번들 다운로드 데이타
        private struct DownloadData
        {
            public string mName;
            public int mSize;
        }
        private int mDownloadCount = 0;
        private List<DownloadData> mDownloadList = new List<DownloadData>();        

        public void Initialize()
        {
            if (mAssetCaches != null)
            {
                mAssetCaches[typeof(Texture)] = new Dictionary<string, Texture>();
                mAssetCaches[typeof(GameObject)] = new Dictionary<string, GameObject>();
                mAssetCaches[typeof(AudioClip)] = new Dictionary<string, AudioClip>();
                mAssetCaches[typeof(Material)] = new Dictionary<string, Material>();
                mAssetCaches[typeof(PhysicsMaterial)] = new Dictionary<string, PhysicsMaterial>();
                mAssetCaches[typeof(AnimationClip)] = new Dictionary<string, AnimationClip>();
                mAssetCaches[typeof(Sprite)] = new Dictionary<string, Sprite>();
            }
        }

        // 일시정지 상태
        private void OnApplicationPause()
        {
            if (mPatchDownloading)
            {
                //SaveCacheAssetManifest();
                //SaveCacheVideoManifest();
                //SaveAssetPatchHash();
            }
        }

        // 종료시 호출
        private void OnApplicationQuit()
        {
            DLogger.TLog($"AssetBundleManager:OnApplicationQuit() start");
            if (mPatchDownloading)
            {
                //SaveCacheAssetManifest();
                //SaveCacheVideoManifest();
                //SaveAssetPatchHash();
            }
            DLogger.TLog($"AssetBundleManager:OnApplicationQuit() end");
        }

        /// <summary>
        /// 에셋 번들을 클리어 한다.
        /// </summary>
	    public void Release(bool unload)
        {            
            mPatchCount = 0;
            mBundleVolume = 0;
            mBundleCount = 0;

            mDownloadCount = 0;
            mDownloadList.Clear();
            mVideoPatchData.Clear();

            mVideoBundleHashs.Clear();
            mAssetBundleHashs.Clear();

            if (unload)
            {
                //TODO : 임시로 폰트 에셋 언로드 예외처리
                AssetsObject fontsAssetObject = null;
                if (mAssetBundles.ContainsKey("fonts"))
                {
                    fontsAssetObject = mAssetBundles["fonts"];
                    mAssetBundles.Remove("fonts");
                }

                foreach (string bundlename in mAssetBundles.Keys)
                {
                    if (mAssetBundles[bundlename] != null)
                        mAssetBundles[bundlename].Unload(true);
                }
                mAssetBundles.Clear();
                mAssetInfos.Clear();

                //TODO: 임시로 폰트 에셋 언로드 예외처리
                if (fontsAssetObject != null)
                {
                    if (fontsAssetObject is AssetFromBundle)
                    {
                        var fontsAssetBundle = (fontsAssetObject as AssetFromBundle).Assetbundle;

                        var allAssetNames = fontsAssetBundle?.GetAllAssetNames();
                        foreach (var assetNamePath in allAssetNames)
                        {
                            if (!mAssetInfos.ContainsKey(assetNamePath))
                            {
                                mAssetInfos.Add(assetNamePath, new AssetInfo { mBundleName = fontsAssetBundle.name, mAssetPath = assetNamePath });
                            }
                        }
                    }
                    mAssetBundles.Add("fonts", fontsAssetObject);
                }
            }
        }

        private Object DataResourceLoad(string path, System.Type systemTypeInstanc)
        {
            string tempPath = string.Empty;

            if (IsBundle)
                tempPath = FindBundleName($"{ROOT_DATA_DIR}/{path}");
            else
                tempPath = path;

            if (string.IsNullOrEmpty(tempPath))
            {
                DLogger.Error("AssetbundleManager.DataResourceLoad() {0} Empty path.", tempPath);
                return null;
            }

            if (false == mAssetBundles.ContainsKey(tempPath))
            {
                AddAsset(tempPath);
            }

            Object assetObject = mAssetBundles[tempPath].LoadAsset($"{ROOT_DATA_DIR}/{path}", systemTypeInstanc);
            return assetObject;
        }

        private Object LocalDataResourceLoad(string path, System.Type systemTypeInstanc)
        {
            string tempPath = path;

            if (string.IsNullOrEmpty(tempPath))
            {
                DLogger.Error("AssetbundleManager.DataResourceLoad() {0} Empty Path.", tempPath);
                return null;
            }

            if (false == mAssetBundles.ContainsKey(tempPath))
            {
                AddLocalAsset(tempPath);
            }

            Object assetObject = mAssetBundles[tempPath].LoadAsset(path, systemTypeInstanc);
            return assetObject;
        }

        public T DataResourceLoad<T>(string path) where T : Object
        {
            string tempPath = string.Empty;

            if (IsBundle)
                tempPath = FindBundleName($"{ROOT_DATA_DIR}/{path}");
            else
                tempPath = path;

            if (string.IsNullOrEmpty(tempPath))
            {
                DLogger.Error("AssetbundleManager.DataResourceLoad() [{0}][{1}] Empty path.", path, tempPath);
                return null;
            }

            if (false == mAssetBundles.ContainsKey(tempPath))
            {
                AddAsset(tempPath);
            }

            T assetObject = GetCache<T>(tempPath, $"{ROOT_DATA_DIR}/{path}");

            return assetObject;
        }

        private T GetCache<T>(string tempPath, string filePath) where T : UnityEngine.Object
        {
            T assetObject = null;

            // 키 등록을 위해 소문자로 치환 한다.
            string path = filePath.ToLower();

            System.Type type = typeof(T);
            if (mAssetCaches.ContainsKey(type) &&
                mAssetCaches[type].Contains(path))
            {
                assetObject = mAssetCaches[type][path] as T;
            }
            else
            {
                if (mAssetBundles.ContainsKey(tempPath))
                {
                    // 해당 키가 등록되어 있지 않다면 새로 등록 한다.
                    assetObject = mAssetBundles[tempPath].LoadAsset(filePath, type) as T;
                }

                if (assetObject != null)
                {
                    if (tempPath == "table" || tempPath == "stageprefab")
                        return assetObject;

                    if (!mAssetCaches.ContainsKey(type))
                    {
                        mAssetCaches.Add(type, new Dictionary<string, T>());
                        DLogger.TLog($"AssetBundleManager.GetCache() : [{type}] 미등록 에셋타입 풀캐싱 신규 등록!");
                    }
                    mAssetCaches[type].Add(path, assetObject);
                }
                else
                {
                    DLogger.Error($"AssetbundleManager.GetCache() : {filePath} Resource load error!");
                }
            }

            return assetObject;
        }

        public void ClearAssetCache()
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

        public T AssetDataResourceLoad<T>(string path) where T : Object
        {
            return LocalDataResourceLoad(path, typeof(T)) as T;
        }

        public void UnLoadAsset(string path)
        {
            string bundleName = FindBundleName(path);
            if (false == mAssetBundles.ContainsKey(bundleName))
            {
                DLogger.Error("AssetbundleManager.UnLoadAsset() {0} Bundle name error!", bundleName);
                return;
            }

            mAssetBundles[bundleName].Unload(path);
        }

        public bool Contains(string path)
        {
            string bundleOrPath = string.Empty;

            if (IsBundle)
                bundleOrPath = FindBundleName($"{ROOT_DATA_DIR}/{path}");
            else
                bundleOrPath = path;

            if (string.IsNullOrEmpty(bundleOrPath))
            {
                DLogger.Error("AssetbundleManager.Contains() {0} Bundle name error!", bundleOrPath);
                
                return false;
            }

            return mAssetBundles.ContainsKey(bundleOrPath);
        }

        private string FindBundleName(string path)
        {
            path = path.ToLower();
            if (false == mAssetInfos.ContainsKey(path))
            {
                return string.Empty;
            }

            AssetInfo assetInfo = mAssetInfos[path];
            if (null == assetInfo)
            {
                return string.Empty;
            }

            return assetInfo.mBundleName;
        }


        private void AddAsset(string path)
        {
            if (false == IsBundle)
            {
                mAssetBundles.Add(path, new AssetFromResource($"{ROOT_DATA_DIR}/{path}"));
            }
        }

        private void AddLocalAsset(string path)
        {
            mAssetBundles.Add(path, new AssetFromResource(path));
        }

#if UNITY_EDITOR
        public void LoadFileAssetBundle()
        {
            string assetBundleDirectory = Application.persistentDataPath;
            string[] fullPathNames = Directory.GetFiles(assetBundleDirectory);
            string[] spltName;
            string name;
            AssetBundle bundle;

            for(int i = 0; i < fullPathNames.Length; ++i)
            {
                bundle = AssetBundle.LoadFromFile(fullPathNames[i]);                

                if (bundle != null)
                {
                    spltName = fullPathNames[i].Split('\\');
                    name = spltName[spltName.Length - 1];

                    string[] assetPathList = bundle.GetAllAssetNames();
                    for (int j = 0; j < assetPathList.Length; j++)
                    {
                        AssetInfo assetInfo = new AssetInfo();
                        assetInfo.mBundleName = bundle.name;
                        assetInfo.mAssetPath = assetPathList[j];

                        if (mAssetInfos.ContainsKey(assetInfo.mAssetPath) == false)
                        {
                            mAssetInfos.Add(assetInfo.mAssetPath, assetInfo);
                        }
                    }

                    mAssetBundles.Add(name, new AssetFromBundle(name, bundle));
                }
            }
        }
#endif
    }
}
