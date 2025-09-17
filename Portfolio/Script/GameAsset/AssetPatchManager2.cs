#define CHECK_MISSING_SCRIPT

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;

#if UNITY_EDITOR
using UnityEditor;
#endif

using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using Portfolio.Pattern;
using Portfolio.Utils;
using static Portfolio.Utils.ResourceUtils;

using Portfolio.Extension;
using Portfolio.Management;

namespace Portfolio.Bundle
{
    /// <summary>
    /// 에셋 패치 관리 클래스
    /// </summary>

    public partial class AssetBundleManager : MonoSingleton<AssetBundleManager>
    {
        private Dictionary<string, BundleHash> mVideoBundleHashs = new Dictionary<string, BundleHash>();
        private Dictionary<string, BundleHash> mAssetBundleHashs = new Dictionary<string, BundleHash>();
        private Dictionary<string, AssetBundle> mDownloadAssets = new Dictionary<string, AssetBundle>();

        private BundleManifest mBuiltVideoManifest = null;
        private BundleManifest mBuiltAssetsManifest = null;

#if !USED_LEGACY_PATCH

        /// <summary>
        /// 에셋 저장 타입
        /// </summary>
        public enum AssetCacheType
        {
            CDN = 0,
            Built = 1,
            Caching = 2,
        }

        //Where the unity Web Request saves the cached data
        public const string CACHE_FOLDER = "caches";
        private const float CONNECTING_WAIT_TIME = 3f;

        public string CachedDownloadUrl { get; private set; } = "";

        // 에셋 번들 버전
        public string CachedAssetsVersion { get; private set; } = "0";
        public ulong CachedAssetsVerCode { get; private set; } = 0L;

        /// <summary>
        /// 패치 매니페스트 체크섬 프로세스
        /// </summary>
        /// <param name="onFallback"></param>
        /// <returns></returns>
        public IEnumerator PatchChecksumProcess()
        {
            // 캐싱 가능 상태 대기
            DLogger.TLog("에셋번들 패치 데이터 CachingReady 체크...");
            yield return WaitCachingReady();

            mVideoBundleHashs.ClearIfNotEmpty();
            mAssetBundleHashs.ClearIfNotEmpty();

            DLogger.TLog("에셋번들 매니페스트 체크썸 시작...");

            // 에셋 매니페스트 로드(체크썸)
            yield return LoadAssetsManifest();

            DLogger.TLog("비디오 매니페스트 체크썸 시작...");

            // 비디오 클립 매니페스트 로드(체크썸)
            //yield return LoadVideoManifest();

            DLogger.TLog("패치데이터 매니페스트 체크썸 완료...");

            // 패치에셋 용량설정
            var assetBundleHashs = new List<BundleHash>();
            {
                assetBundleHashs.AddRange(mAssetBundleHashs.Values.ToList());
                assetBundleHashs.AddRange(mVideoBundleHashs.Values.ToList());

                mPatchCount = 0;
                mBundleCount = assetBundleHashs.Count;

                foreach (var bundleHash in assetBundleHashs)
                {
                    if (!bundleHash.loaded)
                    {
                        var downloadSize = bundleHash.size;

                        mBundleVolume += downloadSize;
                        AddDownloadData(bundleHash.name, (int)downloadSize);
                    }
                }
            }

            DLogger.TLog($"패치데이터 매니페스트 체크썸 완료...번들개수[{mBundleCount}]");
        }

        // AssetPatchDownload
        /// <summary>
        /// 에셋 번들 패치 프로세스
        /// </summary>
        /// <param name="onComplete"></param>SetProgressGroupShow
        /// <param name="onFallback"></param>
        /// <returns></returns>
        public IEnumerator PatchAssetDownloadProcess(UnityAction<int> onFallback)
        {
            // 에셋번들 매니페스트 유효성 체크
            if (mAssetBundleHashs.IsNullOrEmpty())
            {
                onFallback?.Invoke(100000076);
                yield break;
            }

            DLogger.TLog("에셋번들 패치 프로세스 시작...");

            mDownloadAssets.ClearIfNotEmpty();

            if (IsConnectInternet())
            {
                //캐시가 유효한 경우 새 캐시에 쓰기 위한 현재 캐시를 설정
                var addCache = AddAssetCache(CachedAssetsVersion, true);

                //int downloadAttemptNumber = 0;
                //int downloadAttemptMaxNumber = 1;

                var downloadRequestHashs = new List<BundleHash>();
                mAssetBundleHashs.Values.ToList().ForEach((x) =>
                {
                    if (x.loaded == false)
                    {
                        downloadRequestHashs.Add(x);
                    }
                });

                int downError = 0;
                string bundleName;

                AssetBundle assetBundle = null;
                BundleHash bundleHash = null;

                // CDN 및 캐싱 폴백된 에셋번들 로드
                var enumerator = downloadRequestHashs.GetEnumerator();
                var isMoveNext = enumerator.MoveNext();
                while (isMoveNext)
                {
                    bundleHash = enumerator.Current;
                    bundleName = bundleHash.name;

                    downError = 0;
                    assetBundle = null;

                    var hash = Hash128.Parse(bundleHash.hashCode);

                    // 번들 다운로드(caching)
                    yield return LoadBundleFromCacheOrDownload(bundleName, hash, 0, (error, loadedBundle) =>
                    {
                        downError = error;
                        assetBundle = loadedBundle;
                        //if (assetBundle == null)
                        //{
                        //    DLogger.Error($"에셋번들 다운로드(caching) 에러발생![{downError}][{bundleName}]");

                        //    // 다운로드 재시도 횟수 카운팅
                        //    downloadAttemptNumber++;
                        //}
                    },
                    (progress) =>
                    {
                        // 다운로드 진행 정보 갱신
                        LoadingProgressCallBack(bundleName, mPatchCount, mDownloadList.Count, progress);
                    });

                    // 번들 다운로드 에러발생 시에 재시도 요청
                    if (assetBundle == null)
                    {
                        DLogger.Error($"에셋번들 다운로드(caching) 에러발생![{bundleName}]");

                        // 다운로드 재요청 팝업 출력
                        yield return WaitDownloadRetryPopup(null);
                        yield return null;

                        continue;

                        //// TODO: 패치 번들이면 다운로드 에러 폴백 처리(재연결시도)
                        //if (downloadAttemptNumber <= downloadAttemptMaxNumber)
                        //{
                        //    bool downloadContinue = false;

                        //    yield return WaitWhileConnectingNetwork(CONNECTING_WAIT_TIME, (connected) => downloadContinue = connected);
                        //    // 재연결된 상태이면 다시 받기
                        //    if (downloadContinue)
                        //    {
                        //        DLogger.Error($"에셋번들 다운로드(caching) 다운로드에 실패하여 재요청을 시도 합니다![{downloadAttemptNumber}/{downloadAttemptMaxNumber}][{bundleName}]");
                        //        continue;
                        //    }
                        //}
                        //// 에러 폴백 핸들링
                        //onFallback?.Invoke(downError);
                        //break;
                    }

                    // 다운 리스트에 담아놓고 병합하는 시점에 컨테이너에 던져주기
                    mDownloadAssets.Add(bundleName, assetBundle);

                    //downloadAttemptNumber = 0;

                    // 캐싱처리 플러그인 적용
                    bundleHash.cache = (byte)AssetCacheType.Caching;
                    bundleHash.loaded = true;

                    // 로딩 화면에 로드된 파일 카운트 출력
                    yield return null;

                    isMoveNext = enumerator.MoveNext();
                }

                yield return null;
            }
        }

