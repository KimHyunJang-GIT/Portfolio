using UnityEngine;

namespace Portfolio.Bundle
{
    public class AssetFromResource : AssetsObject
    {
        private string mObjectPath;
        private string mBundleName;

        public AssetFromResource(string cartegory, string bundleName) : base(cartegory)
        {
            if (string.IsNullOrEmpty(cartegory))
            {
                Debug.LogError("AssetFromResource.AssetFromResource() Assetbundle name error!");
                return;
            }
            mBundleName = bundleName;
        }
        
        public AssetFromResource(string cartegory) : base(cartegory)
        {
            mObjectPath = cartegory;
        }

        public override Object LoadAsset(string assetName, System.Type systemTypeInstance)
        {
            return AssetResources.Load(mObjectPath, systemTypeInstance);
        }
    }
}
