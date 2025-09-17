#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using EditorTools;

namespace AssetBundleViewer
{
    public partial class AssetBundleViewer : EditorWindow
    {
        #region BundleView

        private const float kBundleViewWidth = 350f;

        private Vector2 mScrollBundlesPos;
        private Vector2 mScrollAssetsPos;
        private string mSelectedBundleName;

        private bool mHasUnusedBundle = false;

        private void DrawBundleView()
        {
            //Label
            EditorGUILayout.BeginHorizontal();

            EditorGUI.BeginDisabledGroup(true);
            GUI.backgroundColor = Color.black;

            EditorGUILayout.LabelField("Bundles : name (size)", EditorStyles.miniButton, GUILayout.Width(kBundleViewWidth));
            EditorGUILayout.LabelField("Include Assets : name (path)", EditorStyles.miniButton);
            GUI.backgroundColor = Color.white;
            EditorGUI.EndDisabledGroup();
            EditorGUILayout.EndHorizontal();
            

            //Scroll View
            EditorGUILayout.BeginHorizontal();

            DrawBundleList();
            DrawIncludeAssetsList();

            EditorGUILayout.EndHorizontal();
        }
        
        private void DrawBundleList()
        {
            mScrollBundlesPos = EditorGUILayout.BeginScrollView(mScrollBundlesPos, GUILayout.Width(kBundleViewWidth));

            string[] allBundleNames = AssetDatabase.GetAllAssetBundleNames();
            for(int i = 0; i < allBundleNames.Length; ++i)
            {
                DrawItemInBundleList(allBundleNames[i]);
            }

            //Remove Unused Bundle Button
            if (mHasUnusedBundle)
            {
                EditorGUI.BeginDisabledGroup(true);
                GUI.backgroundColor = Color.red;
                if (GUILayout.Button("Remove Unused bundle"))
                {
                    AssetDatabase.RemoveUnusedAssetBundleNames();
                    Refresh();
                }
                GUI.backgroundColor = Color.white;
                EditorGUI.EndDisabledGroup();
            }
            EditorGUILayout.EndScrollView();
        }

        private bool IsSelectedBundle(string bundleName)
        {
            return (mSelectedBundleName == bundleName);
        }

        
        private void DrawItemInBundleList(string bundleName)
        {
            // Draw Bundle List
            // Draw Bundle label Style
            
            if (string.IsNullOrEmpty(bundleName))
                return;
            
            GUI.backgroundColor = Color.white;

            //bundle Aread
            bool isSelected = IsSelectedBundle(bundleName);
            if (isSelected)
                GUI.backgroundColor = Color.yellow;
            else
                GUI.backgroundColor = Color.green;

            Rect rect = EditorGUILayout.BeginHorizontal(EditorStyles.textArea);
            
            //EditorGUILayout.LabelField("Editor", EditorStyles.miniButton, GUILayout.Width(45f));

            string[] includeAssetNames = AssetDatabase.GetAssetPathsFromAssetBundle(bundleName);

            if (isSelected)
            {
                float width = 48f;
                EditorGUILayout.LabelField("  " + bundleName);

                GUI.backgroundColor = Color.red;
                if(GUILayout.Button("delete", GUILayout.Width(width)))
                {
                    bool forceRemove = true;
                    if(0 < includeAssetNames.Length)
                    {
                        string removeTitle = string.Format("Remove bundle name {0}", bundleName);
                        string removeMessage = string.Format("AssetBundle name {0} is still in use \nAre you sure want to remove?", bundleName);

                        forceRemove = EditorUtility.DisplayDialog(removeTitle, removeMessage, "Remove", "Cancel");
                    }

                    if(forceRemove)
                    {                        
                        AssetDatabase.RemoveAssetBundleName(bundleName, true);
                        Refresh();
                    }
                }
            }
            else
            {
                EditorGUILayout.LabelField("  " + bundleName);
            }

            EditorGUILayout.EndHorizontal();

            // Draw Asset List            

            //un used bundle 
            if (0 == includeAssetNames.Length)
                mHasUnusedBundle = true;

            ProcessInputBundleItem(rect, bundleName);
        }

        private void ProcessInputBundleItem(Rect rect, string bundleName)
        {
            if (false == ToolEvent.IsClick(rect))
                return;

            if (mSelectedBundleName == bundleName)
                mSelectedBundleName = string.Empty;
            else
                mSelectedBundleName = bundleName;

            Event.current.Use();
        }

        private void DrawIncludeAssetsList()
        {
            mScrollAssetsPos = EditorGUILayout.BeginScrollView(mScrollAssetsPos);
            string[] assetNames = AssetDatabase.GetAssetPathsFromAssetBundle(mSelectedBundleName);

            for (int i = 0; i < assetNames.Length; ++i)
                DrawItemInAssetList(assetNames[i]);

            EditorGUILayout.EndScrollView();
        }

        private void DrawBundleMarker() { }

        #endregion //BundleView
    }

}
#endif //UNITY_EDITOR