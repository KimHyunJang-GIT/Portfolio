using UnityEngine;

namespace Portfolio.Bundle
{
    public class AssetInfo
    {
        public AssetInfo() { }
        public AssetInfo(string assetPath, string bundleName)
        {
            mAssetPath = assetPath;
            mBundleName = bundleName;
        }

        public string mAssetPath;
        public string mBundleName;
        
        public static string AssetsFileName
        {
            get { return "AssetInfo.txt"; }
        }

        public static string BundleName
        {
            get { return "assetinfo"; }
        }
    }
}