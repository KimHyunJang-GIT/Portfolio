// TODO: FullSerializer 스크립트 
// IL2CPP 컴파일 에러 발생되어 확인 필요!!
#define USED_FULLSERIALIZER

using System.IO;
using System.Text;

using UnityEngine;

#if USED_FULLSERIALIZER
using FullSerializer;
#endif

namespace Portfolio.Utils
{

    using Management;
    /// <summary>
    /// 파일 관리 유틸리티
    /// </summary>
    public static class FileUtils
    {
        /// <summary>
        /// Loads the json file at the specified path.
        /// </summary>
        /// <param name="path">The path to the json file.</param>
        /// <typeparam name="T">The type of the data to which to deserialize the file to.</typeparam>
        /// <returns></returns>
        public static T LoadJsonFile<T>(string path) where T : class
        {
#if USED_FULLSERIALIZER

            var file = CreateStreamReader(path, Encoding.ASCII);
            if(null == file)
            {
                return null;
            }

            var fileContents = file.ReadToEnd();

            var data = fsJsonParser.Parse(fileContents);
            object deserialized = null;
            var serializer = new fsSerializer();
            serializer.TryDeserialize(data, typeof(T), ref deserialized).AssertSuccessWithoutWarnings();
            file.Close();
            return deserialized as T;

#else

            return null;

#endif
        }       

        /// <summary>
        /// Loads the specified json file.
        /// </summary>
        /// <param name="path">The json file path.</param>
        /// <typeparam name="T">The type of the data to load.</typeparam>
        /// <returns>The loaded json data.</returns>
        public static T LoadJsonResource<T>(string path) where T : class
        {
#if USED_FULLSERIALIZER

            var textAsset = Resources.Load<TextAsset>(path);
            if (null == textAsset)
            {
                DLogger.LogAssertion($"LoadJsonResource() : {path} Resource loading error!");
                return null;
            }

            var data = fsJsonParser.Parse(textAsset.text);
            object deserialized = null;
            var serializer = new fsSerializer();
            serializer.TryDeserialize(data, typeof(T), ref deserialized).AssertSuccessWithoutWarnings();
            return deserialized as T;


#else

            return null;

#endif
        }

        /// <summary>
        /// Saves the specified data to a json file at the specified path.
        /// </summary>
        /// <param name="path">The path to the json file.</param>
        /// <param name="data">The data to save.</param>
        /// <typeparam name="T">The type of the data to serialize to the file.</typeparam>
        public static void SaveJsonFile<T>(string path, T data) where T : class
        {
#if USED_FULLSERIALIZER

            fsData serializedData;
            var serializer = new fsSerializer();
            serializer.TrySerialize(data, out serializedData).AssertSuccessWithoutWarnings();
            var file = new StreamWriter(path);
            var json = fsJsonPrinter.PrettyJson(serializedData);
            file.WriteLine(json);
            file.Close();

#endif
        }

        // 텍스트 파일 읽어오는 함수
        public static StreamReader CreateStreamReader(string filePath, Encoding encoding, bool bundle = true) // System.Text.Encoding.UTF8
        {
            StreamReader streamReader = null;

            try
            {
#if (UNITY_STANDALONE_WIN && PUZZLE_SIMULATOR)
                try
                {
                    streamReader = new StreamReader(filePath, Encoding.UTF8, true);
                }
                catch (System.Exception e)
                {
                    return null;
                }
                return streamReader;
#elif NOT_USED_BUNDLE_RESOURCES
                if (!bundle && filePath != null && filePath.Contains(Application.persistentDataPath))
                {
                    streamReader = new StreamReader(filePath, encoding, true);
                    return streamReader;
                }

                var textAsset = ResourcesManager.Load<TextAsset>(filePath, bundle);
                if (null == textAsset)
                {
                    DLogger.Error($"FileUtils.GetStreamReader() : {filePath} 리소스 데이터를 찾을 수 없습니다!");
                    return null;
                }
                var stream = new MemoryStream(textAsset.bytes);
                {
                    streamReader = new StreamReader(stream, encoding, true);
                }

#else

                //if (AssetBundleManager.IsBundle && bundle)
                if (bundle)
                {
                    var textAsset = ResourcesManager.Load<TextAsset>(filePath, true);
                    if (null == textAsset)
                    {
                        DLogger.Error($"FileUtils.GetStreamReader() : {filePath} 리소스 데이터를 찾을 수 없습니다!");
                        return null;
                    }

                    var stream = new MemoryStream(textAsset.bytes);
                    {
                        streamReader = new StreamReader(stream, encoding, true);
                    }

                    //using (MemoryStream stream = new MemoryStream(textAsset.bytes))
                    //{
                    //    streamReader = new StreamReader(stream, encoding, true);
                    //}                   
                }
                else
                {
                    streamReader = new StreamReader(filePath, encoding, true);
                }
#endif
            }
            catch (System.Exception e)
            {
                DLogger.TLog($"CreateStreamReader Exception : {e.Message}");
                return null;
            }

            return streamReader;
        }
    }
}
