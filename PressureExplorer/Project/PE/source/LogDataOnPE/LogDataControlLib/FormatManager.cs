using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace RWeb6.UI.Windows.LogDataControlLib
{
    public class FormatManager
    {
        public const string FORMAT_NAMESPACE = @"http://www.jawasoft.com/RWeb/LogCurveModule/ChartFormat";
        public static StringBuilder SaveFormat(Format format)
        {
            //TODO: exception handling
            XmlSerializer serializer = getSerializer();
            StringBuilder sb = new StringBuilder();
            serializer.Serialize(new StringWriter(sb), format, CurveFormatNamespaces);
            return sb;
        }

        public static Format LoadFormat(string formatFile)
        {
            XmlSerializer serializer = getSerializer();
            Format format = (Format)serializer.Deserialize(new StringReader(formatFile));
            return format;
        }


        public static CurveFormat LoadCurveFormat(string formatFile)
        {
            XmlSerializer serializer = getSerializer();
            CurveFormat format = (CurveFormat)serializer.Deserialize(new StringReader(formatFile));
            return format;
        }


        private static XmlSerializer getSerializer()
        {
            XmlSerializer serializer = new XmlSerializer(typeof(Format), FORMAT_NAMESPACE);
            return serializer;
        }

        private static XmlSerializerNamespaces curveFormatNamespaces;
        public static XmlSerializerNamespaces CurveFormatNamespaces
        {
            get
            {
                if (curveFormatNamespaces == null)
                {
                    curveFormatNamespaces = new XmlSerializerNamespaces();
                    //curveFormatNamespaces.Add("Format", FORMAT_NAMESPACE);
                }
                return curveFormatNamespaces;
            }
        }

    }
}
