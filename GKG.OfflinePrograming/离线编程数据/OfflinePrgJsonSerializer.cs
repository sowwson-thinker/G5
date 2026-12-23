using System.Linq;
using System.Text;
using Newtonsoft.JsonG;

namespace GKG
{
    internal static class OfflinePrgJsonSerializer
    {
        private static readonly JsonSerializerSettings _settings = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Include,
            Formatting = Formatting.None,
            Converters = new JsonConverter[]
            {
                new JsonValueConvertStringConverter()
            }
        };

        public static string ToJson<T>(T value)
        {
            return JsonConvert.SerializeObject(value, _settings);
        }

        public static byte[] ToJsonBytes<T>(T value)
        {
            return Encoding.UTF8.GetBytes(ToJson(value));
        }

        public static T FromJson<T>(string json) where T : new()
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return new T();
            }

            T obj = JsonConvert.DeserializeObject<T>(json, _settings);
            return obj ?? new T();
        }

        public static T FromJsonBytes<T>(byte[] data) where T : new()
        {
            if (data == null || data.Length == 0)
            {
                return new T();
            }

            string json = Encoding.UTF8.GetString(data);
            return FromJson<T>(json);
        }
    }

    internal class JsonValueConvertStringConverter : JsonConverter
    {
        private static Type GetJsonValueConvertInterface(Type objectType)
        {
            Type targetType = Nullable.GetUnderlyingType(objectType) ?? objectType;
            return targetType.GetInterfaces().FirstOrDefault(x => x.Name == "IJsonValueConvert");
        }

        public override bool CanConvert(Type objectType)
        {
            return GetJsonValueConvertInterface(objectType) != null;
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value == null)
            {
                writer.WriteNull();
                return;
            }

            Type interfaceType = GetJsonValueConvertInterface(value.GetType());
            string jsonValue = interfaceType?.GetMethod("ToJsonDataObject")?.Invoke(value, null)?.ToString();
            writer.WriteValue(jsonValue);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            Type targetType = Nullable.GetUnderlyingType(objectType) ?? objectType;

            if (reader.TokenType == JsonToken.Null)
            {
                return Nullable.GetUnderlyingType(objectType) != null ? null : Activator.CreateInstance(targetType);
            }

            object instance = Activator.CreateInstance(targetType);
            Type interfaceType = GetJsonValueConvertInterface(targetType);
            if (interfaceType != null)
            {
                interfaceType.GetMethod("FromJsonDataObject")?.Invoke(instance, new object[] { reader.Value?.ToString() ?? string.Empty });
            }

            return instance;
        }
    }
}
