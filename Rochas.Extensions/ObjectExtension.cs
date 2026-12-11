using Rochas.Extensions.Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Serialization;

namespace Rochas.Extensions
{
    public static class ObjectExtension
    {
        public static bool IsNumeric(this object value)
        {
            return double.TryParse(value.ToString(), out _);
        }

        public static bool IsMonetaryValue(this object value)
        {
            return IsNumeric(value) 
                && (value.ToString().Equals("0") 
                || value.ToString().Contains(".") 
                || value.ToString().Contains(","));
        }

        public static string ToJson(this object value)
        {
            return JsonSerializer.Serialize(value);
        }

        public static string ToXML(this object value)
        {
            StringBuilder resultText = new StringBuilder();
            XmlWriter xmlGen = XmlWriter.Create(resultText);

            var serializer = new XmlSerializer(value.GetType());

            serializer.Serialize(xmlGen, value);

            return resultText.ToString();
        }

        public static void DumpToJson(this object value, string filePath)
        {
            var jsonContent = JsonSerializer.Serialize(value);
            File.WriteAllText(filePath, jsonContent);
        }

        public static void DumpToXML(this object value, string filePath)
        {
            XmlSerializer xmlSerializer = new XmlSerializer(value.GetType());

            using var xmlWriter = XmlWriter.Create(filePath);
            xmlSerializer.Serialize(xmlWriter, value);
        }

        public static T Clone<T>(this object value)
        {
            return JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(value))!;
        }

        public static HttpContent ToHttpContent(this object value)
        {
            return new JsonContent(value);
        }

        public static object? GetDiff(this object originalObj, object changedObj)
        {
            var diffProps = originalObj.GetType().GetProperties()
                                       .Where(prp => !(prp.GetValue(changedObj, null) == null)
                                                  && !prp.GetValue(changedObj, null).Equals(prp.GetValue(originalObj, null)));

            var entries = new List<string>();
            foreach (var prop in diffProps)
            {
                var propValue = prop.GetValue(changedObj, null);

                if (propValue != null)
                    entries.Add(string.Concat("\t\"", prop.Name, "\" : ",
                                            GetJSONValue(prop.PropertyType, propValue)));
            }

            if (entries.Count == 0)
                return null;

            var jsonObj = "{\n" + string.Join(",\n", entries) + "\n}";
            return JsonSerializer.Deserialize<object>(jsonObj);
        }

        private static string? GetJSONValue(Type propType, object propValue)
        {
            if (propValue == null || propValue.GetType().Name.Equals("DBNull"))
                return null;

            var typeName = propType.Name;
            if (typeName.Equals("Boolean"))
                return propValue.ToString().ToLower();

            if (typeName.Equals("Int16") || typeName.Equals("Int32") || typeName.Equals("Int64")
                || typeName.Equals("Decimal") || typeName.Equals("Single") || typeName.Equals("Float") || typeName.Equals("Double"))
                return Convert.ToString(propValue, CultureInfo.InvariantCulture);

            if (propValue is string str)
                return JsonSerializer.Serialize(str);

            if (propValue is DateTime dateTime)
                return JsonSerializer.Serialize(dateTime.ToString("yyyy-MM-dd HH:mm:ss"));

            return JsonSerializer.Serialize(propValue, propType);
        }
    }
}
