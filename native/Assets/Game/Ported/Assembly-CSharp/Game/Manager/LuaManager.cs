// Ported from the 2.1 arm64 IL2CPP code (Game.Manager.LuaManager: all methods; .cctor is empty). Nothing left PORT?.
// Boot: MainScene.LoadAssetBundleFInish -> LuaManager.Instance.Init() -> LuaLoader, LuaState, libs, LuaBinder.Bind,
// DelegateFactory.Init, LuaCoroutine.Register, printEx/printError, Start, DoFile("Main.lua"), Main(SysPlatform.IsDebug(), "android"),
// LuaLooper. OpenLuaSocket/OpenLuaPB exist but are never called (as in the original).
// REVIVAL: the lua-protobuf sub-libraries (pb.io/pb.conv/pb.buffer/pb.slice) are not declared in our tolua's LuaDLL, so they are
// declared here (PBNative); the native libtolua must be built with starwing/lua-protobuf to have them (ours only has luaopen_pb).
using System;
using System.Runtime.InteropServices;
using System.Text;
using LuaInterface;
using UnityEngine;

namespace Game.Manager
{
	public class LuaManager : MonoBehaviour
	{
		private LuaState lua;

		private LuaLoader loader;

		private LuaLooper loop;

		private static LuaManager _instance;

		public static LuaManager Instance
		{
			get
			{
				if (_instance == null)
				{
					GameObject gameObject = new GameObject("LuaManager");
					_instance = gameObject.AddComponent<LuaManager>();
					UnityEngine.Object.DontDestroyOnLoad(gameObject);
					Debug.Log("LuaManager Created!");
				}
				return _instance;
			}
		}

		public void Init()
		{
			if (lua == null)
			{
				loader = new LuaLoader();
				lua = new LuaState();
				OpenLibs();
				lua.LuaSetTop(0);
				LuaBinder.Bind(lua);
				DelegateFactory.Init();
				LuaCoroutine.Register(lua, this);
				Register(lua);
				lua.Start();
				StartMain();
				StartLooper();
			}
		}

		private void StartLooper()
		{
			loop = base.gameObject.AddComponent<LuaLooper>();
			loop.luaState = lua;
		}

		protected void OpenCJson()
		{
			lua.LuaGetField(LuaIndexes.LUA_REGISTRYINDEX, "_LOADED");
			lua.OpenLibs(LuaDLL.luaopen_cjson);
			lua.LuaSetField(-2, "cjson");
			lua.OpenLibs(LuaDLL.luaopen_cjson_safe);
			lua.LuaSetField(-2, "cjson.safe");
		}

		private void StartMain()
		{
			lua.DoFile("Main.lua");
			LuaFunction function = lua.GetFunction("Main");
			function.Call(SysPlatform.IsDebug(), "android");
			function.Dispose();
		}

		private void OpenLibs()
		{
			lua.OpenLibs(LuaDLL.luaopen_lpeg);
			lua.OpenLibs(LuaDLL.luaopen_bit);
			lua.OpenLibs(LuaDLL.luaopen_pb);
			lua.LuaSetField(-2, "pb");
			// REVIVAL: our libtolua has only luaopen_pb (upstream tolua) and no game Lua uses pb.io/conv/buffer/slice. They are
			// left out: P/Invoke declared in hot-update code has no body under HybridCLR (ExecutionEngineException), so the
			// declarations stay below for when libtolua gets them and LuaDLL (shell) declares them.
			if (false)
			{
				lua.OpenLibs(PBNative.luaopen_pb_io);
				lua.LuaSetField(-2, "pb.io");
				lua.OpenLibs(PBNative.luaopen_pb_conv);
				lua.LuaSetField(-2, "pb.conv");
				lua.OpenLibs(PBNative.luaopen_pb_buffer);
				lua.LuaSetField(-2, "pb.buffer");
				lua.OpenLibs(PBNative.luaopen_pb_slice);
				lua.LuaSetField(-2, "pb.slice");
			}
			OpenCJson();
		}

