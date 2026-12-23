using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace GKG
{
    /// <summary>
    /// 视觉公共契约的稳定 JSON 序列化入口。
    /// </summary>
    public static class VisionContractJson
    {
        private static readonly JsonSerializerSettings Settings = CreateSettings();

        public static string Serialize(object value)
        {
            return JsonConvert.SerializeObject(value, Formatting.None, Settings);
        }

        public static T? Deserialize<T>(string json)
        {
            return JsonConvert.DeserializeObject<T>(json, Settings);
        }

        private static JsonSerializerSettings CreateSettings()
        {
            var settings = new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Include,
                MissingMemberHandling = MissingMemberHandling.Ignore
            };
            settings.Converters.Add(new ROIBaseJsonConverter());
            settings.Converters.Add(new DetectionPassBaseJsonConverter());
            return settings;
        }
    }

    internal sealed class ROIBaseJsonConverter : JsonConverter<ROIBase>
    {
        public override void WriteJson(JsonWriter writer, ROIBase? value, JsonSerializer serializer)
        {
            if (value == null)
            {
                writer.WriteNull();
                return;
            }

            var json = new JObject
            {
                [nameof(ROIBase.ROIType)] = (int)value.ROIType
            };

            switch (value)
            {
                case ROIRect rect:
                    json[nameof(ROIRect.LeftTopPoint)] = JToken.FromObject(rect.LeftTopPoint, serializer);
                    json[nameof(ROIRect.RightBottomPoint)] = JToken.FromObject(rect.RightBottomPoint, serializer);
                    json[nameof(ROIRect.Angle)] = rect.Angle;
                    break;
                case ROICircle circle:
                    json[nameof(ROICircle.CircleCenter)] = JToken.FromObject(circle.CircleCenter, serializer);
                    json[nameof(ROICircle.Radius)] = circle.Radius;
                    break;
                case ROIPolygon polygon:
                    json[nameof(ROIPolygon.VertexPoints)] = JToken.FromObject(polygon.VertexPoints, serializer);
                    break;
            }

            json.WriteTo(writer);
        }

        public override ROIBase? ReadJson(JsonReader reader, Type objectType, ROIBase? existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return null;
            }

            JObject json = JObject.Load(reader);
            ROIType type = ReadEnum(json[nameof(ROIBase.ROIType)], ROIType.Rect);
            // 旧版本圆形 ROI 错误地保存为 Rect，按其明确的圆字段修复。
            if (type == ROIType.Rect && json[nameof(ROICircle.CircleCenter)] != null
                && json[nameof(ROICircle.Radius)] != null && json[nameof(ROIRect.LeftTopPoint)] == null)
                type = ROIType.Circle;
            ROIBase result = type switch
            {
                ROIType.Circle => new ROICircle(),
                ROIType.Polygon => new ROIPolygon(),
                _ => new ROIRect()
            };

            using JsonReader objectReader = json.CreateReader();
            serializer.Populate(objectReader, result);
            return result;
        }

        private static TEnum ReadEnum<TEnum>(JToken? token, TEnum fallback) where TEnum : struct, Enum
        {
            if (token == null)
            {
                return fallback;
            }

            if (token.Type == JTokenType.Integer)
            {
                return (TEnum)Enum.ToObject(typeof(TEnum), token.Value<int>());
            }

            return Enum.TryParse(token.Value<string>(), true, out TEnum value) ? value : fallback;
        }
    }

    internal sealed class DetectionPassBaseJsonConverter : JsonConverter<DetectionPassBase>
    {
        public override void WriteJson(JsonWriter writer, DetectionPassBase? value, JsonSerializer serializer)
        {
            if (value == null)
            {
                writer.WriteNull();
                return;
            }

            var json = new JObject
            {
                [nameof(DetectionPassBase.PassType)] = (int)value.PassType,
                [nameof(DetectionPassBase.ConditionType)] = (int)value.ConditionType
            };

            switch (value)
            {
                case TotalAreaDetectionPass total:
                    json[nameof(total.MinArea)] = total.MinArea;
                    json[nameof(total.MaxArea)] = total.MaxArea;
                    break;
                case GlueSpotCountDetectionPass count:
                    json[nameof(count.MinCount)] = count.MinCount;
                    json[nameof(count.MaxCount)] = count.MaxCount;
                    break;
                case MaxGlueSpotAreaDetectionPass maxArea:
                    json[nameof(maxArea.MinArea)] = maxArea.MinArea;
                    json[nameof(maxArea.MaxArea)] = maxArea.MaxArea;
                    break;
                case GlueSpotDetectionPass spot:
                    json[nameof(spot.MinDiameter)] = spot.MinDiameter;
                    json[nameof(spot.MaxDiameter)] = spot.MaxDiameter;
                    json[nameof(spot.MaxOffsetXNeg)] = spot.MaxOffsetXNeg;
                    json[nameof(spot.MaxOffsetXPos)] = spot.MaxOffsetXPos;
                    json[nameof(spot.MaxOffsetYNeg)] = spot.MaxOffsetYNeg;
                    json[nameof(spot.MaxOffsetYPos)] = spot.MaxOffsetYPos;
                    break;
                case MissingGlueSpotDetectionPass missing:
                    json[nameof(missing.MinArea)] = missing.MinArea;
                    json[nameof(missing.MaxArea)] = missing.MaxArea;
                    break;
            }

            json.WriteTo(writer);
        }

        public override DetectionPassBase? ReadJson(JsonReader reader, Type objectType, DetectionPassBase? existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return null;
            }

            JObject json = JObject.Load(reader);
            DetectionPassType type = ReadEnum(json[nameof(DetectionPassBase.PassType)], DetectionPassType.DisableDection);
            DetectionPassBase result = TwoDResultBasePassFactory.Create(type);
            using JsonReader objectReader = json.CreateReader();
            serializer.Populate(objectReader, result);
            return result;
        }

        private static TEnum ReadEnum<TEnum>(JToken? token, TEnum fallback) where TEnum : struct, Enum
        {
            if (token == null)
            {
                return fallback;
            }

            if (token.Type == JTokenType.Integer)
            {
                return (TEnum)Enum.ToObject(typeof(TEnum), token.Value<int>());
            }

            return Enum.TryParse(token.Value<string>(), true, out TEnum value) ? value : fallback;
        }
    }

    internal static class TwoDResultBasePassFactory
    {
        public static DetectionPassBase Create(DetectionPassType type)
        {
            return type switch
            {
                DetectionPassType.TotalAreaDetection => new TotalAreaDetectionPass(),
                DetectionPassType.GlueSpotCountDetection => new GlueSpotCountDetectionPass(),
                DetectionPassType.MaxGlueSpotAreaDetection => new MaxGlueSpotAreaDetectionPass(),
                DetectionPassType.GlueSpotDetection => new GlueSpotDetectionPass(),
                DetectionPassType.MissingGlueSpotDetection => new MissingGlueSpotDetectionPass(),
                _ => new DisableDetectionPass()
            };
        }
    }
}
