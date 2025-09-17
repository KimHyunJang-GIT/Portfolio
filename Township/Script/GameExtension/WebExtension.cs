using System;
using System.IO;
using GameDevWare.Serialization;

using GameCore.Utils;

/// <summary>
/// 웹 통신 확장 클래스
/// </summary>

namespace GameLogic.Extension
{
    using Management;

    public static class WebExtensions
    {
        /// <summary>
        /// 데이터 바이너리로 직렬화
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="serializeObject"></param>
        /// <returns></returns>
        public static byte[] ToSerialize<T>(this T serializeObject, SerializationOptions options = SerializationOptions.SuppressTypeInformation) where T : class
        {
            byte[] data = null;
            using (var stream = new MemoryStream())
            {
                MsgPack.Serialize<T>(serializeObject, stream, options);

                //System.ArraySegment<byte> segment = new System.ArraySegment<byte>(stream.GetBuffer(), 0, (int)stream.Length);

                data = stream.ToArray();
            }

            if (data == null || data.Length == 0)
            {
                DLogger.Error($"WebExtensions() : {typeof(T)} Serialize 오류!");
            }
            return data;
        }

        /// <summary>
        /// 클래스 데이터로 역직렬화
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="buffer"></param>
        /// <returns></returns>
        public static T ToDeserialize<T>(this byte[] buffer, SerializationOptions options = SerializationOptions.SuppressTypeInformation) where T : class
        {
            if (buffer == null || buffer.Length == 0)
            {
                DLogger.Error($"WebExtensions.Deserialize(): {typeof(T)} 타입의 버퍼 참조가 널입니다!");
                return null;
            }

            T deserializeObject = null;
            using (var stream = new MemoryStream(buffer))
            {
                stream.Position = 0;
                deserializeObject = MsgPack.Deserialize<T>(stream, options);
                if (null == deserializeObject)
                {
                    DLogger.Error($"WebExtensions.Deserialize(): {typeof(T)} Deserialize 오류!");
                }
            }
            
            return deserializeObject;
        }

        /// <summary>
        /// 데이터 바이너리로 직렬화
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="serializeObject"></param>
        /// <returns></returns>
        public static byte[] ToSerialize(this object serializeObject, SerializationOptions options = SerializationOptions.SuppressTypeInformation)
        {
            if (serializeObject == null)
            {
                DLogger.Error("WebExtensions.Serialize() : 요청 데이터 참조가 널입니다!");
                return null;
            }

            byte[] data = null;
            using (var stream = new MemoryStream())
            {
                MsgPack.Serialize(serializeObject, stream, options);

                //System.ArraySegment<byte> segment = new System.ArraySegment<byte>(stream.GetBuffer(), 0, (int)stream.Length);

                data = stream.ToArray();
            }

            if (data == null || data.Length == 0)
            {
                DLogger.Error($"WebExtensions.ToSerialize(): {serializeObject.GetType()} Serialize 오류!");
            }
            return data;
        }

        /// <summary>
        /// 클래스 데이터로 역직렬화
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="buffer"></param>
        /// <returns></returns>
        public static object ToDeserialize(this byte[] buffer, Type objectType, SerializationOptions options = SerializationOptions.SuppressTypeInformation)
        {
            if (buffer == null || buffer.Length == 0)
            {
                DLogger.Error($"WebExtensions.ToDeserialize(): {objectType}타입의 버퍼 참조가 널입니다!");
                return null;
            }
            
            object deserializeObject = null;
            using (var stream = new MemoryStream(buffer))
            {
                stream.Position = 0;
                deserializeObject = MsgPack.Deserialize(objectType, stream, options);
                if (null == deserializeObject)
                {
                    DLogger.Error($"WebExtensions.ToDeserialize(): {objectType} Deserialize 오류!");
                }
            }

            return deserializeObject;
        }
    }
}