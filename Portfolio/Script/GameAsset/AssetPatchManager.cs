#define CHECK_MISSING_SCRIPT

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

using Portfolio.Extension;
using Portfolio.Management;

namespace Portfolio.Bundle
{
    /// <summary>
    /// 에셋 패치 관리 클래스
    /// </summary>

    public partial class AssetBundleManager : MonoSingleton<AssetBundleManager>
    {
        public IEnumerator AssetPatchDownload(UnityAction<int, int> updateCallback, UnityAction<int> errorCallback)
        {
            if (false == IsBundle)
            {
                yield break;
            }
            while (!Caching.ready) { yield return null; }

            string[] bundleNames = null;
            UnityWebRequest wwwManifest = null;
            AssetBundle manifestBundle = null;
            bool bundleError = false;
            BundleManifest buildHashData = null;

            string manifestAddr = "manifestAddr";
            wwwManifest = UnityWebRequestAssetBundle.GetAssetBundle(manifestAddr);
            yield return wwwManifest.SendWebRequest();

            bool errManifest = false;
            yield return PatchWaitWhile(wwwManifest, (int error) =>
            {
                errManifest = true;
                if (errorCallback != null)
                {
                    errorCallback(error);
                }
            });

            // 에러 콜백 처리
            if (errManifest)
            {
                wwwManifest.Dispose();
                wwwManifest = null;
                yield break;
            }

            bundleError = false;
            mPatchDownloading = true;
            manifestBundle = DownloadHandlerAssetBundle.GetContent(wwwManifest);
            mAssetManifest = manifestBundle.LoadAsset<AssetBundleManifest>("AssetBundleManifest");
            bundleNames = mAssetManifest.GetAllAssetBundles();

            string patchAddr = "patchAddr";;

            //로딩 화면에 다운로드 받는 로딩바 보여주는 함수
            LoadingProgressGroupShow(true);

            foreach (string bundleName in bundleNames)
            {
                if (mAssetBundles.ContainsKey(bundleName))
                {
                    continue;
                }
                Hash128 hashCode = new Hash128();
                if (IsConnectInternet() == false)
                {
                    BundleHash buildHash = buildHashData.mBuildHash.Find(c => c.name.Equals(bundleName));
                    if (buildHash != null)
                    {
                        hashCode = Hash128.Parse(buildHash.hashCode);
                    }

                    mBundleCount = buildHashData.mBundleCount;
                }
                else
                {
                    hashCode = mAssetManifest.GetAssetBundleHash(bundleName);
                }

                WWW www = WWW.LoadFromCacheOrDownload(patchAddr + bundleName, hashCode);
                yield return PatchWaitWhile(www, (int error) =>
                {
                    mPatchDownloading = false;
                    SaveAssetPatchHash();
                    if (null != manifestBundle)
                    {
                        manifestBundle.Unload(true);
                    }

                    bundleError = true;
                    if (errorCallback != null)
                    {
                        errorCallback(error);
                    }
                },

                (size) =>
                {
                    //로딩 화면에 다운로드 사이즈 보여주는 함수
                    LoadingProgressCallBack(bundleName, (ulong)size);
                });

                // 에러 콜백 처리
                if (bundleError)
                {
                    www.Dispose();
                    www = null;
                    yield break;
                }
                else
                {
                    var assetBundle = www.assetBundle;
                    if (assetBundle != null)
                    {
                        string[] assetPathList = assetBundle.GetAllAssetNames();
                        for (int i = 0; i < assetPathList.Length; i++)
                        {
                            AssetInfo assetInfo = new AssetInfo();
                            assetInfo.mBundleName = assetBundle.name;
                            assetInfo.mAssetPath = assetPathList[i];

                            if (mAssetInfos.ContainsKey(assetInfo.mAssetPath) == false)
                            {
                                mAssetInfos.Add(assetInfo.mAssetPath, assetInfo);
                            }
                        }

                        mAssetBundles.Add(bundleName, new AssetFromBundle(bundleName, assetBundle));
                        ++mPatchCount;

                        //로딩 화면에 다운로드 파일 갯수 보여주는 함수
                        LoadingFileCountCallBack(bundleName);
                    }
                }
                yield return null;
            }

            if (updateCallback != null)
            {
                updateCallback(mPatchCount, mBundleCount);
            }

            mPatchDownloading = false;
            SaveAssetPatchHash();
            if (null != manifestBundle)
            {
                manifestBundle.Unload(true);
            }
        }