		[MonoPInvokeCallback(typeof(LuaCSFunction))] // REVIVAL: needed for a hot-update (HybridCLR) method handed to native code
		private static int LuaOpen_Socket_Core(IntPtr L)
		{
			return LuaDLL.luaopen_socket_core(L);
		}

		[MonoPInvokeCallback(typeof(LuaCSFunction))] // REVIVAL: see LuaOpen_Socket_Core
		private static int LuaOpen_Mime_Core(IntPtr L)
		{
			return LuaDLL.luaopen_mime_core(L);
		}

		[MonoPInvokeCallback(typeof(LuaCSFunction))] // REVIVAL: see LuaOpen_Socket_Core
		private static int LuaOpen_PB(IntPtr L)
		{
			return LuaDLL.luaopen_pb(L);
		}

		[MonoPInvokeCallback(typeof(LuaCSFunction))] // REVIVAL: see LuaOpen_Socket_Core
		private static int LuaOpen_PB_IO(IntPtr L)
		{
			return PBNative.luaopen_pb_io(L);
		}

		[MonoPInvokeCallback(typeof(LuaCSFunction))] // REVIVAL: see LuaOpen_Socket_Core
		private static int LuaOpen_PB_BUFFER(IntPtr L)
		{
			return PBNative.luaopen_pb_buffer(L);
		}

		[MonoPInvokeCallback(typeof(LuaCSFunction))] // REVIVAL: see LuaOpen_Socket_Core
		private static int LuaOpen_PB_CONV(IntPtr L)
		{
			return PBNative.luaopen_pb_conv(L);
		}

		[MonoPInvokeCallback(typeof(LuaCSFunction))] // REVIVAL: see LuaOpen_Socket_Core
		private static int LuaOpen_PB_SLICE(IntPtr L)
		{
			return PBNative.luaopen_pb_slice(L);
		}

		protected void OpenLuaSocket()
		{
			LuaConst.openLuaSocket = true;
			lua.BeginPreLoad();
			lua.RegFunction("socket.core", LuaOpen_Socket_Core);
			lua.RegFunction("mime.core", LuaOpen_Mime_Core);
			lua.EndPreLoad();
		}

		protected void OpenLuaPB()
		{
			LuaConst.openLuaSocket = true;
			lua.BeginPreLoad();
			lua.RegFunction("pb", LuaOpen_PB);
			lua.RegFunction("pb.io", LuaOpen_PB_IO);
			lua.RegFunction("pb.buffer", LuaOpen_PB_BUFFER);
			lua.RegFunction("pb.conv", LuaOpen_PB_CONV);
			lua.RegFunction("pb.slice", LuaOpen_PB_SLICE);
			lua.EndPreLoad();
		}

		public void DoFile(string filename)
		{
			lua.DoFile(filename);
		}

		public void DoString(string chunk)
		{
			lua.DoString(chunk, "LuaState.cs");
		}

		public void CallFunction(string funcName, params object[] args)
		{
			LuaFunction function = lua.GetFunction(funcName);
			if (function != null)
			{
				function.Call<object[]>(args);
			}
		}

		public void LuaGC()
		{
			lua.LuaGC(LuaGCOptions.LUA_GCCOLLECT);
		}

		public void Close()
		{
			if (loop != null)
			{
				loop.Destroy();
				loop = null;
			}
			if (lua != null)
			{
				lua.Dispose();
				lua = null;
			}
			loader = null;
		}

		public LuaFunction GetFunction(string funcName)
		{
			if (lua == null)
			{
				return null;
			}
			return lua.GetFunction(funcName);
		}

		public void SetValue(string moduleName, string varName, object value)
		{
			if (!string.IsNullOrEmpty(moduleName))
			{
				varName = moduleName + "." + varName;
			}
			lua[varName] = value;
		}