        // AssetPatchDownload
        /// <summary>
        /// 에셋 번들 패치 프로세스
        /// </summary>
        /// <param name="onComplete"></param>
        /// <param name="onFallback"></param>
        /// <returns></returns>
        public IEnumerator PatchAssetPreloadProcess(UnityAction<int, int> onComplete, UnityAction<int> onFallback)
        {
            // 에셋번들 매니페스트 유효성 체크
            if (mAssetBundleHashs.IsNullOrEmpty())
            {
                onFallback?.Invoke(100000076);
                yield break;
            }

            mPatchCount = 0;

            DLogger.TLog("에셋번들 프리로딩 프로세스 시작...");

            // 다운로드 진행 정보 초기화
            LoadingProgressGroupShow(false);
            yield return null;

            // 다운로딩에 실패한 캐싱 에셋 존재시 빌트 에셋으로 폴백처리
            if (CheckCachedAssetsFallback())
            {
                // 다운로드 에셋 언로드
                if (!mDownloadAssets.IsNullOrEmpty())
                {
                    foreach (var downloadAsset in mDownloadAssets)
                    {
                        downloadAsset.Value?.Unload(true);
                    }
                    mDownloadAssets.Clear();
                }

                yield return null;

                AsyncOperation asyncOperation = Resources.UnloadUnusedAssets();
                while (!asyncOperation.isDone) { yield return null; }

                mAssetBundleHashs.ClearIfNotEmpty();
                mBuiltAssetsManifest.ChecksumHash(mAssetBundleHashs);

                DLogger.Error("다운로드(캐싱된) 실패한 에셋이 존재하여 빌트 에셋으로 폴백처리!");
            }

            string bundleName;
            AssetCacheType bundleCache;
            BundleHash bundleHash;
            AssetBundleCreateRequest assetBundleCreateRequest = null;
            AssetBundle assetBundle = null;

            int errorCode = 0;
            bool hasFallback = false;
            foreach (var bundleAsset in mAssetBundleHashs)
            {
                errorCode = 0;
                assetBundle = null;

                bundleName = bundleAsset.Key;
                bundleHash = bundleAsset.Value;
                bundleCache = (AssetCacheType)bundleAsset.Value.cache;

                if (mAssetBundles.ContainsKey(bundleName))
                {
                    mPatchCount++;
                    continue;
                }
                else if (mDownloadAssets.ContainsKey(bundleName))
                {
                    // 다운로드 번들로 대체
                    assetBundle = mDownloadAssets[bundleName];
                }
                else
                {
                    // 빌트인 번들 로드
                    if (bundleCache == AssetCacheType.Built)
                    {
                        // 번들 씽크 데이터가 null 인지 체크
                        assetBundleCreateRequest = LoadBundleFromFileSync(bundleName);
                        if (assetBundleCreateRequest == null)
                        {
                            errorCode = 100000076;
                            DLogger.Error($"빌트인 에셋번들 로드 에러발생![{errorCode}][{bundleName}]");
                        }

                        // 번들 씽크 데이터가 다 받았는지 체크
                        yield return new WaitUntil(() =>
                        {
                            return assetBundleCreateRequest.isDone;
                        });

                        // 번들이 널이면 안되는 오류 발생!
                        assetBundle = assetBundleCreateRequest.assetBundle;
                        if (assetBundle == null)
                        {
                            errorCode = 100000076;
                            DLogger.Error($"빌트인 에셋번들 로드 에러발생![{errorCode}][{bundleName}]");
                        }
                    }
                    // 캐싱(스토리지) 번들로드
                    else if (bundleCache == AssetCacheType.Caching)
                    {
                        var hash = Hash128.Parse(bundleHash.hashCode);

                        yield return LoadBundleFromCacheOrDownload(bundleName, hash, 0, (error, loadedBundle) =>
                        {
                            if (loadedBundle == null)
                            {
                                errorCode = error;
                                DLogger.Error($"캐싱된 에셋번들 로드 에러발생![{errorCode}][{bundleName}]");
                            }
                            else
                            {
                                assetBundle = loadedBundle;
                            }
                        },
                        (progress) =>
                        {
                            // 다운로드 진행 정보 갱신
                            //LoadingProgressCallBack(bundleName, mPatchCount, mDownloadList.Count, progress);
                        });
                    }
                }

                // 로드 에러 폴백 처리
                if (assetBundle == null)
                {
                    hasFallback = true;
                    break;
                }
                else
                {
                    // 로드된 번들 등록
                    var allAssetNames = assetBundle.GetAllAssetNames();
                    foreach (var assetNamePath in allAssetNames)
                    {
                        if (!mAssetInfos.ContainsKey(assetNamePath))
                        {
                            mAssetInfos.Add(assetNamePath, new AssetInfo { mBundleName = assetBundle.name, mAssetPath = assetNamePath });
                        }
                    }

                    mAssetBundles.Add(bundleName, new AssetFromBundle(bundleName, assetBundle));

                    DLogger.TLog($"[{bundleName}] 에셋번들 데이터가 [{bundleCache}] 경로에서 로드되었습니다.");

                    // 로딩 화면에 로드된 파일 카운트 출력
                }
                yield return null;
            }

            mDownloadAssets.ClearIfNotEmpty();
            DLogger.TLog("에셋번들 프리로딩 프로세스 종료!");

            // 번들 로드 에러 콜백 처리
            if (hasFallback)
            {
                onFallback?.Invoke(errorCode);
            }
            else
            {
                onComplete?.Invoke(mPatchCount, mBundleCount);
            }
        }

