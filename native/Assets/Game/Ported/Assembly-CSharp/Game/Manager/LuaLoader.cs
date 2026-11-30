// Ported from the 2.1 arm64 IL2CPP code (Game.Manager.LuaLoader: .ctor, ReadFile, FindFileError). Nothing left PORT?.
// Lua comes from the lua bundle by asset path: require "a.b" -> tolua's loader makes "a/b" -> "Assets/HotRes/Lua/a/b.lua.bytes".
using LuaInterface;
using UnityEngine;

namespace Game.Manager
{
	public class LuaLoader : LuaFileUtils
	{
		public LuaLoader()
		{
			instance = this;
		}

		public override byte[] ReadFile(string fileName)
		{
			if (fileName.EndsWith(".lua"))
			{
				fileName = fileName.Substring(0, fileName.LastIndexOf("."));
			}
			fileName = fileName.Replace("//", "/").Replace("\\", "/");
			TextAsset textAsset = AssetBundleManager.Instance.LoadAsset<TextAsset>("Assets/HotRes/Lua/" + fileName + ".lua.bytes");
			if (textAsset != null)
			{
				return textAsset.bytes;
			}
			return null;
		}

		public override string FindFileError(string fileName)
		{
			return "";
		}
	}
}