        public IEnumerator MoviePatchDownload(UnityAction<int, int> updateCallback, UnityAction<int> errorCallback)
        {
            if (false == IsBundle)
            {
                yield break;
            }
            while (!Caching.ready) { yield return null; }

            // 비디오을 저장할 경로
            string patchDirectory = Path.Combine(Application.persistentDataPath, VIDEO_DIR);

            // 에셋 번들을 저장할 경로의 폴더가 존재하지 않는다면 생성시킨다
            if (!Directory.Exists(patchDirectory))
                Directory.CreateDirectory(patchDirectory);

            bool requestError = false;
            mPatchDownloading = true;

            List<BundleHash> buildHash = new List<BundleHash>();

            string patchAddr = "patchAddr";
            var enumerator = mVideoPatchData.GetEnumerator();
            while (enumerator.MoveNext())
            {
                // 연결 재요청 호출시 마킹처리
                if (enumerator.Current.download)
                    continue;

                // 패치 가능 데이터 조건검사
                if (enumerator.Current.request)
                {
                    string filePath = Text.Format("{0}/{1}", patchDirectory, enumerator.Current.hash.name);

                    // 웹 서버에 요청을 생성한다.
                    UnityWebRequest request = UnityWebRequest.Get(Text.Format("{0}{1}", patchAddr, enumerator.Current.hash.name));
                    yield return request.SendWebRequest();

                    bool errManifest = false;
                    yield return PatchWaitWhile(request, (int error) =>
                    {
                        errManifest = true;
                        if (errorCallback != null)
                        {
                            errorCallback(error);
                        }
                    },

                    (persent) =>
                    {
                        //로딩 화면에 다운로드 사이즈 보여주는 함수
                        //LoadingProgressCallBack(enumerator.Current.hash.name, persent);
                    });

                    // 에러 콜백 처리
                    if (errManifest)
                    {
                        request.Dispose();
                        request = null;
                        yield break;
                    }
                    else
                    {
                        // 파일 입출력을 통해 받아온 에셋을 저장하는 과정
                        File.WriteAllBytes(filePath, request.downloadHandler.data);
                        //로딩 화면에 다운로드 파일 갯수 보여주는 함수
                        LoadingFileCountCallBack(enumerator.Current.hash.name);
                    }

                    // 에러 처리
                    if (requestError)
                    {
                        SaveVideoPatchHash(buildHash);
                        yield break;
                    }
                }
                
                // 다운로드 마킹 처리
                enumerator.Current.download = true;
                // 완료 처리
                ++mPatchCount;

                // 패치 정보 저장
                BundleHash hashData = new BundleHash();
                hashData.name = enumerator.Current.hash.name;
                hashData.size = enumerator.Current.hash.size;
                hashData.hashCode = enumerator.Current.hash.hashCode;
                buildHash.Add(hashData);                
            }

            // 완료 이벤트
            if (updateCallback != null)
            {
                updateCallback(mPatchCount, mBundleCount);
            }

            mVideoPatchData.Clear();
            mPatchDownloading = false;

            SaveVideoPatchHash(buildHash);
        }

