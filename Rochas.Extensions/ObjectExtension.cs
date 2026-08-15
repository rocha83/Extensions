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
            var rawValue = value?.ToString();

            if (string.IsNullOrWhiteSpace(rawValue))
                return false;

            if (double.TryParse(rawValue, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out _))
                return true;

            if (double.TryParse(rawValue, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out _))
                return true;

            // Handles pt-BR style separators (ex.: "1.234,56")
            var normalized = rawValue.Replace(".", string.Empty).Replace(",", ".");
            return double.TryParse(normalized, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out _);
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
            return JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(value));
        }

        public static HttpContent ToHttpContent(this object value)
        {
            return new JsonContent(value);
        }

        public static object? GetDiff(this object originalObj, object changedObj)
        {
            var diffProps = originalObj.GetType().GetProperties()
                                       .Where(prp => prp.GetValue(changedObj, null) != null
                                                  && !prp.GetValue(changedObj, null).Equals(prp.GetValue(originalObj, null)));

            if (diffProps.Count() == 0)
                return null;

            var diffProjection = new Dictionary<string, object?>();

            foreach (var prop in diffProps)
            {
                var propValue = prop.GetValue(changedObj, null);

                if (propValue != null)
                    diffProjection.Add(prop.Name, propValue);
            }

            if (diffProjection.Count == 0)
                return null;

            return JsonSerializer.SerializeToElement(diffProjection);
        }
    }
}
