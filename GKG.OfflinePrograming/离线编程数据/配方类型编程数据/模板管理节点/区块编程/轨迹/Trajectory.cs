
using GF_Gereric;
using Griffins;
using Newtonsoft.JsonG;
using Newtonsoft.JsonG.Linq;
using System.Text;

namespace GKG
{
    /// <summary>
    /// 单条几何轨迹
    /// </summary>
    public class Trajectory
    {
        /// <summary>
        /// 轨迹ID
        /// </summary>
        public TrajectoryID TrajId { get; set; }
        /// <summary>
        /// 轨迹名称
        /// </summary>
        public string Name { get; set; } = "";

        /// <summary>
        /// 器件类型ID
        /// </summary>
        public DeviceTypeID DeviceTypeId { get; set; }

        /// <summary>
        /// 轨迹数据
        /// </summary>
        [JsonConverter(typeof(TrajectoryDataJsonConverter))]
        public TrajectoryData TrajectoryData { get; set; }

        public string ToJson()
        {
            return OfflinePrgJsonSerializer.ToJson(this);
        }

        public byte[] ToJsonBytes()
        {
            return OfflinePrgJsonSerializer.ToJsonBytes(this);
        }

        public static Trajectory FromJson(string json)
        {
            Trajectory trajectory = OfflinePrgJsonSerializer.FromJson<Trajectory>(json);
            if (trajectory != null && trajectory.TrajectoryData != null)
            {
                return trajectory;
            }

            TrajectoryLegacyJsonModel legacyJsonModel = OfflinePrgJsonSerializer.FromJson<TrajectoryLegacyJsonModel>(json);
            if (legacyJsonModel == null || (legacyJsonModel.TrajectoryType == null && string.IsNullOrEmpty(legacyJsonModel.TrajectoryDataJson)))
            {
                return trajectory ?? new Trajectory();
            }

            return new Trajectory
            {
                TrajId = legacyJsonModel.TrajId,
                Name = legacyJsonModel.Name ?? string.Empty,

                TrajectoryData = TrajectoryDataJsonConverter.DeserializeLegacy(legacyJsonModel.TrajectoryType, legacyJsonModel.TrajectoryDataJson)
            };
        }

        public static Trajectory FromJsonBytes(byte[] data)
        {
            if (data == null || data.Length == 0)
            {
                return new Trajectory();
            }

            string json = Encoding.UTF8.GetString(data);
            return FromJson(json);
        }

        private class TrajectoryLegacyJsonModel
        {
            public TrajectoryID TrajId { get; set; }

            public string Name { get; set; }

            public TrajectoryAttribute TrajAttriDic { get; set; }

            public byte[] TrajRecipeParams { get; set; }

            public TrajectoryType? TrajectoryType { get; set; }

            public string TrajectoryDataJson { get; set; }
        }
    }

    public class TrajectoryDataJsonConverter : JsonConverter
    {
        public override bool CanWrite => false;

        internal static JsonSerializer CreateConcreteTypeSerializer(JsonSerializer serializer)
        {
            JsonSerializer concreteSerializer = JsonSerializer.CreateDefault();
            foreach (JsonConverter converter in serializer.Converters)
            {
                if (converter is TrajectoryDataJsonConverter ||
                    converter is TrajectoryLineJsonConverter ||
                    converter is SingleLineJsonConverter ||
                    converter is SingleLineListJsonConverter ||
                    converter is TrajectoryFaceJsonConverter)
                {
                    continue;
                }

                concreteSerializer.Converters.Add(converter);
            }

            return concreteSerializer;
        }

        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(TrajectoryData);
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value == null)
            {
                writer.WriteNull();
                return;
            }