        // 패치 데이터 버전정보 검사 
        public IEnumerator DownloadPatchVolume(string versionAddr, string hashName, bool checkVideoPatch = false)
        {
            if (false == IsBundle)
            {
                yield break;
            }

            UnityWebRequest wwwVersion = UnityWebRequest.Get(versionAddr);
            yield return wwwVersion.SendWebRequest();

            while (false == wwwVersion.isDone && string.IsNullOrEmpty(wwwVersion.error)) { yield return null; }
            if (!string.IsNullOrEmpty(wwwVersion.error) || wwwVersion.downloadHandler.data.IsNullOrEmpty())
            {
                DLogger.Error($"AssetBundleManager.DownloadPatchVolume() : [{wwwVersion.error} {versionAddr}] 번들 패치 접속 에러!");
                yield break;
            }

            BundleManifest versionManifest = JsonUtility.FromJson<BundleManifest>(wwwVersion.downloadHandler.text);

            string assetBundleDirectory = Application.persistentDataPath;
            string filePath = Text.Format("{0}/{1}", assetBundleDirectory, hashName);

            mBundleCount += versionManifest.mBundleCount;
            if (!File.Exists(filePath))
            {
                mBundleVolume += versionManifest.mBundleVolume;
                foreach (BundleHash hash in versionManifest.mBuildHash)
                {
                    if (checkVideoPatch)
                    {
                        // 동영상 패치이면 파일리스트 별도 저장
                        mVideoPatchData.Add(new VideoHash(hash, true));
                    }
                    AddDownloadData(hash.name, (int)hash.size);
                }
            }
            else
            {
                BundleManifest hashAssetBundleData = JsonUtility.FromJson<BundleManifest>(File.ReadAllText(filePath));

                bool requestPatch;
                var enumerator = versionManifest.mBuildHash.GetEnumerator();
                while (enumerator.MoveNext())
                {

                    requestPatch = false;
                    var findHash = hashAssetBundleData.mBuildHash.Find(c => c.name.Equals(enumerator.Current.name) && c.hashCode.Equals(enumerator.Current.hashCode));
                    if (findHash == null)
                    {
                        // 추가된 에셋번들이 있을 경우 사이즈를 더해준다
                        mBundleVolume += enumerator.Current.size;
                        AddDownloadData(enumerator.Current.name, (int)enumerator.Current.size);
                        requestPatch = true;
                    }

                    // 동영상 패치이면 파일 존재유무 확인
                    if (checkVideoPatch)
                    {
                        if (findHash != null)
                        {
                            string patchDirectory = Path.Combine(Application.persistentDataPath, VIDEO_DIR); ;
                            string videoFilePath = Text.Format("{0}/{1}", patchDirectory, enumerator.Current.name);                            
                            if (!File.Exists(videoFilePath))
                            {
                                mBundleVolume += enumerator.Current.size;
                                AddDownloadData(enumerator.Current.name, (int)enumerator.Current.size);
                                requestPatch = true;
                            }
                        }
                        mVideoPatchData.Add(new VideoHash(enumerator.Current, requestPatch));
                    }
                }
            }

            // 비디오 버전 정보 설정
            if (false == checkVideoPatch)
            {
                mBundleVersion = versionManifest.mBundleVersion;
            }

            yield return null;
        }

        // 게임 데이터 패치 정보 파일 저장
        private void SaveAssetPatchHash()
        {
            string assetBundleDirectory = Application.persistentDataPath;
            string filePath = Text.Format("{0}/{1}", assetBundleDirectory, "assetpatch.txt");

            BundleManifest buildHashData = null;

            // 기존 패치 데이터가 존재하면 비교 후 취합
            if (File.Exists(filePath))
            {
                buildHashData = JsonUtility.FromJson<BundleManifest>(File.ReadAllText(filePath));

                var enumerator = mAssetBundles.GetEnumerator();
                while (enumerator.MoveNext())
                {

                    string name = enumerator.Current.Key;
                    string hashCode = mAssetManifest.GetAssetBundleHash(name).ToString();
                    var findHash = buildHashData.mBuildHash.Find(c => c.name.Equals(name));
                    if (findHash != null)
                    {
                        if (!findHash.hashCode.Equals(hashCode))
                            findHash.hashCode = hashCode;
                    }
                    else
                    {
                        BundleHash data = new BundleHash();
                        data.name = name;
                        data.hashCode = hashCode;
                        data.size = 0;
                        buildHashData.mBuildHash.Add(data);
                    }
                }
            }
            else
            {
                buildHashData = new BundleManifest(new List<BundleHash>());

                var enumerator = mAssetBundles.GetEnumerator();
                while (enumerator.MoveNext())
                {
                    BundleHash data = new BundleHash();
                    Hash128 hashCode = mAssetManifest.GetAssetBundleHash(enumerator.Current.Key);
                    data.name = enumerator.Current.Key;
                    data.hashCode = hashCode.ToString();
                    data.size = 0;
                    buildHashData.mBuildHash.Add(data);
                }
            }

            buildHashData.mBundleCount = buildHashData.mBuildHash.Count;

            // 에셋 번들을 저장할 경로
            FileInfo version_file = new FileInfo(filePath);
            using (StreamWriter streamWriter = version_file.CreateText())
            {
                streamWriter.Write(JsonUtility.ToJson(buildHashData));
                streamWriter.Close();
            }
        }

