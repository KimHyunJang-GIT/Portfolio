#define NOT_USED_BUNDLE_RESOURCES 

using System.IO;

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;

//using Portfolio.Bundle;

/// <summary>
/// 게임 리소스 경로 정의
/// </summary>

namespace Portfolio.Utils
{
    public static class ResourceUtils
    {
        #region 리소스 폴더 경로

        public const string ROOT_DIR = "Assets";                                        // 루트 디렉토리
        public const string DATA_DIR = "Datas";                                         // 데이터 디렉토리      
        public const string RESOURCES_DIR = "Resources";                                // 리소스 디렉토리
        public const string ROOT_DATA_DIR = "Assets/Datas";                             // 루트/데이터 디렉토리

        public const string AI_DIR = "AI";                                              // AI 디렉토리
        public const string SOUND_DIR = "Sounds";                                       // 사운드 디렉토리
        public const string MAP_LEVEL_DIR = "MapLevel";                                 // 테이블 디렉토리
        public const string TABLE_DIR = "Tables";                                       // 테이블 디렉토리
        public const string FONT_DIR = "Fonts";                                         // 폰트 디렉토리
        public const string VIDEO_DIR = "Video";                                        // 비디오 디렉토리                        
        public const string BUILT_ASSETS_DIR = "assetbundles";                          // 빌트인 에셋번들 경로                


        public const string ACTORS_PREFABS_DIR = "Actors/Prefabs";                      // 액터 프리팹 디렉토리
        public const string WEAPONS_PREFABS_DIR = "Weapons/Prefabs";                    // 무기 프리팹 디렉토리
        public const string EFFECT_PREFABS_DIR = "Effects/Prefabs";                     // 이펙트 프리팹 디렉토리
        public const string PROJECTILES_PREFABS_DIR = "Projectiles/Prefabs";            // 발사체 프리팹 디렉토리

        public const string UI_PREFABS_DIR = "UI/Prefabs";                              // UI 프리팹 디렉토리
        public const string UI_TEXTURE_DIR = "UI/Texture";                              // UI 텍스쳐 디렉토리        

        public const string BUILT_VIDEO_DIR = "videoclips";                             // 스트리밍 어셋에 있는 비디오 클립 디렉토리

        // 경로 확인 및 정리 필요
        public const string RENDER_SETTINGS_DIR = "Background/Settings";   // 배경설정 디렉토리

        #endregion 리소스 폴더 경로   

        /// <summary>
        /// 에셋 루트 경로
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static string ToRootPath(string path)
        {
            var sb = new System.Text.StringBuilder();
            sb.Append(Application.dataPath);
            if (!string.IsNullOrEmpty(path))
            {
                sb.Append(Path.AltDirectorySeparatorChar);
                sb.Append(path);
            }
            return sb.ToString();
        }

        /// <summary>
        /// 빌트인 에셋번들 경로
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static string ToStreamingAssetsPath(string path)
        {
            var sb = new System.Text.StringBuilder();

#if !UNITY_EDITOR && UNITY_ANDROID
            sb.Append("jar:file://" + Application.dataPath + "!/assets");
#else 
            sb.Append(Application.streamingAssetsPath);
#endif

            if (!string.IsNullOrEmpty(path))
            {
                sb.Append(Path.AltDirectorySeparatorChar);
                sb.Append(path);
            }
            return sb.ToString();
        }

        /// <summary>
        /// 캐싱 데이터 경로
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static string ToCacheAssetsPath(string path)
        {
            var sb = new System.Text.StringBuilder();
            sb.Append(Application.persistentDataPath);
            if (!string.IsNullOrEmpty(path))
            {
                sb.Append(Path.AltDirectorySeparatorChar);
                sb.Append(path);
            }
            return sb.ToString();
        }

        /// <summary>
        /// 에셋 데이터 경로
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static string GetDataPath()
        {
#if NOT_USED_BUNDLE_RESOURCES

            /* =================================================== */
            // TODO : 임시 빌드 코드
            /* =================================================== */
            
            return DATA_DIR;

#else

            var sb = new System.Text.StringBuilder();

            // "file:///" + Application.dataPath            
            sb.Append(Application.dataPath);
            sb.Append("/");
            sb.Append(DATA_DIR);

            return sb.ToString();

#endif
        }

        /// <summary>
        /// 에셋 데이터 경로
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static string ToDataPath(string path)
        {
            var sb = new System.Text.StringBuilder();
            sb.Append(GetDataPath());
            if (!string.IsNullOrEmpty(path))
            {
                sb.Append("/");
                sb.Append(path);
            }
            return sb.ToString();
        }

        /// <summary>
        /// 리소스 전체경로
        /// </summary>
        /// <returns></returns>
        public static string GetResPath()
        {
            var sb = new System.Text.StringBuilder();

            sb.Append(Application.dataPath);
            sb.Append("/");
            sb.Append(RESOURCES_DIR);

            return sb.ToString();
        }

        /// <summary>
        /// 리소스 전체경로
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static string ToResPath(string path)
        {
            var sb = new System.Text.StringBuilder();

            sb.Append(GetResPath());
            if (!string.IsNullOrEmpty(path))
            {
                sb.Append("/");
                sb.Append(path);
            }           

            return sb.ToString();
        }        

        /// <summary>
        /// 게임 테이블 데이터 경로
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static string GetTableDataPath(string fileName)
        {
            var sb = new System.Text.StringBuilder();

#if (UNITY_STANDALONE_WIN && PUZZLE_SIMULATOR)

            sb.Append(Application.streamingAssetsPath);
            sb.Append("/");
            
#elif NOT_USED_BUNDLE_RESOURCES
            /* =================================================== */
            // TODO : 임시 빌드 코드
            /* =================================================== */
            sb.Append(GetDataPath());
            sb.Append("/");

#else

            if (!AssetBundleManager.IsBundle)
            {
                sb.Append(GetDataPath());
                sb.Append("/");
            }

#endif

            sb.Append(TABLE_DIR);
            sb.Append("/");
            sb.Append(fileName);

            return sb.ToString();
        }
    }
}