            CreateConcreteTypeSerializer(serializer).Serialize(writer, value);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return null;
            }

            JObject dataObj = JObject.Load(reader);
            if (dataObj.TryGetValue(nameof(TrajectoryType), out JToken typeToken))
            {
                TrajectoryType trajectoryType = typeToken.ToObject<TrajectoryType>();
                return DeserializeByType(trajectoryType, dataObj, serializer);
            }

            if (dataObj.TryGetValue(nameof(LineType), out _))
            {
                return DeserializeTrajectoryLine(dataObj, serializer);
            }

            if (dataObj.TryGetValue(nameof(FaceType), out _))
            {
                return DeserializeTrajectoryFace(dataObj, serializer);
            }

            if (dataObj.TryGetValue(nameof(TrajectoryCoating.CoatingType), out _))
            {
                return DeserializeTrajectoryCoating(dataObj, serializer);
            }

            return null;
        }

        internal static TrajectoryData DeserializeLegacy(TrajectoryType? trajectoryType, string trajectoryDataJson)
        {
            if (trajectoryType == null || string.IsNullOrEmpty(trajectoryDataJson))
            {
                return null;
            }

            JObject dataObj = JObject.Parse(trajectoryDataJson);
            return DeserializeByType(trajectoryType.Value, dataObj, JsonSerializer.CreateDefault());
        }

        private static TrajectoryData DeserializeByType(TrajectoryType trajectoryType, JObject dataObj, JsonSerializer serializer)
        {
            JsonSerializer concreteSerializer = CreateConcreteTypeSerializer(serializer);
            switch (trajectoryType)
            {
                case TrajectoryType.Dot:
                    return dataObj.ToObject<TrajectoryDot>(concreteSerializer);
                case TrajectoryType.Line:
                    return DeserializeTrajectoryLine(dataObj, concreteSerializer);
                case TrajectoryType.Face:
                    return DeserializeTrajectoryFace(dataObj, concreteSerializer);
                case TrajectoryType.Coating:
                    return DeserializeTrajectoryCoating(dataObj, concreteSerializer);
                default:
                    return null;
            }
        }

        internal static TrajectoryLine DeserializeTrajectoryLine(JObject lineObj, JsonSerializer serializer)
        {
            if (!lineObj.TryGetValue(nameof(LineType), out JToken lineTypeToken))
            {
                return null;
            }

            LineType lineType = lineTypeToken.ToObject<LineType>();
            switch (lineType)
            {
                case LineType.StraightLine:
                    return lineObj.ToObject<StraightLine>(serializer);
                case LineType.Arc:
                    return lineObj.ToObject<ArcLine>(serializer);
                case LineType.LineGroup:
                    {
                        LineGroup lineGroup = new LineGroup();
                        if (lineObj.TryGetValue(nameof(LineGroup.TrajectoryLines), out JToken trajectoryLinesToken) && trajectoryLinesToken is JArray trajectoryLinesArray)
                        {
                            foreach (JToken lineToken in trajectoryLinesArray)
                            {
                                if (lineToken is JObject singleLineObj)
                                {
                                    TrajectoryLine singleLine = DeserializeTrajectoryLine(singleLineObj, serializer);
                                    if (singleLine is SingleLine oneLine)
                                    {
                                        lineGroup.TrajectoryLines.Add(oneLine);
                                    }
                                }
                            }
                        }
                        return lineGroup;
                    }
                default:
                    return null;
            }
        }

        internal static TrajectoryFace DeserializeTrajectoryFace(JObject faceObj, JsonSerializer serializer)
        {
            if (!faceObj.TryGetValue(nameof(FaceType), out JToken faceTypeToken))
            {
                return null;
            }

            FaceType faceType = faceTypeToken.ToObject<FaceType>();
            switch (faceType)
            {
                case FaceType.Circle:
                    return faceObj.ToObject<CircleFace>(serializer);
                case FaceType.Rectangle:
                    return faceObj.ToObject<RectangleFace>(serializer);
                case FaceType.Polygon:
                    return faceObj.ToObject<PolygonFace>(serializer);
                default:
                    return null;
            }
        }

        internal static TrajectoryCoating DeserializeTrajectoryCoating(JObject coatingObj, JsonSerializer serializer)
        {
            TrajectoryCoating coating = new TrajectoryCoating();
            if (coatingObj.TryGetValue(nameof(TrajectoryCoating.ExceptType), out JToken exceptTypeToken))
            {
                coating.ExceptType = exceptTypeToken.ToObject<ExceptType>();
            }
            if (coatingObj.TryGetValue(nameof(TrajectoryCoating.CoatingType), out JToken coatingTypeToken))
            {
                coating.CoatingType = coatingTypeToken.ToObject<CoatingType>();
            }
            if (coatingObj.TryGetValue(nameof(TrajectoryCoating.CoatingShape), out JToken coatingShapeToken) && coatingShapeToken is JObject coatingShapeObj)
            {
                coating.CoatingShape = DeserializeTrajectoryFace(coatingShapeObj, serializer);
            }
            if (coatingObj.TryGetValue(nameof(TrajectoryCoating.ExceptShape), out JToken exceptShapeToken) && exceptShapeToken is JObject exceptShapeObj)
            {
                coating.ExceptShape = DeserializeTrajectoryFace(exceptShapeObj, serializer);
            }
            return coating;
        }
    }

    public class TrajectoryLineJsonConverter : JsonConverter
    {
        public override bool CanWrite => false;

        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(TrajectoryLine);
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value == null)
            {
                writer.WriteNull();
                return;
            }

            TrajectoryDataJsonConverter.CreateConcreteTypeSerializer(serializer).Serialize(writer, value);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return null;
            }

            JObject dataObj = JObject.Load(reader);
            return TrajectoryDataJsonConverter.DeserializeTrajectoryLine(dataObj, serializer);
        }
    }

    public class SingleLineJsonConverter : JsonConverter
    {
        public override bool CanWrite => false;

        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(SingleLine);
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value == null)
            {
                writer.WriteNull();
                return;
            }

            TrajectoryDataJsonConverter.CreateConcreteTypeSerializer(serializer).Serialize(writer, value);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return null;
            }

            JObject dataObj = JObject.Load(reader);
            return TrajectoryDataJsonConverter.DeserializeTrajectoryLine(dataObj, serializer) as SingleLine;
        }
    }

    public class SingleLineListJsonConverter : JsonConverter
    {
        public override bool CanWrite => false;

        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(List<SingleLine>);
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value == null)
            {
                writer.WriteNull();
                return;
            }

            TrajectoryDataJsonConverter.CreateConcreteTypeSerializer(serializer).Serialize(writer, value);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return new List<SingleLine>();
            }

            JArray dataArray = JArray.Load(reader);
            List<SingleLine> result = new List<SingleLine>();
            foreach (JToken lineToken in dataArray)
            {
                if (lineToken is JObject lineObj)
                {
                    SingleLine singleLine = TrajectoryDataJsonConverter.DeserializeTrajectoryLine(lineObj, serializer) as SingleLine;
                    if (singleLine != null)
                    {
                        result.Add(singleLine);
                    }
                }
            }
            return result;
        }
    }

    public class TrajectoryFaceJsonConverter : JsonConverter
    {
        public override bool CanWrite => false;

        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(TrajectoryFace);
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value == null)
            {
                writer.WriteNull();
                return;
            }

            TrajectoryDataJsonConverter.CreateConcreteTypeSerializer(serializer).Serialize(writer, value);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return null;
            }

            JObject dataObj = JObject.Load(reader);
            return TrajectoryDataJsonConverter.DeserializeTrajectoryFace(dataObj, serializer);
        }
    }
    public class TrajectoryList : List<Trajectory>
    {
        public Trajectory Find(TrajectoryID trajectoryID)
        {
            return this.Find((x) => { return x.TrajId == trajectoryID; });
        }
    }

    /// <summary>
    /// 轨迹ID
    /// </summary>
    [Serializable]
    public struct TrajectoryID : IDBValueConvert, IGriffinsCode, IComparable<TrajectoryID>, IJsonValueConvert
    {
        /// <summary>
        /// 使用指定值初始化 TrajectoryID 类的新实例
        /// </summary>
        /// <param name="id">字符串值</param>
        public TrajectoryID(string id)
        {
            this.id = id;
        }

        private string id;

        /// <summary>
        /// 未知
        /// </summary>
        public readonly static TrajectoryID Unknown = new TrajectoryID(string.Empty);

        /// <summary>
        /// 返回 TrajectoryID 类的此实例值的 String 表示形式
        /// </summary>
        /// <returns>TrajectoryID 类的此实例值的 String 表示形式</returns>
        public override string ToString()
        {
            return id;
        }
        /// <summary>
        /// 把字符串值转换为TrajectoryID
        /// </summary>
        /// <param name="val">字符串值</param>
        /// <returns>转换的TrajectoryID</returns>
        public static TrajectoryID Parse(string val)
        {
            return new TrajectoryID(val);
        }
        /// <summary>
        /// 确定指定的TrajectoryID是否等于当前的TrajectoryID
        /// </summary>
        /// <param name="obj">与当前的TrajectoryID比较的TrajectoryID</param>
        /// <returns>true:相等，false:不等</returns>
        public override bool Equals(object obj)
        {
            if (!(obj is TrajectoryID))
                return false;
            return (this == (TrajectoryID)obj);
        }
        /// <summary>
        /// 用作特定类型的哈希函数，适合在哈希算法和数据结构（如哈希表）中使用。
        /// </summary>
        /// <returns>当前 TrajectoryID 的哈希代码</returns>
        public override int GetHashCode()
        {
            return this.ToString().GetHashCode();
        }
        /// <summary>
        /// 比较两个MotionControlCategoryID是否相等。
        /// </summary>
        /// <param name="a">要比较的MotionControlCategoryID a</param>
        /// <param name="b">要比较的MotionControlCategoryID b</param>
        /// <returns>true:相等，false: 不等</returns>
        public static bool operator ==(TrajectoryID a, TrajectoryID b)
        {
            if (((object)a != null) && ((object)b != null))
                return (string.Compare(a.id, b.id, true) == 0);
            else if (((object)a == null) && ((object)b == null))
                return true;
            else return false;
        }
        /// <summary>
        /// 比较两个TrajectoryID是否不等。
        /// </summary>
        /// <param name="a">要比较的TrajectoryID a</param>
        /// <param name="b">要比较的TrajectoryID b</param>
        /// <returns>true:不等，false: 相等</returns>
        public static bool operator !=(TrajectoryID a, TrajectoryID b)
        {
            return (!(a == b));
        }

        #region IDBValueConvert 成员

        void IDBValueConvert.FromDBDataObject(object dbDataObject)
        {
            if (dbDataObject is string)
                this.id = (dbDataObject as string);
            else
                throw new PFException(PFExceptionErrorID.DBFieldCastException, this.GetType().ToString());

        }

        object IDBValueConvert.ToDbDataObject(Type dbDataType)
        {
            if (dbDataType.Equals(typeof(string)))
                return ToString();
            else
                throw new PFException(PFExceptionErrorID.DBFieldCastException, this.GetType().ToString());
        }

        #endregion

        #region IGriffinsCode 成员

        void IGriffinsCode.ParseFrom(string val)
        {
            this.id = val;
        }
        /// <summary>
        /// 转换成字符串方式表示的编码
        /// </summary>
        /// <returns>字符串方式表示的编码</returns>
        string IGriffinsCode.ToStrCode()
        {
            return this.ToString();
        }

        #endregion

        #region IComparable<TrajectoryID> 成员

        int IComparable<TrajectoryID>.CompareTo(TrajectoryID other)
        {
            return this.id.CompareTo(other.id);
        }

        #endregion

        #region IJsonValueConvert 成员

        void IJsonValueConvert.FromJsonDataObject(string jsonDataObject)
        {
            this.id = jsonDataObject;
        }

        string IJsonValueConvert.ToJsonDataObject()
        {
            return this.ToString();
        }

        #endregion
    }
    /// <summary>
    /// 轨迹属性ID
    /// </summary>
    [Serializable]
    public struct TrajectoryAttriID : IDBValueConvert, IGriffinsCode, IComparable<TrajectoryAttriID>, IJsonValueConvert
    {
        /// <summary>
        /// 使用指定值初始化 TrajectoryAttriID 类的新实例
        /// </summary>
        /// <param name="id">字符串值</param>
        public TrajectoryAttriID(string id)
        {
            this.id = id;
        }

        private string id;

        /// <summary>
        /// 未知
        /// </summary>
        public readonly static TrajectoryAttriID Unknown = new TrajectoryAttriID(string.Empty);

        /// <summary>
        /// 返回 TrajectoryAttriID 类的此实例值的 String 表示形式
        /// </summary>
        /// <returns>TrajectoryAttriID 类的此实例值的 String 表示形式</returns>
        public override string ToString()
        {
            return id;
        }
        /// <summary>
        /// 把字符串值转换为TrajectoryAttriID
        /// </summary>
        /// <param name="val">字符串值</param>
        /// <returns>转换的TrajectoryAttriID</returns>
        public static TrajectoryAttriID Parse(string val)
        {
            return new TrajectoryAttriID(val);
        }
        /// <summary>
        /// 确定指定的TrajectoryAttriID是否等于当前的TrajectoryAttriID
        /// </summary>
        /// <param name="obj">与当前的TrajectoryAttriID比较的TrajectoryAttriID</param>
        /// <returns>true:相等，false:不等</returns>
        public override bool Equals(object obj)
        {
            if (!(obj is TrajectoryAttriID))
                return false;
            return (this == (TrajectoryAttriID)obj);
        }
        /// <summary>
        /// 用作特定类型的哈希函数，适合在哈希算法和数据结构（如哈希表）中使用。
        /// </summary>
        /// <returns>当前 TrajectoryAttriID 的哈希代码</returns>
        public override int GetHashCode()
        {
            return this.ToString().GetHashCode();
        }
        /// <summary>
        /// 比较两个MotionControlCategoryID是否相等。
        /// </summary>
        /// <param name="a">要比较的MotionControlCategoryID a</param>
        /// <param name="b">要比较的MotionControlCategoryID b</param>
        /// <returns>true:相等，false: 不等</returns>
        public static bool operator ==(TrajectoryAttriID a, TrajectoryAttriID b)
        {
            if (((object)a != null) && ((object)b != null))
                return (string.Compare(a.id, b.id, true) == 0);
            else if (((object)a == null) && ((object)b == null))
                return true;
            else return false;
        }
        /// <summary>
        /// 比较两个TrajectoryAttriID是否不等。
        /// </summary>
        /// <param name="a">要比较的TrajectoryAttriID a</param>
        /// <param name="b">要比较的TrajectoryAttriID b</param>
        /// <returns>true:不等，false: 相等</returns>
        public static bool operator !=(TrajectoryAttriID a, TrajectoryAttriID b)
        {
            return (!(a == b));
        }

        #region IDBValueConvert 成员

        void IDBValueConvert.FromDBDataObject(object dbDataObject)
        {
            if (dbDataObject is string)
                this.id = (dbDataObject as string);
            else
                throw new PFException(PFExceptionErrorID.DBFieldCastException, this.GetType().ToString());

        }

        object IDBValueConvert.ToDbDataObject(Type dbDataType)
        {
            if (dbDataType.Equals(typeof(string)))
                return ToString();
            else
                throw new PFException(PFExceptionErrorID.DBFieldCastException, this.GetType().ToString());
        }

        #endregion

        #region IGriffinsCode 成员

        void IGriffinsCode.ParseFrom(string val)
        {
            this.id = val;
        }
        /// <summary>
        /// 转换成字符串方式表示的编码
        /// </summary>
        /// <returns>字符串方式表示的编码</returns>
        string IGriffinsCode.ToStrCode()
        {
            return this.ToString();
        }

        #endregion

        #region IComparable<TrajectoryAttriID> 成员

        int IComparable<TrajectoryAttriID>.CompareTo(TrajectoryAttriID other)
        {
            return this.id.CompareTo(other.id);
        }

        #endregion

        #region IJsonValueConvert 成员

        void IJsonValueConvert.FromJsonDataObject(string jsonDataObject)
        {
            this.id = jsonDataObject;
        }

        string IJsonValueConvert.ToJsonDataObject()
        {
            return this.ToString();
        }

        #endregion
    }
}
