// Ported from the 2.1 arm64 build (Game.Model.Battle.BattleEnvTree incl. Env). All methods ported, incl. the .ctor
// initializers (_tree; Env.Parent = -1, Env.Values).
using System.Collections.Generic;

namespace Game.Model.Battle
{
	public class BattleEnvTree
	{
		public class Env
		{
			public int Parent = -1;

			public Dictionary<string, object> Values = new Dictionary<string, object>();
		}

		private Dictionary<int, Env> _tree = new Dictionary<int, Env>();

		// The new env's ID is its hash code.
		public int NewEnvToParent(int parentID)
		{
			Env env = new Env();
			env.Parent = parentID;
			_tree.Add(env.GetHashCode(), env);
			return env.GetHashCode();
		}

		public int NewEnv(int envID)
		{
			if (Query(envID) == null)
			{
				_tree.Add(envID, new Env());
			}
			return envID;
		}

		public void Insert(int envID, string key, object value)
		{
			Env env = Query(envID);
			if (env.Values.ContainsKey(key))
			{
				env.Values[key] = value;
			}
			else
			{
				env.Values.Add(key, value);
			}
		}

		public int AtEnvID(int envID, string key)
		{
			int outEnvID;
			object outValue;
			Query(envID, key, out outEnvID, out outValue);
			return outEnvID;
		}

		public object AtValue(int envID, string key)
		{
			int outEnvID;
			object outValue;
			Query(envID, key, out outEnvID, out outValue);
			return outValue;
		}

		// Looks the key up in the env, then up its parent chain.
		public bool Query(int envID, string key, out int outEnvID, out object outValue)
		{
			outValue = null;
			outEnvID = envID;
			for (Env env = Query(envID); env != null; env = Query(env.Parent))
			{
				if (env.Values.TryGetValue(key, out outValue))
				{
					break;
				}
				outEnvID = env.Parent;
			}
			return outValue != null;
		}

		public void Clear()
		{
			_tree.Clear();
		}

		private Env Query(int envID)
		{
			Env value = null;
			_tree.TryGetValue(envID, out value);
			return value;
		}
	}
}