        // 동영상 데이터 패치 정보 파일 저장
        private void SaveVideoPatchHash(List<BundleHash> buildHash)
        {
            if (buildHash == null)
            {
                Debug.LogError("AssetBundleManager.SaveVideoPatchHash() : Build Hash Error!");
                return;
            }

            string assetBundleDirectory = Application.persistentDataPath;
            string filePath = Text.Format("{0}/{1}", assetBundleDirectory, "videopatch.txt");

            BundleManifest buildHashData = null;
            // 기존 패치 데이터가 존재하면 비교 후 취합
            if (File.Exists(filePath))
            {
                buildHashData = JsonUtility.FromJson<BundleManifest>(File.ReadAllText(filePath));

                var enumerator = buildHash.GetEnumerator();
                while (enumerator.MoveNext())
                {
                    string name = enumerator.Current.name;
                    string hashCode = enumerator.Current.hashCode;
                    var findHash = buildHashData.mBuildHash.Find(c => c.name.Equals(name));
                    if (findHash != null)
                    {
                        if (!findHash.hashCode.Equals(hashCode))
                            findHash.hashCode = hashCode;
                    }
                    else
                    {
                        BundleHash data = new BundleHash();
                        data.name = name;
                        data.hashCode = hashCode;
                        data.size = 0;
                        buildHashData.mBuildHash.Add(data);
                    }
                }
            }
            else
            {
                buildHashData = new BundleManifest(buildHash);
            }

            buildHashData.mBundleCount = buildHashData.mBuildHash.Count;

            //  번들을 저장할 경로
            FileInfo version_file = new FileInfo(filePath);
            using (StreamWriter stream_writer = version_file.CreateText())
            {
                stream_writer.Write(JsonUtility.ToJson(buildHashData));
                stream_writer.Close();
            }
        }

        private IEnumerator PatchWaitWhile(WWW www, UnityAction<int> errorCallback, UnityAction<int> progressCallBack = null)
        {
            bool connected = true;
            while (!www.isDone && string.IsNullOrEmpty(www.error))
            {
                if (!IsConnectInternet())
                {
                    connected = false;
                    break;
                }

                //TODO 로딩 퍼센트
                if (progressCallBack != null)
                {
                    progressCallBack.Invoke(www.bytesDownloaded);
                }
                yield return null;
            }

            if (!string.IsNullOrEmpty(www.error) || www.assetBundle == null || connected == false)
            {
                DLogger.Error("AssetBundleManager.WebWaitUntil() {0} 에러코드 발생!", www.error);

                int message = 100000076;
                if (!connected)
                {
                    message = 100000094;
                }

                if (errorCallback != null)
                {
                    errorCallback(message);
                }

                yield return DialogWaitWhile();
            }

            yield return null;
        }

        private IEnumerator PatchWaitWhile(UnityWebRequest webRequest, UnityAction<int> errorCallback, UnityAction<float> progressCallBack = null)
        {
            bool connected = true;
            while (!webRequest.isDone && string.IsNullOrEmpty(webRequest.error))
            {
                if (IsConnectInternet())
                {
                    connected = false;
                    break;
                }

                //TODO 로딩 퍼센트
                if (progressCallBack != null)
                {
                    progressCallBack.Invoke(webRequest.downloadProgress);
                }
                yield return null;
            }

            if (!string.IsNullOrEmpty(webRequest.error) || webRequest.downloadHandler == null || connected == false)
            {
                DLogger.Error("AssetbundleManager.WebWaitUntil() {0} 에러코드 발생!", webRequest.error);

                int message = 100000076;
                if (!connected)
                {
                    message = 100000094;
                }

                if (errorCallback != null)
                {
                    errorCallback(message);
                }

                yield return DialogWaitWhile();
            }

            yield return null;
        }

        private IEnumerator DialogWaitWhile()
        {
            yield return new WaitWhile(() =>
            {
                return true;
            });
        }

        private void AddDownloadData(string name, int size)
        {
            DownloadData download = new DownloadData()
            {
                mName = name,
                mSize = size,
            };
            mDownloadList.Add(download);
        }

        public void LoadingProgressGroupShow(bool isDownloading)
        {
        }

        private void LoadingProgressCallBack(string fileName, ulong size)
        {
        }

        private void LoadingProgressCallBack(string fileName, int downloadCount, int maxDownloadCount, float persent)
        {
            DownloadData data = mDownloadList.Find(x => x.mName.Equals(fileName));
            if (0 != data.mSize)
            {
                Debug.Log($"================== [{fileName}][{persent}]");
            }
        }

        private void LoadingFileCountCallBack(string fileName)
        {
        }
    }
}
