// Ported: all. PORT?: Copy (original copies from this, not src).
using System.Collections.Generic;

namespace Game.UI.UIMgr
{
	public class Bundle
	{
		private Dictionary<string, object> _mData = new Dictionary<string, object>();

		private Dictionary<string, object[]> _mDatas = new Dictionary<string, object[]>();

		public Bundle PutInt(string key, int val)
		{
			_mData[key] = val;
			return this;
		}

		public int GetInt(string key)
		{
			object value = 0;
			_mData.TryGetValue(key, out value);
			if (value == null)
			{
				return 0;
			}
			return (int)value;
		}

		public Bundle PutFloat(string key, float val)
		{
			_mData[key] = val;
			return this;
		}

		public float GetFloat(string key)
		{
			object value = 0;
			_mData.TryGetValue(key, out value);
			if (value == null)
			{
				return 0f;
			}
			return (float)value;
		}

		public Bundle PutBool(string key, bool val)
		{
			_mData[key] = val;
			return this;
		}

		public bool GetBool(string key)
		{
			object value = 0;
			_mData.TryGetValue(key, out value);
			if (value == null)
			{
				return false;
			}
			return (bool)value;
		}

		public Bundle PutString(string key, string val)
		{
			_mData[key] = val;
			return this;
		}

		public string GetString(string key)
		{
			object value = 0;
			_mData.TryGetValue(key, out value);
			return (string)value;
		}

		public Bundle PutObject<T>(string key, T val)
		{
			_mData[key] = val;
			return this;
		}

		public T GetObject<T>(string key)
		{
			object value = null;
			_mData.TryGetValue(key, out value);
			return (T)value;
		}

		public Bundle PutObject(string key, object val)
		{
			_mData[key] = val;
			return this;
		}

		public object GetObject(string key)
		{
			object value = 0;
			_mData.TryGetValue(key, out value);
			return value;
		}

		public Bundle PutObjects(string key, params object[] vals)
		{
			_mDatas[key] = vals;
			return this;
		}

		public object[] GetObjects(string key)
		{
			object[] value = new object[0];
			_mDatas.TryGetValue(key, out value);
			return value;
		}

		public bool KeyPairs(out Dictionary<string, object> keyValues1, out Dictionary<string, object[]> keyValues2)
		{
			keyValues1 = _mData;
			keyValues2 = _mDatas;
			if (_mData.Count > 0)
			{
				return true;
			}
			return _mDatas.Count > 0;
		}

		public void Copy(Bundle src)
		{
			Dictionary<string, object> keyValues1;
			Dictionary<string, object[]> keyValues2;
			// PORT?: the original really calls this.KeyPairs, not src.KeyPairs (Copy re-sets this bundle's own entries
			// while enumerating them); kept as is.
			if (src == null || !KeyPairs(out keyValues1, out keyValues2))
			{
				return;
			}
			foreach (KeyValuePair<string, object> item in keyValues1)
			{
				_mData[item.Key] = item.Value;
			}
			foreach (KeyValuePair<string, object[]> item2 in keyValues2)
			{
				_mDatas[item2.Key] = item2.Value;
			}
		}

		public bool HaveData()
		{
			if (_mData.Count > 0)
			{
				return true;
			}
			return _mDatas.Count > 0;
		}
	}
}
