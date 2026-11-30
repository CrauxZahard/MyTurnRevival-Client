// Ported: all. Nothing left PORT?.
using System.Collections.Generic;

namespace MojoUnity
{
	public class JsonValue
	{
		public readonly JsonType type;

		private object objectValue;

		private double numberValue;

		public JsonValue(JsonType type, object value)
		{
			this.type = type;
			objectValue = value;
		}

		public JsonValue(JsonType type, double value)
		{
			this.type = type;
			numberValue = value;
		}

		public Dictionary<string, JsonValue> AsObject()
		{
			DebugTool.Assert(type == JsonType.Object, "JsonValue type is not Object !");
			return objectValue as Dictionary<string, JsonValue>;
		}

		public JsonValue AsObjectGet(string key)
		{
			DebugTool.Assert(type == JsonType.Object, "JsonValue type is not Object !");
			JsonValue value;
			if ((objectValue as Dictionary<string, JsonValue>).TryGetValue(key, out value))
			{
				return value;
			}
			return null;
		}

		public Dictionary<string, JsonValue> AsObjectGetObject(string key)
		{
			JsonValue jsonValue = AsObjectGet(key);
			if (jsonValue != null)
			{
				return jsonValue.AsObject();
			}
			return null;
		}

		public List<JsonValue> AsObjectGetArray(string key)
		{
			JsonValue jsonValue = AsObjectGet(key);
			if (jsonValue != null)
			{
				return jsonValue.AsArray();
			}
			return null;
		}

		public string AsObjectGetString(string key)
		{
			JsonValue jsonValue = AsObjectGet(key);
			if (jsonValue != null)
			{
				return jsonValue.AsString();
			}
			return null;
		}

		public float AsObjectGetFloat(string key, float defaultValue)
		{
			JsonValue jsonValue = AsObjectGet(key);
			if (jsonValue != null)
			{
				return jsonValue.AsFloat();
			}
			return defaultValue;
		}

		public float AsObjectGetFloat(string key)
		{
			return AsObjectGet(key).AsFloat();
		}

		public int AsObjectGetInt(string key, int defaultValue)
		{
			JsonValue jsonValue = AsObjectGet(key);
			if (jsonValue != null)
			{
				return jsonValue.AsInt();
			}
			return defaultValue;
		}

		public int AsObjectGetInt(string key)
		{
			return AsObjectGet(key).AsInt();
		}

		public bool AsObjectGetBool(string key, bool defaultValue)
		{
			JsonValue jsonValue = AsObjectGet(key);
			if (jsonValue != null)
			{
				return jsonValue.AsBool();
			}
			return defaultValue;
		}

		public bool AsObjectGetBool(string key)
		{
			return AsObjectGet(key).AsBool();
		}

		public bool AsObjectGetIsNull(string key)
		{
			JsonValue jsonValue = AsObjectGet(key);
			if (jsonValue != null)
			{
				return jsonValue.type == JsonType.Null;
			}
			return false;
		}

		public List<JsonValue> AsArray()
		{
			DebugTool.Assert(type == JsonType.Array, "JsonValue type is not Array !");
			return objectValue as List<JsonValue>;
		}

		public JsonValue AsArrayGet(int index)
		{
			DebugTool.Assert(type == JsonType.Array, "JsonValue type is not Array !");
			return (objectValue as List<JsonValue>)[index];
		}

		public Dictionary<string, JsonValue> AsArrayGetObject(int index)
		{
			return AsArrayGet(index).AsObject();
		}

		public List<JsonValue> AsArrayGetArray(int index)
		{
			return AsArrayGet(index).AsArray();
		}

		public string AsArrayGetString(int index)
		{
			return AsArrayGet(index).AsString();
		}

		public float AsArrayGetFloat(int index)
		{
			return AsArrayGet(index).AsFloat();
		}

		public int AsArrayGetInt(int index)
		{
			return AsArrayGet(index).AsInt();
		}

		public bool AsArrayGetBool(int index)
		{
			return AsArrayGet(index).AsBool();
		}

		public bool AsArrayGetIsNull(int index)
		{
			return AsArrayGet(index).type == JsonType.Null;
		}

		public string AsString()
		{
			DebugTool.Assert(type == JsonType.String, "JsonValue type is not String !");
			return objectValue as string;
		}

		public float AsFloat()
		{
			DebugTool.Assert(type == JsonType.Number, "JsonValue type is not Number !");
			return (float)numberValue;
		}

		public int AsInt()
		{
			DebugTool.Assert(type == JsonType.Number, "JsonValue type is not Number !");
			return (int)numberValue;
		}

		public bool AsBool()
		{
			DebugTool.Assert(type == JsonType.Bool, "JsonValue type is not Bool !");
			return numberValue > 0.0;
		}

		public bool IsNull()
		{
			return type == JsonType.Null;
		}
	}
}
