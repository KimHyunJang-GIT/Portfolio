#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AssetBundleConfig : ScriptableObject
{
    public string mOutputPath = string.Empty;
    public string mDownloadUrl = string.Empty;
    
    public void Import(AssetBundleConfig assetbundleConfig)
    {
        mOutputPath = assetbundleConfig.mOutputPath;
        mDownloadUrl = assetbundleConfig.mDownloadUrl;
    }  

}

#endif //UNITY_EDITOR