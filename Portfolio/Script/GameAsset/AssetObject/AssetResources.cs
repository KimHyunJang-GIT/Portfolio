using System;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Portfolio.Bundle
{
    public static class AssetResources
    {
        private const string mAssetName = "Assets";
        public static UnityEngine.Object Load(string assetPath, Type systemTypeInstance)
        {
#if UNITY_EDITOR
            //return AssetDatabase.LoadAssetAtPath<Object>(assetPath);
            return AssetDatabase.LoadAssetAtPath(assetPath, systemTypeInstance) as UnityEngine.Object;
#else
            return null;
#endif
        }

    }
}
