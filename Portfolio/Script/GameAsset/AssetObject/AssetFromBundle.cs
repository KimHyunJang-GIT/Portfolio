using UnityEngine;
using System.Collections.Generic;

using Portfolio.Utils;

namespace Portfolio.Bundle
{
    public class AssetFromBundle : AssetsObject
    {
        public AssetBundle Assetbundle { get; private set; } = null;
        private int mReferenceCount = 0;

        private Dictionary<string, Object> mAssetMap = new Dictionary<string, Object>();

        public AssetFromBundle(string cartegory, AssetBundle bundle) : base(cartegory)
        {
            if (bundle == null)
            {
                DLogger.Error("AssetFromBundle.AssetFromBundle() [{0}] Assetbundle is null!", cartegory);
                return;
            }

            Assetbundle = bundle;
        }

        public override Object LoadAsset(string assetName, System.Type systemTypeInstance)
        {
            if (string.IsNullOrEmpty(assetName))
            {
                DLogger.Error("AssetFromBundle.LoadAsset() Asset name error!");
                return null;
            }
            if (mAssetMap.ContainsKey(assetName) && null != mAssetMap[assetName])
            {
                return mAssetMap[assetName];
            }
            if (mAssetMap.ContainsKey(assetName) && null == mAssetMap[assetName])
            {
                mAssetMap[assetName] = Assetbundle.LoadAsset(assetName, systemTypeInstance);
            }
            else
            {
                mAssetMap.Add(assetName, Assetbundle.LoadAsset(assetName, systemTypeInstance));
            }

            mReferenceCount++;
            return mAssetMap[assetName];
        }        

        public override void Unload(bool unloadAllLoadedObjects)
        {
            Assetbundle.Unload(unloadAllLoadedObjects);
        }

        public override void Unload(string assetName)
        {
            mReferenceCount--;
            if (0 >= mReferenceCount)
            {
                Unload(true);
            }
        }
    }
}
