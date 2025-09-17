#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace AssetBundleViewer
{   
    public partial class AssetBundleViewer : EditorWindow
    {
        #region AssetView

        private string mSelectedAssetGuid;

        private void DrawItemInAssetList(string includeAssetName)
        {
            if (string.IsNullOrEmpty(includeAssetName))
                return;

            AssetImporter asset = AssetImporter.GetAtPath(includeAssetName);
            if (null == asset)
                return;

            string guid = AssetDatabase.AssetPathToGUID(includeAssetName);
            bool isSelected = IsSelectedAsset(guid);

            if (isSelected)
                GUI.backgroundColor = Color.yellow;
            else
                GUI.backgroundColor = Color.white;

            Rect rect = EditorGUILayout.BeginHorizontal(EditorStyles.textArea);
            

            EditorGUILayout.LabelField("  " + includeAssetName);


            EditorGUILayout.EndHorizontal();

            ProcessInputAssetItem(rect, guid);
        }

        private bool IsSelectedAsset(string assetGuid)
        {
            return (assetGuid == mSelectedAssetGuid);
        }

        private void ProcessInputAssetItem(Rect rect, string assetGuid)
        {
            if (false == EditorTools.ToolEvent.IsClick(rect))
                return;

            if (mSelectedAssetGuid == assetGuid)
                mSelectedAssetGuid = string.Empty;
            else
                mSelectedAssetGuid = assetGuid;

            Event.current.Use();
        }

        #endregion //AssetView
    }

}
#endif //UNITY_EDITOR
