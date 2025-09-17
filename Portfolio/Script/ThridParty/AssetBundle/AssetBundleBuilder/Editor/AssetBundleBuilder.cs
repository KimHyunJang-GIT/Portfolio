#if UNITY_EDITOR
using System.Collections;
using UnityEditor;

using static Portfolio.Utils.ResourceUtils;
public static class AssetBundleBuilder
{    
    public static void BuildAssetBundle()
    {
        //BuildPipeline.BuildAssetBundles(ToolsUtil.AssetBundlePlatromFullPath, BuildAssetBundleOptions.None, EditorUserBuildSettings.activeBuildTarget);
        BuildPipeline.BuildAssetBundles(ROOT_DATA_DIR, BuildAssetBundleOptions.ForceRebuildAssetBundle, EditorUserBuildSettings.activeBuildTarget);
    }
    
    public static IEnumerator BuildAssets()
    {        
        //yield return EditorCoroutine.StartCoroutine(BuildCharacter());

        //yield return EditorCoroutine.StartCoroutine(BuildBackground());


        yield return null;        
    }

    public static IEnumerator BuildCharacter()
    {
        yield return null;
    }

    public static IEnumerator BuildBackground()
    {       
        yield return null;
    }



}
#endif //UNITY_EDITOR