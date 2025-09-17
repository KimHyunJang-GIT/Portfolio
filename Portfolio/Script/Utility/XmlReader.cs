using UnityEngine;
using System.Collections.Generic;

// xml
using System.Xml;
using System.Xml.Serialization;
using System.IO;
using System.Text;

using System.Globalization;
using System.Text.RegularExpressions;


namespace Portfolio.Utils
{
    /// <summary>
    /// dictionary collection xml serialize
    /// </summary>
    /// <typeparam name="TKey"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    [XmlRoot("dictionary")]
    public class SerializableDictionary<TKey, TValue> : Dictionary<TKey, TValue>, IXmlSerializable
    {
        public System.Xml.Schema.XmlSchema GetSchema()
        {
            return null;
        }

        public void ReadXml(System.Xml.XmlReader reader)
        {
            XmlSerializer keySerializer = new XmlSerializer(typeof(TKey));
            XmlSerializer valueSerializer = new XmlSerializer(typeof(TValue));

            //Debug.Log("SerializableDictionary ReadXml");

            bool wasEmpty = reader.IsEmptyElement;
            reader.Read();

            if (wasEmpty)
                return;

            while (reader.NodeType != System.Xml.XmlNodeType.EndElement)
            {
                reader.ReadStartElement("item");

                //Debug.Log("SerializableDictionary item");
            
                reader.ReadStartElement("key");
                //Debug.Log("SerializableDictionary key");

                TKey key = (TKey)keySerializer.Deserialize(reader);
                reader.ReadEndElement();

                reader.ReadStartElement("value");
                TValue value = (TValue)valueSerializer.Deserialize(reader);
                reader.ReadEndElement();

                this.Add(key, value);

                reader.ReadEndElement();
                reader.MoveToContent();
            }
            reader.ReadEndElement();
        }

        public void WriteXml(System.Xml.XmlWriter writer)
        {
            XmlSerializer keySerializer = new XmlSerializer(typeof(TKey));
            XmlSerializer valueSerializer = new XmlSerializer(typeof(TValue));

            foreach (TKey key in this.Keys)
            {
                writer.WriteStartElement("item");
                writer.WriteStartElement("key");
                keySerializer.Serialize(writer, key);

                writer.WriteEndElement();
                writer.WriteStartElement("value");
                TValue value = this[key];
                valueSerializer.Serialize(writer, value);
                writer.WriteEndElement();

                writer.WriteEndElement();
            }
        }
    }

    /// <summary>
    /// xml serialize helper class
    /// </summary>
    public static class XmlHelpers
    {
        //XmlSerializer xmlSerializer = new XmlSerializer(typeof(BuffDocument));
        //using (StreamWriter wr = new StreamWriter(filePath))
        //{
        //    xmlSerializer.Serialize(wr, this);
        // }    

        public static void SerializeObject<T>(string filename, object o)
        {
            XmlSerializer xs = new XmlSerializer(typeof(T));
            using (XmlTextWriter xtw = new XmlTextWriter(filename, Encoding.UTF8))
            {
                xs.Serialize(xtw, o);
            }

            //MemoryStream ms = new MemoryStream();
            //XmlSerializer xs = new XmlSerializer(typeof(T));
            //XmlTextWriter xtw = new XmlTextWriter(ms, Encoding.UTF8);
            //xs.Serialize(xtw, o);
            //ms = (MemoryStream)xtw.BaseStream;
            //return StringHelpers.UTF8ByteArrayToString(ms.ToArray());
        }

        public static void DeserializeObject<T>(string xml, ref T obj)
        {
            XmlSerializer xs = new XmlSerializer(typeof(T));
            MemoryStream ms = new MemoryStream(StringHelpers.StringToUTF8ByteArray(xml));
            //Debug.Log("DeserializeObject MemoryStream");
         
            using (XmlTextWriter xtw = new XmlTextWriter(ms, Encoding.UTF8))
            {
                //Debug.Log("DeserializeObject Deserialize");

                obj = (T)xs.Deserialize(ms);
            }

            //XmlSerializer xs = new XmlSerializer(typeof(T));
            //MemoryStream ms = new MemoryStream(StringHelpers.StringToUTF8ByteArray(xml));
            //XmlTextWriter xtw = new XmlTextWriter(ms, Encoding.UTF8);
            //return (T)xs.Deserialize(ms);
        }
    }

    /// <summary>
    /// string helper class
    /// </summary>
    public static class StringHelpers
    {
        public static string UTF8ByteArrayToString(byte[] characters)
        {
            UTF8Encoding encoding = new UTF8Encoding();
            string constructedString = encoding.GetString(characters);
            return (constructedString);
        }

        public static byte[] StringToUTF8ByteArray(string pXmlString)
        {
            UTF8Encoding encoding = new UTF8Encoding();
            byte[] byteArray = encoding.GetBytes(pXmlString);
            return byteArray;
        }

        public static string GetTextWithoutBOM(TextAsset textAsset)
        {
            MemoryStream memoryStream = new MemoryStream(textAsset.bytes);
            StreamReader streamReader = new StreamReader(memoryStream, true);
            string result = streamReader.ReadToEnd();

            streamReader.Close();
            memoryStream.Close();
            return result;
        }

		// escape char decode
		//	name = LanguageMgr.DecodeEncodeNonAsciiChars(list[i].Obj.GetString( "name" ) );							
		//	byte[] byteArray = System.Text.Encoding.UTF8.GetBytes(name);								
		//	friendinfo.name = System.Text.Encoding.UTF8.GetString(byteArray) ;

		public static string DecodeEscapeChars( string value )
		{
			return Regex.Replace(
				value,
				@"\\u(?<Value>[a-zA-Z0-9]{4})",
				m => {
				return ((char) int.Parse( m.Groups["Value"].Value, NumberStyles.HexNumber )).ToString();
			} );
		}
    }

}