        // MoviePatchDownload
        /// <summary>
        /// 비디오 번들 패치 프로세스
        /// </summary>
        /// <param name="onComplete"></param>
        /// <param name="onFallback"></param>
        /// <returns></returns>
        public IEnumerator PatchVideoDownloadProcess(UnityAction<int> onFallback)
        {
            // 에셋번들 매니페스트 유효성 체크
            if (mVideoBundleHashs.IsNullOrEmpty())
            {
                onFallback?.Invoke(100000076);
                yield break;
            }

            // 비디오 URL 받아오기
            var dirPath = Path.Combine(VIDEO_DIR, mBuiltVideoManifest.mBundleVersion);
            var downloadURL = "URL";

            DLogger.TLog($"비디오 데이터 패치 프로세스 시작![{downloadURL}]");

            bool isDownloadError = false;
            string bundleName;
            BundleHash bundleHash;

            //int downloadAttemptNumber = 0;
            //int downloadAttemptMaxNumber = 1;

            var downloadRequestHashs = new List<BundleHash>();
            mVideoBundleHashs.Values.ToList().ForEach((x) =>
            {
                if (x.loaded == false)
                {
                    downloadRequestHashs.Add(x);
                }
            });

            var enumerator = downloadRequestHashs.GetEnumerator();

            bool isMoveNext = enumerator.MoveNext();
            while (isMoveNext)
            {
                bundleHash = enumerator.Current;
                bundleName = bundleHash.name;
                isDownloadError = false;

                LoadingProgressCallBack(bundleName, mPatchCount, mDownloadList.Count, 0f);

                // 온라인 모드 상태에서만 다운로드 처리
                if (IsConnectInternet() && !downloadURL.IsNullOrEmpty())
                {
                    // 스토리지에서 클립을 다운로드
                    var url = Path.Combine(downloadURL, bundleName);
                    yield return DownloadAssetFromCDN(url, (error, downloadHandler) =>
                    {
                        if (downloadHandler != null)
                        {
                            // 비디오 클립 캐싱 폴더 생성
                            AddVideoCache(bundleHash, downloadHandler);
                        }
                        else
                        {
                            isDownloadError = true;

                            // 다운로드 재시도 횟수 카운팅
                            //downError = error;
                            //downloadAttemptNumber++;
                        }
                    },
                    (progress) =>
                    {
                        //로딩 화면에 다운로드 사이즈 보여주는 함수
                        LoadingProgressCallBack(bundleName, mPatchCount, mDownloadList.Count, progress);
                    });

                    // 다운로드 에러 폴백 핸들링
                    //if (downError > 0)
                    if (isDownloadError)
                    {
                        DLogger.Error($"비디오 데이터 다운로드에 실패 했습니다! [{url}]");

                        // 다운로드 재요청 팝업 출력
                        yield return WaitDownloadRetryPopup(null);
                        yield return null;

                        continue;

                        //// 패치 번들이면 다운로드 에러 폴백 처리(재연결시도)
                        //if (downloadAttemptNumber <= downloadAttemptMaxNumber)
                        //{
                        //    bool downloadContinue = false;

                        //    yield return WaitWhileConnectingNetwork(CONNECTING_WAIT_TIME, (connected) => downloadContinue = connected);
                        //    // 재연결된 상태이면 다시 받기
                        //    if (downloadContinue)
                        //    {
                        //        DLogger.Error($"비디오 데이터 다운로드에 실패하여 재요청을 시도 합니다![{downloadAttemptNumber}/{downloadAttemptMaxNumber}][{url}]");
                        //        continue;
                        //    }
                        //}
                    }
                }

                // 로딩에 실패한 비디오는 매칭가능한 빌트인 데이터로 대체한다.
                if (!bundleHash.loaded)
                {
                    if (mBuiltVideoManifest.CopyBundleHashFromName(bundleHash))
                    {
                        DLogger.Error($"로딩에 실패한 비디오를 빌트인 비디오 데이터로 대체합니다! [{bundleName}]");
                    }
                    else
                    {
                        DLogger.Error($"로딩에 실패한 비디오 데이터가 존재합니다! [{bundleName}]");
                    }
                    onFallback?.Invoke(100000076);
                }

                //downloadAttemptNumber = 0;

                // 로딩 화면에 로드된 파일 카운트 출력
                yield return null;

                isMoveNext = enumerator.MoveNext();
            }

            DLogger.TLog("비디오 데이터 패치 프로세스 종료!");
            yield return null;
        }

        /// <summary>
        /// 로컬(빌트인) 경로에서 에셋번들을 불러온다.
        /// </summary>
        /// <param name="path"></param>
        private AssetBundle LoadBundleFromFile(string name)
        {
            var fullPath = Path.Combine(Application.streamingAssetsPath, BUILT_ASSETS_DIR, name);

#if !UNITY_EDITOR && UNITY_ANDROID

            // ANDROID는 압축 팩킹되어 파일 존재 유무 체크를 스킵한다.
#else
            if (!File.Exists(fullPath))
            {
                DLogger.Error($"에셋번들 데이터가 빌트인 리소스에 존재 하지않아 불러오기에 실패 했습니다![{fullPath}]");
                return null;
            }
#endif
            var assetBundle = AssetBundle.LoadFromFile(fullPath);
            if (assetBundle == null)
            {
                DLogger.Error($"에셋번들 데이터가 빌트인 리소스에 존재 하지않아 불러오기에 실패 했습니다![{fullPath}]");
            }
            return assetBundle;
        }

