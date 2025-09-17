#if UNITY_EDITOR
using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

using Portfolio.Bundle;

using static Portfolio.Bundle.BundleConstant;
using static Portfolio.Utils.ResourceUtils;
public class AssetBundleMarker
{
    public static void Initialize()
    {
        foreach (BundleType bundleType in Enum.GetValues(typeof(BundleType)))
        {
            string bundleName = GetBundleName(bundleType);

            if (string.IsNullOrEmpty(bundleName))
            {
                PrintExceptAssets(GetBundlePath(bundleType));
                continue;
            }
        }
    }

    public static void AllMark()
    {
        //MarkAssetInfo();
        //MakeVersion();

        AssetDatabase.Refresh();
    }

    private static void PrintExceptAssets(string path)
    {
        Debug.LogError(path);
    }

    #region AssetInfo

    public static void MarkAssetInfo()
    {
        Dictionary<string, AssetInfo> assetInfos = new Dictionary<string, AssetInfo>();
        List<AssetInfo> assetList = new List<AssetInfo>();

        string[] allBundleNames = AssetDatabase.GetAllAssetBundleNames();

        foreach (string bundleName in allBundleNames)
        {
            string[] allAssetPaths = AssetDatabase.GetAssetPathsFromAssetBundle(bundleName);

            foreach (string assetPath in allAssetPaths)
            {
                if (string.IsNullOrEmpty(assetPath) || string.IsNullOrEmpty(bundleName))
                    Debug.Log("Check " + bundleName);

                AssetInfo assetInfo = new AssetInfo();
                assetInfo.mBundleName = (null == bundleName) ? string.Empty : bundleName;
                assetInfo.mAssetPath = (null == assetPath) ? string.Empty : assetPath;

                assetInfos.Add(assetPath, assetInfo);

                assetList.Add(assetInfo);
            }
        }

        //save json file                
        if (false == Directory.Exists(BUILT_ASSETS_DIR))
            Directory.CreateDirectory(BUILT_ASSETS_DIR);

        AssetInfoToBinary.Write(BUILT_ASSETS_DIR, assetList);

        AssetImporter assetImporter = AssetImporter.GetAtPath(BUILT_ASSETS_DIR);

        if (null == assetImporter)
            return;

        //assetImporter.assetBundleName = BundleConstant.BundleNames.AssetInfo;

    }

    #endregion //Make AssetInfo

    private const string CHECK_META = ".meta";
    private const string CHECK_UNITY = ".unity";
    private const string SEARCH_PATTERN = "*.*";

    /// <summary>
    /// 해당 경로의 에셋을 리턴.
    /// </summary>
    /// <param name="path"></param>
    /// <returns></returns>
    private static AssetImporter GetAssetImporter(string path)
    {
        return AssetImporter.GetAtPath(path);
    }

    /// <summary>
    /// 해당 위치의 모든 파일을 가져온다.
    /// </summary>
    /// <param name="path"></param>
    /// <returns></returns>
    private static string[] GetFiles(string path)
    {
        return Directory.GetFiles(path, SEARCH_PATTERN, SearchOption.AllDirectories);
    }

    /// <summary>
    /// 모든 번들네임 제거
    /// </summary>
    public static void DeleteBundles()
    {
        foreach (BundleType bundleType in Enum.GetValues(typeof(BundleType)))
        {
            string bundleName = GetBundleName(bundleType);

            if (string.IsNullOrEmpty(bundleName))
            {
                PrintExceptAssets(GetBundlePath(bundleType));
                continue;
            }

            RemoveBundleMark(bundleName);
        }
    }

    /// <summary>
    /// 번들네임 제거
    /// </summary>
    /// <param name="bundleName"></param>
    /// <returns></returns>
    public static bool RemoveBundleMark(string bundleName)
    {
        if (string.IsNullOrEmpty(bundleName))
            return false;

        bool result = AssetDatabase.RemoveAssetBundleName(bundleName, true);
        AssetDatabase.Refresh();

        return result;
    }

    public static void MakeVersion(string size)
    {
        FileInfo versionFile = new FileInfo(BUILT_ASSETS_DIR + "/version.txt");
        using (StreamWriter stream_writer = versionFile.CreateText())
        {
            string current_time = System.DateTime.Now.ToString("yyyyMMddHHmm");
            stream_writer.Write(current_time + "," + size);
            stream_writer.Close();
        }
    }

    public static string GetDirectorySize()
    {
        string size = "0 Bytes";
        double totalSize = 0;

        string[] files = System.IO.Directory.GetFiles(BUILT_ASSETS_DIR, "*.*");

        foreach (string s in files)
        {
            // Create the FileInfo object only when needed to ensure
            // the information is as current as possible.
            System.IO.FileInfo fi = null;
            try
            {
                fi = new System.IO.FileInfo(s);
                totalSize += fi.Length;
            }
            catch (System.IO.FileNotFoundException e)
            {
                // To inform the user and continue is
                // sufficient for this demonstration.
                // Your application may require different behavior.
                Debug.Log(e.Message);
                continue;
            }
        }

        size = GetFileSize(totalSize);

        return size;
    }

    private static string GetFileSize(double byteCount)
    {
        string size = "0 Bytes";
        if (byteCount >= 1073741824.0)
            size = string.Format("{0:##.##}", byteCount / 1073741824.0) + " GB";
        else if (byteCount >= 1048576.0)
            size = string.Format("{0:##.##}", byteCount / 1048576.0) + " MB";
        else if (byteCount >= 1024.0)
            size = string.Format("{0:##.##}", byteCount / 1024.0) + " KB";
        else if (byteCount > 0 && byteCount < 1024.0)
            size = byteCount.ToString() + " Bytes";

        return size;
    }

    public class AssetInfoToBinary
    {
        public static void Write(string path, List<AssetInfo> assetinfoList)
        {
            if (true == File.Exists(Application.dataPath + path))
                File.Delete(Application.dataPath + path);

            FileStream fileStream = new FileStream(Application.dataPath + path, FileMode.CreateNew, FileAccess.Write);
            BinaryWriter binaryWriter = new BinaryWriter(fileStream);

            binaryWriter.Write(assetinfoList.Count.ToString());

            foreach (AssetInfo assetInfo in assetinfoList)
            {
                binaryWriter.Write(assetInfo.mBundleName);
                binaryWriter.Write(assetInfo.mAssetPath);
            }

            binaryWriter.Close();
            fileStream.Close();
        }
    }
}

#endif // UNITY_EDITOR