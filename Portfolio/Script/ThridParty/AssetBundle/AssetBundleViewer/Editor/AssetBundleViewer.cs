#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.IO;

namespace AssetBundleViewer
{

    //ToDo -> Marker, Builder 
    public partial class AssetBundleViewer : EditorWindow
    {
        public static AssetBundleViewer mAssetbundleViewer = null;
        public AssetBundleConfig mAssetbundleConfig = null;

        private bool mDrawBundleInfo = true;

        private const float kLabelWidth = 100f;
        private const float kButtonWidth = 80f;        

        private string AssetBundleConfigPath { get { return "Assets/Tools/AssetBundleViewer/Editor/AssetBundleConfig.asset"; } }

        [MenuItem(EditorTools.EditorMenuConstant.kAssetBundleMenu)]
        public static void ShowWindow()
        {
            AssetBundleViewer assetBundleViewer = GetWindow<AssetBundleViewer>(false, "AssetBundleViewer", true);
            
            if(null != assetBundleViewer)
            {
                assetBundleViewer.position = new Rect(220, 220, 800, 400);
                assetBundleViewer.minSize = new Vector2(515f, 200f);

                AssetBundleMarker.Initialize();
            }
        }

        private void OnEnable()
        {
            mAssetbundleViewer = this;
            mAssetbundleConfig = LoadAssetBundleConfig();
        }

        private void OnDisable()
        {
            if (this == mAssetbundleViewer)
                mAssetbundleViewer = null;
        }

        private static void Refresh(bool repaint = false)
        {
            if (null == mAssetbundleViewer)
                return;

            mAssetbundleViewer.OnEnable();

            if (repaint)
                mAssetbundleViewer.Repaint();
        }

        private void OnGUI()
        {
            DrawTopMenu();

            if(mDrawBundleInfo)
            {
                DrawBundleView();
            }
            else
            {
                DrawAssetView();
            }

        }

        private void DrawTopMenu()
        {
            #region Output Path
            EditorGUILayout.BeginHorizontal();

            GUILayout.Space(3);
            EditorGUILayout.LabelField("Output Folder", GUILayout.Width(kLabelWidth));
            //string output_path = EditorGUILayout.TextField(string.IsNullOrEmpty(mAssetbundleConfig.output_path_) ? string.Empty : mAssetbundleConfig.output_path_);            
            if (GUILayout.Button("Browse", GUILayout.Width(kButtonWidth)))
            {
                string browsePath = EditorUtility.SaveFolderPanel("Output Folder", mAssetbundleConfig.mOutputPath, string.Empty);
                if (false == string.IsNullOrEmpty(browsePath))
                {
                    //output_path = browsePath;
                    mAssetbundleConfig.mOutputPath = browsePath;
                    EditorUtility.SetDirty(mAssetbundleConfig);
                }
            }

            if (GUILayout.Button("Build", GUILayout.Width(kButtonWidth)))
            {
                AssetBundleBuilder.BuildAssetBundle();

                AssetBundleMarker.MakeVersion(AssetBundleMarker.GetDirectorySize());
            }

            EditorGUILayout.EndHorizontal();
            #endregion //Output Path

            #region Download URL

            GUILayout.Space(3);
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Download URL", GUILayout.Width(kLabelWidth));
            //string download_url = EditorGUILayout.TextField(string.IsNullOrEmpty(mAssetbundleConfig.download_url_) ? string.Empty : mAssetbundleConfig.download_url_);

            EditorGUILayout.EndHorizontal();
            #endregion //Download URL

            #region Mark

            GUILayout.Space(3);
            GUILayout.Label("Mark Assets");
            EditorGUILayout.BeginHorizontal();
            if(GUILayout.Button("Character", GUILayout.Width(kButtonWidth)))
            {
                //string charaters_path = "Assets/Data/characters";
                //string[] sub_directory = Directory.GetDirectories(charaters_path);

                //for (int i = 0; i < sub_directory.Length; ++i)
                //{                    
                //    EditorCoroutine.StartCoroutine(AssetBundleMarker.ExportCharacter(sub_directory[i].Replace("\\", "/")));
                //}

                //AssetBundleMarker.MarkCharacter();
            }

            if (GUILayout.Button("Background", GUILayout.Width(kButtonWidth)))
            {
                //AssetBundleMarker.MarkBackground();
            }

            if(GUILayout.Button("Effect", GUILayout.Width(kButtonWidth)))
            {
                //AssetBundleMarker.MarkEffect();
            }
            
            if(GUILayout.Button("Sound", GUILayout.Width(kButtonWidth)))
            {
                //AssetBundleMarker.MarkCommonSound();
                //AssetBundleMarker.MarkAudioClip();
            }

            if(GUILayout.Button("UI", GUILayout.Width(kButtonWidth)))
            {
                //AssetBundleMarker.MarkUI();
            }

            if(GUILayout.Button("ETC", GUILayout.Width(kButtonWidth)))
            {
                //AssetBundleMarker.MarkTable();
                //AssetBundleMarker.MarkStagePrefab();
                //AssetBundleMarker.MarkConfig();
                //AssetBundleMarker.MarkDisplayCamera();
                //AssetBundleMarker.MarkQuestDialog();
                //AssetBundleMarker.MarkSpine();
                //AssetBundleMarker.MarkStagePrefab();
            }            

            if(GUILayout.Button("AssetInfo", GUILayout.Width(kButtonWidth)))
            {
                AssetBundleMarker.MarkAssetInfo();                
            }

            if(GUILayout.Button("Version", GUILayout.Width(kButtonWidth)))
            {
                AssetBundleMarker.MakeVersion(AssetBundleMarker.GetDirectorySize());
            }

            if(GUILayout.Button("Bundle Clear", GUILayout.Width(kButtonWidth)))
            {
                Caching.ClearCache();
            }

            if(GUILayout.Button("Mark Clear", GUILayout.Width(kButtonWidth)))
            {
                AssetBundleMarker.DeleteBundles();
            }

            if(GUILayout.Button("AllMark", GUILayout.Width(kBundleViewWidth)))
            {
                AssetBundleMarker.AllMark();
            }

            EditorGUILayout.EndHorizontal();
            #endregion //Mark

            #region Toggle
            GUILayout.Space(3);
            EditorGUILayout.BeginHorizontal();
            mDrawBundleInfo = GUILayout.Toggle(mDrawBundleInfo, "Bundle View", EditorStyles.miniButtonLeft);
            mDrawBundleInfo = GUILayout.Toggle(mDrawBundleInfo, "Asset View", EditorStyles.miniButtonRight);
            EditorGUILayout.EndHorizontal();
            #endregion //Togle
        }

        private void DrawAssetView()
        { }

        private AssetBundleConfig LoadAssetBundleConfig()
        {
            AssetBundleConfig assetbundleConfig = AssetDatabase.LoadAssetAtPath<AssetBundleConfig>(AssetBundleConfigPath);

            if(null == assetbundleConfig)
            {
                assetbundleConfig = ScriptableObject.CreateInstance<AssetBundleConfig>();
                AssetDatabase.CreateAsset(assetbundleConfig, AssetBundleConfigPath);
            }

            return assetbundleConfig;
        }        
    }

}
#endif //UNITY_EDITOR
