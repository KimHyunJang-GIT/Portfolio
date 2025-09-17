using System.Text;
using System.Collections.Generic;

using Portfolio.Utils;
using Portfolio.Extension;

namespace Portfolio.Bundle
{
    [System.Serializable]
    public class BundleHash
    {       
        public string name = "";
        public string hashCode = "";
        public uint version = 0;
        public ulong size = 0;        
        public byte cache = 0;  // 0:무효 1:빌트 2:캐싱 
        public bool loaded = false;
    }

    [System.Serializable]
    public class VideoHash
    {
        public bool request = true;
        public bool download = false;
        public BundleHash hash = null;
        public VideoHash(BundleHash _hash, bool _request)
        {
            hash = _hash;
            request = _request;
        }
    }

    [System.Serializable]
    public class BundleManifest
    {
        public string mBundleVersion = "";  // 번들버전
        public int mBundleCount = 0;        // 번들카운트
        public ulong mBundleVolume = 0;		// 번들볼륨
        public string mDownloadUrl = "";    // 다운URL

        public List<BundleHash> mBuildHash = null;

        public BundleManifest(List<BundleHash> buildHash)
        {
            mBuildHash = buildHash;
        }

        /// <summary>
        /// 정수형 버전코드로 변환하여 코드를 넘겨준다. 
        /// </summary>
        /// <returns></returns>
        public ulong ToVersionCode()
        {
            if (mBundleVersion.IsNullOrEmpty() || !mBundleVersion.Contains("."))
            {
                DLogger.Error("BundleManifest.ToVersionCode() : BundleManifest 버전코드 에러!");
                return 0L;
            }

            // TODO: 버전코드 자리수 규칙 (4자리수 제한: 000.000.000.000)
            StringBuilder sb = new StringBuilder();
            var versionCode = mBundleVersion.Split('.');
            if (versionCode.Length >= 3)
            {
                sb.Append($"{versionCode[0].ToUint():D3}");
                sb.Append($"{versionCode[1].ToUint():D3}");

                if (versionCode.Length == 3)
                {
                    sb.Append($"{versionCode[2].ToUint():D3}000");
                }
                else
                {
                    sb.Append($"{versionCode[2].ToUint():D3}");
                    sb.Append($"{versionCode[3].ToUint():D3}");
                }
            }
            return sb.ToString().ToULong();
        }

        /// <summary>
        /// 만료된 버전코드인지 체크
        /// </summary>
        /// <returns></returns>
        public bool IsExpiration(ulong newCode)
        {
            return (newCode > ToVersionCode());
        }

        /// <summary>
        /// 등록된 빌드 해쉬 체크썸
        /// </summary>
        /// <param name="assetsManifest"></param>
        public void ChecksumHash(Dictionary<string, BundleHash> assetsManifest)
        {
            foreach (var bundleHash in mBuildHash)
            {
                if (assetsManifest.ContainsKey(bundleHash.name))
                {
                    var hashCode = assetsManifest[bundleHash.name].hashCode;
                    if (!hashCode.Equals(bundleHash.hashCode))
                    {
                        assetsManifest[bundleHash.name] = bundleHash;
                    }
                }
                else
                {
                    assetsManifest.Add(bundleHash.name, bundleHash);
                }
            }
        }

        /// <summary>
        /// 캐싱된 번들로 교체 처리
        /// </summary>
        /// <param name="assetsManifest"></param>
        public void ChangeCacheHash(Dictionary<string, BundleHash> assetsManifest)
        {
            foreach (var bundleHash in mBuildHash)
            {
                // 유효한 캐싱 번들인지 체크
                if (!bundleHash.loaded)
                {
                    continue;
                }
                // 같은 번들이 존재하는지 체크
                if (assetsManifest.ContainsKey(bundleHash.name))
                {
                    // 해쉬코드가 동일 할때만 교체
                    var hashCode = assetsManifest[bundleHash.name].hashCode;
                    if (hashCode.Equals(bundleHash.hashCode))
                    {
                        assetsManifest[bundleHash.name] = bundleHash;
                    }
                }
            }
        }

        /// <summary>
        /// 등록된 빌드 버전 체크썸
        /// </summary>
        /// <param name="assetsManifest"></param>
        public void ChecksumVersion(Dictionary<string, BundleHash> assetsManifest)
        {
            foreach (var bundleHash in mBuildHash)
            {
                if (assetsManifest.ContainsKey(bundleHash.name))
                {
                    var version = assetsManifest[bundleHash.name].version;
                    if (bundleHash.version > version)
                    {
                        assetsManifest[bundleHash.name] = bundleHash;
                    }
                }
                else
                {
                    assetsManifest.Add(bundleHash.name, bundleHash);
                }
            }
        }

        /// <summary>
        /// 주어진 번들 이름으로 번들 정보 찾기
        /// </summary>
        /// <param name="bundleName"></param>
        /// <returns></returns>
        public BundleHash GetBundleHashFromName(string bundleName)
        {
            BundleHash bundleHash = null;
            if (mBuildHash.IsAny())
            {
                bundleHash = mBuildHash.Find((x) => x.name.Equals(bundleName));
            }
            return bundleHash;
        }

        /// <summary>
        /// 주어진 번들과 이름이 동일한 번들정보가 존재하면 정보복사
        /// </summary>
        /// <param name="bundleName"></param>
        /// <returns></returns>
        public bool CopyBundleHashFromName(BundleHash copyBundle)
        {
            bool isCopying = false;
            if (mBuildHash.IsAny())
            {
                var bundleHash = mBuildHash.Find((x) => x.name.Equals(copyBundle.name));
                if (bundleHash != null)
                {
                    copyBundle.cache = bundleHash.cache;
                    copyBundle.version = bundleHash.version;
                    copyBundle.size = bundleHash.size;
                    copyBundle.loaded = bundleHash.loaded;

                    isCopying = true;
                }
            }
            return isCopying;
        }
    }
}