        /// <summary>
        /// 로컬(빌트인) 경로에서 에셋번들을 불러온다.
        /// </summary>
        /// <param name="path"></param>
        private AssetBundleCreateRequest LoadBundleFromFileSync(string name)
        {
            var fullPath = Path.Combine(Application.streamingAssetsPath, BUILT_ASSETS_DIR, name);

#if !UNITY_EDITOR && UNITY_ANDROID

            // ANDROID는 압축 팩킹되어 파일 존재 유무 체크를 스킵한다.
#else
            if (!File.Exists(fullPath))
            {
                DLogger.Error($"에셋번들 데이터가 빌트인 리소스에 존재 하지않아 불러오기에 실패 했습니다![{fullPath}]");
                return null;
            }
#endif
            return AssetBundle.LoadFromFileAsync(fullPath);
        }

        /// <summary>
        /// 불러오기 실패한 캐싱 에셋 존재시 폴백처리
        /// </summary>
        private bool CheckCachedAssetsFallback()
        {
            bool isCachedFallback = false;
            // 무효한 에셋 데이터가 존재하면 빌트 에셋으로 폴백처리
            if (mAssetBundleHashs.IsNullOrEmpty() ||
                mAssetBundleHashs.Any(c => (!c.Value.loaded)))
            {
                isCachedFallback = true;
            }
            return isCachedFallback;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="version"></param>
        /// <returns></returns>
        private Cache AddAssetCache(string version, bool writing)
        {
            //create cache folder
            string sDirPath = Path.Combine(Application.persistentDataPath, CACHE_FOLDER, version);
            //string sDirPath = Application.persistentDataPath + Path.AltDirectorySeparatorChar + CACHE_FOLDER + Path.AltDirectorySeparatorChar + version;
            if (!Directory.Exists(sDirPath))
            {
                Directory.CreateDirectory(sDirPath);
            }
            //Add cache folder
            Cache newCache = Caching.GetCacheByPath(sDirPath);
            if (!newCache.valid)
            {
                newCache = Caching.AddCache(sDirPath);
            }
            //Set current cache for writing to the new cache if the cache is valid
            if (writing && newCache.valid)
            {
                Caching.currentCacheForWriting = newCache;
            }
            return newCache;
        }

        /// <summary>
        /// 비디오 클립 캐싱 폴더 생성
        /// </summary>
        /// <param name="version"></param>
        /// <returns></returns>
        private bool AddVideoCache(BundleHash bundleHash, DownloadHandler downloadHandler)
        {
            bool successed = false;

            //create video folder
            //string sDirPath = Application.persistentDataPath + Path.AltDirectorySeparatorChar + CACHE_FOLDER + Path.AltDirectorySeparatorChar + VIDEO_FOLDER;
            string dirPath = Path.Combine(Application.persistentDataPath, VIDEO_DIR);
            if (Directory.Exists(dirPath))
            {
                successed = true;
            }
            else
            {
                var dirInfo = Directory.CreateDirectory(dirPath);
                if (dirInfo != null)
                {
                    successed = dirInfo.Exists;
                }
            }

            var filePath = Path.Combine(dirPath, bundleHash.name);

            // 파일 입출력을 통해 받아온 에셋을 저장하는 과정
            if (successed)
            {
                bundleHash.cache = (byte)AssetCacheType.Caching;
                bundleHash.loaded = true;
                File.WriteAllBytes(filePath, downloadHandler.data);

                DLogger.TLog($"비디오 데이터가 캐싱 처리 되었습니다![{filePath}]");
            }
            else
            {
                DLogger.Error($"비디오 데이터가 캐싱 처리에 실패했습니다![{filePath}]");
            }

            return successed;
        }

        /// <summary>
        ///
        /// <param name="version"></param>
        /// </summary>
        private bool ClearAssetCache(string version)
        {
            bool success = false;

            //string sDirPath = Application.persistentDataPath + Path.AltDirectorySeparatorChar + CACHE_FOLDER + Path.AltDirectorySeparatorChar + version;
            string sDirPath = Path.Combine(Application.persistentDataPath, CACHE_FOLDER, version);
            if (Directory.Exists(sDirPath))
            {
                //Add cache folder
                Cache expireCache = Caching.GetCacheByPath(sDirPath);
                if (!expireCache.valid)
                {
                    expireCache = Caching.AddCache(sDirPath);
                }

                if (expireCache.valid && expireCache.ClearCache())
                {
                    Caching.RemoveCache(expireCache);

                    Directory.Delete(sDirPath, true);
                    success = true;

                    DLogger.TLog($"만료된 캐싱번들 데이터를 삭제 완료.[캐싱경로:{sDirPath}]");
                }
            }
            return success;
        }

        /// <summary>
        /// 비디오 캐싱 데이터 제거
        /// <param name="version"></param>
        /// </summary>
        private bool DeleteVideoCache(string version)
        {
            bool success = false;

            //string sDirPath = Application.persistentDataPath + Path.AltDirectorySeparatorChar + CACHE_FOLDER + Path.AltDirectorySeparatorChar + VIDEO_DIR;
            string sDirPath = Path.Combine(Application.persistentDataPath, VIDEO_DIR);
            if (Directory.Exists(sDirPath))
            {
                string[] files = Directory.GetFiles(sDirPath);
                if (files.IsAny())
                {
                    foreach (string file in files)
                    {
                        File.Delete(file);
                    }
                }
                success = true;
            }
            return success;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="fallbackHash"></param>
        /// <returns></returns>
        private IEnumerator ClearAssetsCache(BundleHash fallbackHash)
        {
            yield return WaitCachingReady();

            // TODO : PlatformUrl 가져올려면 IsConnectNetwork() 상태 체크 필요
            if (!CachedDownloadUrl.IsNullOrEmpty())
            {
                var url = Path.Combine(CachedDownloadUrl, fallbackHash.name);
                var hash = Hash128.Parse(fallbackHash.hashCode);

                fallbackHash.cache = (byte)AssetCacheType.CDN;
                fallbackHash.loaded = false;
                // AssetBundle이 캐시되었는지 확인하여
                // 지정된 버전의 AssetBundle 제거
                if (Caching.IsVersionCached(url, hash))
                {
                    Caching.ClearCachedVersion(fallbackHash.name, Hash128.Parse(fallbackHash.hashCode));
                }
            }
        }

        /// <summary>
        /// 에셋 번들 다운로드(캐싱처리)
        /// </summary>
        /// <param name="updateCallback"></param>
        /// <param name="onFallback"></param>
        /// <returns></returns>
        //public IEnumerator DownloadAssetBundles(UnityAction<int> onFallback)
        //{
        //    int downError = 0;
        //    string bundleName;

        //    AssetBundle assetBundle = null;
        //    BundleHash bundleHash;
        //    AssetCacheType bundleCache = AssetCacheType.Built;

        //    //캐시가 유효한 경우 새 캐시에 쓰기 위한 현재 캐시를 설정
        //    var addCache = AddAssetCache(CachedAssetsVersion, true);

        //    int downloadAttemptNumber = 0;
        //    int downloadAttemptMaxNumber = 1;

        //    // CDN 및 캐싱 폴백된 에셋번들 로드
        //    // TODO : 향후 버전별 캐싱 버전(폴더)로 지정해야한다.
        //    var enumerator = mAssetBundleHashs.GetEnumerator();

        //    var isMoveNext = enumerator.MoveNext();
        //    while (isMoveNext)
        //    {
        //        var patchAsset = enumerator.Current;

        //        downError = 0;
        //        assetBundle = null;

        //        bundleName = patchAsset.Key;
        //        bundleHash = patchAsset.Value;

        //        // 다운로드 완료상태 체크
        //        bundleCache = (AssetCacheType)bundleHash.cache;
        //        if (bundleHash.loaded == false && bundleCache != AssetCacheType.Built)
        //        {
        //            var hash = Hash128.Parse(bundleHash.hashCode);

        //            // 번들 다운로드(caching)
        //            yield return LoadBundleFromCacheOrDownload(bundleName, hash, 0, (error, loadedBundle) =>
        //            {
        //                downError = error;

        //                assetBundle = loadedBundle;
        //                if (assetBundle == null)
        //                {
        //                    DLogger.Error($"AssetPatchManager.DownloadAssetBundles() : 에셋번들 다운로드(caching) 에러발생![{downError}][{bundleName}]");

        //                    // TODO: 다운로드 재시도 횟수 카운팅
        //                    downloadAttemptNumber++;
        //                }
        //            },
        //            (progress) =>
        //            {
        //                // 다운로드 진행 정보 갱신
        //                LoadingProgressCallBack(bundleName, mPatchCount, mDownloadList.Count, progress);
        //            });

        //            // 번들 널참조 체크
        //            if (assetBundle == null)
        //            {
        //                // TODO: 패치 번들이면 다운로드 에러 폴백 처리(재연결시도)
        //                if (downloadAttemptNumber <= downloadAttemptMaxNumber)
        //                {
        //                    bool downloadContinue = false;

        //                    yield return WaitWhileConnectingNetwork(CONNECTING_WAIT_TIME, (connected) => downloadContinue = connected);
        //                    // 재연결된 상태이면 다시 받기
        //                    if (downloadContinue)
        //                    {
        //                        DLogger.Error($"AssetPatchManager.DownloadAssetBundles() : 에셋번들 다운로드(caching) 다운로드에 실패하여 재요청을 시도 합니다![{downloadAttemptNumber}/{downloadAttemptMaxNumber}][{bundleName}]");
        //                        continue;
        //                    }
        //                }
        //                // 에러 폴백 핸들링
        //                onFallback?.Invoke(downError);
        //                break;
        //            }

        //            // TODO: 받아놓은 에셋번들 해제 시키지 않고
        //            // 리스트에 담아놓고 컨테이너에 던져주기
        //            assetBundle.Unload(true);
        //            downloadAttemptNumber = 0;

        //            // 캐싱처리 플러그인 적용
        //            bundleHash.cache = (byte)AssetCacheType.Caching;
        //            bundleHash.loaded = true;
        //        }
        //        // 로딩 화면에 로드된 파일 카운트 출력
        //        //LoadingFileCountCallBack(bundleName);
        //        UIFullLoading.SetDownloadProgress(++mPatchCount, mAssetBundleHashs.Count, 1f);
        //        yield return null;

        //        isMoveNext = enumerator.MoveNext();
        //    }

        //    mPatchCount = mAssetBundleHashs.Count;
        //    UIFullLoading.SetDownloadProgress(mPatchCount, mAssetBundleHashs.Count, 1f);
        //    yield return null;
        //}

        /// <summary>
        /// 캐싱된 에셋번들 매니페스트 저장
        /// </summary>
        private void WriteAssetCachedManifest(string name, string url, BundleManifest cacheManifest)
        {
            if (IsConnectInternet() == false)
            {
                return;
            }

            // 저장 가능한 데이터 존재 체크
            if (cacheManifest != null)
            {
                // 캐싱용 패치 URL 저장
                if (!url.IsNullOrEmpty())
                {
                    cacheManifest.mDownloadUrl = url;
                }

                // 매니페스트 저장
                string filePath = ToCacheAssetsPath(name/*"assetcached.txt"*/);

                FileInfo manifestInfo = new FileInfo(filePath);
                using (StreamWriter streamWriter = manifestInfo.CreateText())
                {
                    streamWriter.Write(JsonUtility.ToJson(cacheManifest));
                    streamWriter.Close();
                }

                DLogger.TLog($"AssetPatchManager.WriteAssetCachedManifest(): 캐싱된 매니페스트 저장완료.[{filePath}]");
            }
        }

        /// <summary>
        /// 내장된 에셋 매니페스트 가져오기
        /// </summary>
        /// <returns></returns>
        private BundleManifest LoadManifestFromFile(string path, string name)
        {
            var manifestPath = ResourceUtils.ToStreamingAssetsPath(Path.Combine(path, name));

            DLogger.TLog($"빌트인 에셋번들 매니페스트 데이터를 불러오기 시작.[{manifestPath}]");

            BundleManifest manifestFile = null;

#if !UNITY_EDITOR && UNITY_ANDROID

            // ANDROID는 빌트인 데이터가 압축팩킹되어 스트리밍으로 가져온다.
            var wwwfile = new WWW(manifestPath);
            while (!wwwfile.isDone) { }

            if (wwwfile.error.IsNullOrEmpty() && !wwwfile.text.IsNullOrEmpty())
            {
                manifestFile = JsonUtility.FromJson<BundleManifest>(wwwfile.text);
            }

#else
            // 매니페스트 파일 유효성 체크
            if (File.Exists(manifestPath))
            {
                // 매니페스트 가져오기
                manifestFile = JsonUtility.FromJson<BundleManifest>(File.ReadAllText(manifestPath));
            }
#endif

            if (manifestFile != null)
            {
                // cache 플러그 강제 설정
                manifestFile.mBuildHash.ForEach(x =>
                {
                    x.cache = (byte)AssetCacheType.Built;
                    x.loaded = true;
                });

                DLogger.TLog("빌트인 에셋번들 매니페스트 데이터를 불러오기 완료.");
            }
            else
            {
                DLogger.Error($"빌트인 에셋번들 매니페스트 데이터를 불러오기 실패!");
            }

            return manifestFile;
        }

        /// <summary>
        /// 캐싱된 에셋 매니페스트 가져오기
        /// </summary>
        /// <returns></returns>
        private BundleManifest LoadAssetManifestFromCache(string name)
        {
            var manifestPath = ResourceUtils.ToCacheAssetsPath(name);

            DLogger.TLog($"캐싱된 에셋번들 매니페스트 데이터를 불러오기 시작.[{manifestPath}]");

            // 매니페스트 파일 유효성 체크
            if (!File.Exists(manifestPath))
            {
                DLogger.Error("캐싱된 에셋번들 매니페스트 데이터를 불러오기 실패.[메니페스트 파일을 찾을 수 없음]");
                return null;
            }

            // 매니페스트 가져오기
            var manifest = JsonUtility.FromJson<BundleManifest>(File.ReadAllText(manifestPath));
            if (manifest == null)
            {
                DLogger.Error("캐싱된 에셋번들 매니페스트 데이터를 불러오기 실패.[메니페스트 파일 로딩 에러]");
                return null;
            }

            DLogger.TLog($"캐싱된 에셋번들 매니페스트 데이터를 불러오기 완료.[1013]]");

            // 캐싱된 번들이 만료되었으면 모든 캐싱된 AssetBundle 콘텐츠 제거
            var newCachedVerCode = CachedAssetsVerCode;
            if (manifest.IsExpiration(newCachedVerCode))
            {
                DLogger.TLog($"만료된 캐싱번들 데이터를 삭제 합니다.[만료버전:{manifest.mBundleVersion} > {CachedAssetsVersion}]");

                // 캐싱 데이터 제거 및 매니페스트 제거
                ClearAssetCache(manifest.mBundleVersion);

                manifest = null;
                File.Delete(manifestPath);

                // 신버전으로 현재 캐시를 설정
                AddAssetCache(CachedAssetsVersion, true);
            }
            else
            {
                //캐시가 유효한 경우 새 캐시에 쓰기 위한 현재 캐시를 설정
                AddAssetCache(manifest.mBundleVersion, true);

                // 기존 캐시 데이터 유효성 검사
                foreach (var bundleHash in manifest.mBuildHash)
                {
                    Hash128 hashCode = Hash128.Parse(bundleHash.hashCode);

                    //Get all the cached versions
                    //List<Hash128> listOfCachedVersions = new List<Hash128>();
                    //Caching.GetCachedVersions(bundleHash.name, listOfCachedVersions);
                    //bool isCached = listOfCachedVersions.Exists(x => (x.Equals(hashCode) && x.isValid));

                    bool isCached = Caching.IsVersionCached(new CachedAssetBundle(bundleHash.name, hashCode));
                    if (isCached)
                    {
                        bundleHash.cache = (byte)AssetCacheType.Caching;
                        bundleHash.loaded = true;
                    }
                    else
                    {
                        bundleHash.cache = (byte)AssetCacheType.CDN;
                        bundleHash.loaded = false; // missing 데이터 다운로드 요청
                    }
                }
            }
            return manifest;
        }

        /// <summary>
        /// 캐싱된 비디오 매니페스트 가져오기
        /// </summary>
        /// <returns></returns>
        private BundleManifest LoadVideoManifestFromCache(string name, ulong versionCode)
        {
            var manifestPath = ResourceUtils.ToCacheAssetsPath(name);

            // 매니페스트 파일 유효성 체크
            if (!File.Exists(manifestPath))
            {
                return null;
            }
            // 매니페스트 가져오기
            var manifest = JsonUtility.FromJson<BundleManifest>(File.ReadAllText(manifestPath));
            if (manifest == null)
            {
                DLogger.Error($"캐싱된 매니페스트 파일을 로드할 수 없습니다! [{manifestPath}]");
                return null;
            }

            var bundleVersion = manifest.mBundleVersion;
            // 캐싱된 번들이 만료되었으면 모든 캐싱된 AssetBundle 콘텐츠 제거
            if (manifest.IsExpiration(versionCode))
            {
                manifest = null;
                // 캐싱 데이터 제거 및 매니페스트 제거
                if (DeleteVideoCache(bundleVersion))
                {
                    DLogger.TLog($"[{bundleVersion}]버전의 캐싱된 비디오 데이터를 모두 제거 하였습니다!");
                }
                File.Delete(manifestPath);
            }
            else
            {
                // 기존 캐시 데이터 유효성 검사
                foreach (var bundleHash in manifest.mBuildHash)
                {
                    //var sDirPath = Path.Combine(Application.persistentDataPath, CACHE_FOLDER, VIDEO_DIR);
                    var sDirPath = Path.Combine(Application.persistentDataPath, VIDEO_DIR);
                    if (Directory.Exists(sDirPath))
                    {
                        //var filePath = $"{sDirPath}/{bundleHash.name}";
                        var filePath = Path.Combine(sDirPath, bundleHash.name);
                        if (File.Exists(filePath))
                        {
                            bundleHash.cache = (byte)AssetCacheType.Caching;
                            bundleHash.loaded = true;
                        }
                        else
                        {
                            bundleHash.cache = (byte)AssetCacheType.CDN;
                            bundleHash.loaded = false; // missing 데이터 다운로드 요청
                        }
                    }
                }
            }
            return manifest;
        }

        /// <summary>
        /// 에셋 매니페스트 다운로드 루틴
        /// </summary>
        /// <param name="url"></param>
        /// <param name="retry"></param>
        /// <param name="onCompleted"></param>
        /// <returns></returns>
        private IEnumerator DownloadAssetsManifest(string url, bool retry, UnityAction<BundleManifest> onCompleted)
        {
            BundleManifest manifest = null;

            while (IsConnectInternet())
            {
                manifest = null;
                DLogger.TLog($"AssetPatchManager.DownloadAssetsManifest() : 에셋 버들 매니페스트 데이터 다운로드 시작! [{url}]");

                // 스토리지에서 번들 매니페스트를 다운 받는다.
                yield return DownloadAssetFromCDN(url, (error, downloadHandler) =>
                {
                    if (downloadHandler != null)
                    {
                        manifest = JsonUtility.FromJson<BundleManifest>(downloadHandler.text);
                    }
                });

                if (manifest != null || retry == false)
                {
                    break;
                }

                // 재요청 팝업 출력
                yield return WaitDownloadRetryPopup(null);
                yield return null;
            }

            onCompleted?.Invoke(manifest);
        }

        /// <summary>
        /// 다운로드 재시도 팝업 출력
        /// </summary>
        /// <param name="onConfirm"></param>
        /// <returns></returns>
        private IEnumerator WaitDownloadRetryPopup(UnityAction onConfirm)
        {
            bool isConfirm = false;

            yield return new WaitWhile(() =>
            {
                return !isConfirm;
            });

            onConfirm?.Invoke();
        }

        /// <summary>
        /// 에셋 매니페스트 가져오기
        /// </summary>
        /// <param name="onFallback"></param>
        /// <returns></returns>
        private IEnumerator LoadAssetsManifest()
        {
            string GetPatchVersionUrl = "GetPatchVersionUrl";

            // 내장된 에셋 매니페스트 가져오기
            mBuiltAssetsManifest = LoadManifestFromFile(BUILT_ASSETS_DIR, "version.txt");
            if (mBuiltAssetsManifest != null)
            {
                // 캐싱된 에셋 정보 설정
                CachedAssetsVersion = mBuiltAssetsManifest.mBundleVersion;
                CachedAssetsVerCode = mBuiltAssetsManifest.ToVersionCode();
                // 등록된 빌드 해쉬 체크썸
                mBuiltAssetsManifest.ChecksumHash(mAssetBundleHashs);
            }

            // 캐싱된 번들 해쉬정보 비교 취합
            var cachedManifest = LoadAssetManifestFromCache("assetcached.txt");

            // 네트워크 모드에서만 스토리지 에셋 매니페스트 등록
            yield return DownloadAssetsManifest(GetPatchVersionUrl, true, (cdnManifest) =>
            {
                // 다운받은 스토리지 에셋 매니페스트 등록
                if (cdnManifest != null)
                {
                    // 캐싱된 에셋 정보 설정
                    CachedAssetsVersion = cdnManifest.mBundleVersion;
                    CachedAssetsVerCode = cdnManifest.ToVersionCode();
                    CachedDownloadUrl = GetPatchVersionUrl;

                    var cache = (byte)AssetCacheType.CDN;
                    cdnManifest.mBuildHash.ForEach(x => x.cache = cache);
                    //cdnManifest.mBuildHash.ForEach(x => { x.cache = cache; x.hashCode = "123"; });

                    // 캐싱 메니페스트 파일 저장
                    WriteAssetCachedManifest("assetcached.txt", CachedDownloadUrl, cdnManifest);

                    // 매니페스트 체크썸
                    cdnManifest.ChecksumHash(mAssetBundleHashs);

                    // 캐싱 데이터의 버전 코드가 동일하다면 캐싱 가능한 번들에 한하여 병합
                    if (cachedManifest != null && cachedManifest.mBundleVersion.Equals(CachedAssetsVersion))
                    {
                        cachedManifest.ChangeCacheHash(mAssetBundleHashs);
                    }
                }
                else
                {
                    if (cachedManifest != null)
                    {
                        // 캐싱된 에셋 정보 설정
                        CachedAssetsVersion = cachedManifest.mBundleVersion;
                        CachedAssetsVerCode = cachedManifest.ToVersionCode();
                        CachedDownloadUrl = cachedManifest.mDownloadUrl;

                        // 캐싱된 번들 매니페스트 등록
                        cachedManifest.ChecksumHash(mAssetBundleHashs);
                    }
                }
            });
        }

        /// <summary>
        /// 비디오 매니페스트 가져오기
        /// </summary>
        /// <returns></returns>
        private IEnumerator LoadVideoManifest()
        {
            ulong versionCode = 0L;
            string versionName = string.Empty;

            // 내장된 클립 매니페스트 가져오기
            mBuiltVideoManifest = LoadManifestFromFile(BUILT_VIDEO_DIR, "version.txt");
            if (mBuiltVideoManifest != null)
            {
                // 비디오 정보 설정
                versionCode = mBuiltVideoManifest.ToVersionCode();
                versionName = mBuiltVideoManifest.mBundleVersion;

                // 등록된 비디오 코드 체크썸
                mBuiltVideoManifest.ChecksumVersion(mVideoBundleHashs);
            }

            // 캐싱된 비디오 매니페스트 등록
            var cachedManifest = LoadVideoManifestFromCache("videocached.txt", versionCode);
            if (cachedManifest != null)
            {
                cachedManifest.ChecksumVersion(mVideoBundleHashs);
            }

            string GetVideoUrl = "GetVideoUrl";
            yield return DownloadAssetsManifest(GetVideoUrl, true, (cdnManifest) =>
            {
                // 다운받은 비디오 매니페스트 등록
                if (cdnManifest != null)
                {
                    //cdnManifest.mBuildHash.ForEach(x => x.version = 123);

                    WriteAssetCachedManifest("videocached.txt", GetVideoUrl, cdnManifest);
                    cdnManifest.ChecksumVersion(mVideoBundleHashs);
                }
            });

        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="uri"></param>
        /// <param name="completedCallback"></param>
        /// <param name="progressCallBack"></param>
        /// <returns></returns>
        private IEnumerator DownloadAssetFromCDN(string uri, UnityAction<int, DownloadHandler> completedCallback, UnityAction<float> progressCallBack = null)
        {
            // 스토리지에서 번들 매니페스트를 다운 받는다.
            using (var webRequest = UnityWebRequest.Get(uri))
            {
                var asyncOperation = webRequest.SendWebRequest();
                yield return new WaitWhile(() =>
                {
                    // 진행률 업데이트
                    progressCallBack?.Invoke(asyncOperation.progress);
                    return !asyncOperation.isDone;
                });

                if (!webRequest.error.IsNullOrEmpty())
                {
                    DLogger.Error($"DownloadAssetFromCDN() : 패치 데이터 다운로드 중 에러발생![{webRequest.error}][{uri}]");

                    // 다운로드 에러콜백
                    completedCallback?.Invoke(100000076, null);
                }
                else
                {
                    completedCallback?.Invoke(0, webRequest.downloadHandler);
                }

                webRequest.Dispose();
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="uri"></param>
        /// <param name="hash"></param>
        /// <param name="crc"></param>
        /// <param name="onCompleted"></param>
        /// <param name="onProgress"></param>
        /// <returns></returns>
        private IEnumerator LoadBundleFromCacheOrDownload(string name, Hash128 hash, uint crc, UnityAction<int, AssetBundle> onCompleted, UnityAction<float> onProgress = null)
        {
            if (CachedDownloadUrl.IsNullOrEmpty())
            {
                // 네트워크 장애
                onCompleted?.Invoke(100000076, null);
                yield break;
            }

            var uri = Path.Combine(CachedDownloadUrl, name);
            var cachedBundle = new CachedAssetBundle(name, hash);

            // 스토리지에서 번들 매니페스트를 다운 받는다.
            using (var webRequest = UnityWebRequestAssetBundle.GetAssetBundle(uri, cachedBundle))//, crc))
            {
                var asyncOperation = webRequest.SendWebRequest();
                while (!asyncOperation.isDone)
                {
                    // 진행률 업데이트
                    onProgress?.Invoke(webRequest.downloadProgress);
                    yield return null;
                }

                if (!webRequest.error.IsNullOrEmpty())
                {
                    DLogger.Error($"LoadBundleFromCacheOrDownload() : 패치 데이터 다운로드 중 에러발생![{webRequest.error}][{uri}]");
                    onCompleted?.Invoke(100000076, null);
                }
                else
                {
                    onCompleted?.Invoke(0, DownloadHandlerAssetBundle.GetContent(webRequest));
                }

                webRequest.Dispose();
            }
        }

        /// <summary>
        /// 캐싱시스템 준비상태 대기 루틴
        /// </summary>
        /// <param name="puzzleBoard"></param>
        /// <returns></returns>
        private IEnumerator WaitCachingReady()
        {
            yield return new WaitWhile(() =>
            {
                return !Caching.ready;
            });
        }

        /// <summary>
        /// 인터넷 재연결 상태 대기 루틴
        /// </summary>
        /// <param name="puzzleBoard"></param>
        /// <returns></returns>
        private IEnumerator WaitConnectingNetwork(float duration, UnityAction<bool> onCompleted)
        {
            bool isConnected = false;

            // 인터넷 상태 변경 전환 딜레이로 잠시 대기한다.
            yield return new WaitForSeconds(0.2f);

            // 3초 동안 연결안되면 폴백처리
            float waitingTime = Time.unscaledTime + duration;
            yield return new WaitWhile(() =>
            {
                if (Time.unscaledTime >= waitingTime)
                {
                    return false;
                }
                isConnected = IsConnectInternet();
                return !isConnected;
            });

            onCompleted?.Invoke(isConnected);
        }

        /// <summary>
        /// 비디오 데이터 경로 가져오기
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public string GetVideoURLFromCache(string fileName)
        {
            string videoURL = string.Empty;
            if (mVideoBundleHashs.ContainsKey(fileName))
            {
                var videoHash = mVideoBundleHashs[fileName];
                if (!videoHash.loaded)
                {
                    DLogger.Error($"GetVideoURLFromCache() : [{fileName}] 비디오는 빌트인 또는 캐싱된 데이터가 아닙니다!");
                }
                else
                {
                    var cacheType = (AssetCacheType)mVideoBundleHashs[fileName].cache;
                    if (cacheType == AssetCacheType.Built)
                    {
                        videoURL = Path.Combine(Application.streamingAssetsPath, BUILT_VIDEO_DIR, fileName);
                    }
                    else if (cacheType == AssetCacheType.Caching)
                    {
                        videoURL = ToCacheAssetsPath(Path.Combine(VIDEO_DIR, fileName));
                    }
                }
            }
            return videoURL;
        }

        /// <summary>
        /// 스트리밍 어셋에 있는 번들 읽어오기
        /// </summary>
        /// <param name="bundleName"></param>
        public void LoadFileAssetBundle(string bundleName)
        {
            AssetBundle assetBundle = LoadBundleFromFile(bundleName);
            if (assetBundle == null)
            {
                DLogger.Error($"AssetPatchManager.LoadResouceAssetBundle() : 빌트인 에셋번들 로드 에러발생![{bundleName}]");
                return;
            }

            var allAssetNames = assetBundle.GetAllAssetNames();
            foreach (var assetNamePath in allAssetNames)
            {
                if (!mAssetInfos.ContainsKey(assetNamePath))
                {
                    mAssetInfos.Add(assetNamePath, new AssetInfo { mBundleName = assetBundle.name, mAssetPath = assetNamePath });
                }
            }

            mAssetBundles.Add(bundleName, new AssetFromBundle(bundleName, assetBundle));
        }

        /// <summary>
        /// 인터넷 연결상태 체크
        /// </summary>
        /// <returns></returns>
        public static bool IsConnectInternet()
        {
#if TEST_OFFLINE
            if (IsInstance() && Instance.IsFakeOffline)
                return false;
#endif
            return Application.internetReachability != NetworkReachability.NotReachable;
        }

#endif
    }
}