		public object GetValue(string moduleName, string varName)
		{
			if (!string.IsNullOrEmpty(moduleName))
			{
				varName = moduleName + "." + varName;
			}
			return lua[varName];
		}

		public LuaTable GetTable(string name)
		{
			return lua.GetTable(name);
		}

		private void Register(LuaState L)
		{
			L.BeginModule(null);
			L.RegFunction("printEx", LuaPrintEx);
			L.RegFunction("printError", LuaPrintError);
			L.EndModule();
		}

		private static void LuaPrint(int n, StringBuilder sb, IntPtr L)
		{
			for (int i = 3; i <= n; i++)
			{
				if (LuaDLL.lua_isstring(L, i) == 1)
				{
					sb.Append(LuaDLL.lua_tostring(L, i));
				}
				else if (LuaDLL.lua_isnil(L, i))
				{
					sb.Append("nil");
				}
				else if (LuaDLL.lua_isboolean(L, i))
				{
					sb.Append(LuaDLL.lua_toboolean(L, i) ? "true" : "false");
				}
				else
				{
					IntPtr intPtr = LuaDLL.lua_topointer(L, i);
					if (intPtr == IntPtr.Zero)
					{
						sb.Append("nil");
					}
					else
					{
						sb.AppendFormat("{0}:0x{1}", LuaDLL.luaL_typename(L, i), intPtr.ToString("X"));
					}
				}
			}
		}

		[MonoPInvokeCallback(typeof(LuaCSFunction))] // REVIVAL: see LuaOpen_Socket_Core
		private static int LuaPrintEx(IntPtr L)
		{
			try
			{
				int n = LuaDLL.lua_gettop(L);
				// REVIVAL: the original takes it from LuaInterface.StringBuilderCache.Acquire(256), which our tolua copy does not have
				// (it is never released here either).
				StringBuilder stringBuilder = new StringBuilder(256);
				LuaPrint(n, stringBuilder, L);
				stringBuilder.Append(LuaDLL.lua_tostring(L, 2));
				Debug.Log(stringBuilder.ToString());
				return 0;
			}
			catch (Exception e)
			{
				return LuaDLL.toluaL_exception(L, e);
			}
		}

		[MonoPInvokeCallback(typeof(LuaCSFunction))] // REVIVAL: see LuaOpen_Socket_Core
		private static int LuaPrintError(IntPtr L)
		{
			try
			{
				int n = LuaDLL.lua_gettop(L);
				// REVIVAL: StringBuilderCache.Acquire(256) in the original, see LuaPrintEx
				StringBuilder stringBuilder = new StringBuilder(256);
				LuaPrint(n, stringBuilder, L);
				stringBuilder.Append(LuaDLL.lua_tostring(L, 2));
				Debug.LogError(stringBuilder.ToString());
				return 0;
			}
			catch (Exception e)
			{
				return LuaDLL.toluaL_exception(L, e);
			}
		}

		private void OnDestroy()
		{
			Debug.Log("~LuaManager was destroy");
			Close();
		}

		// REVIVAL: LuaDLL.luaopen_pb_io/conv/buffer/slice of the original tolua build (lua-protobuf), missing in our LuaDLL.cs.
		private static class PBNative
		{
#if !UNITY_EDITOR && UNITY_IPHONE
			private const string LUADLL = "__Internal";
#else
			private const string LUADLL = "tolua";
#endif

			[DllImport(LUADLL, CallingConvention = CallingConvention.Cdecl)]
			public static extern int luaopen_pb_io(IntPtr L);

			[DllImport(LUADLL, CallingConvention = CallingConvention.Cdecl)]
			public static extern int luaopen_pb_conv(IntPtr L);

			[DllImport(LUADLL, CallingConvention = CallingConvention.Cdecl)]
			public static extern int luaopen_pb_buffer(IntPtr L);

			[DllImport(LUADLL, CallingConvention = CallingConvention.Cdecl)]
			public static extern int luaopen_pb_slice(IntPtr L);
		}
	}
}
