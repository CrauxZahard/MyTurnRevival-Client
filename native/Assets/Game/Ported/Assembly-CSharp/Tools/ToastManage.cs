// Ported: all (incl. .cctor ToastPrefabPath). Nothing left PORT?.
using System.Collections.Generic;
using Game.Manager;
using UnityEngine;

namespace Tools
{
	public class ToastManage : MonoBehaviour
	{
		public enum ToastEvent
		{
			ADD_HP = 0,
			SUB_HP = 1,
			SUB_HP_RESIST = 2,
			SUB_HP_RESTRAIN = 3,
			ADD_HPEX = 4,
			SUB_HPEX = 5,
			ADD_BUFF = 6,
			SUB_BUFF = 7,
			UP_BUFF = 8,
			ADD_RAGE = 9,
			SUB_RAGE = 10
		}

		public enum ToastType
		{
			GameManaTips = 0,
			HurtValueNormal = 1,
			ToastImage = 2,
			ToastText = 3,
			Default = 4
		}

		public enum Kind
		{
			World = 0,
			Top = 1
		}

		public static string[] ToastPrefabPath = new string[5] { "UI_Common_Toast_Tips_Prefab", "UI_Battle_Toast_TextValue_Prefab", "UI_Battle_Toast_Image_Prefab", "UI_Battle_Toast_Text_Prefab", string.Empty };

		private static ToastManage mInstance;

		public const string CANVAS_PARENT_DEFAULT = "LayerUI";

		private Dictionary<GameObject, ToastPlayer> _mToasts = new Dictionary<GameObject, ToastPlayer>();

		public static ToastManage Instance
		{
			get
			{
				return mInstance;
			}
		}

		private void Awake()
		{
			if (mInstance != null)
			{
				if (base.gameObject != null)
				{
					GameObjectExpand.Destroy(base.gameObject, 0f);
				}
			}
			else
			{
				mInstance = this;
				UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			}
		}

		public static ToastManage Create()
		{
			if (!(Instance != null))
			{
				new GameObject("ToastManage").AddComponent<ToastManage>();
			}
			return Instance;
		}

		public static Toast Play(ToastType toastType, GameObject parentNode = null)
		{
			if (Instance == null)
			{
				Create();
			}
			AnimatorTools animatorTools = AnimatorTools.CreateAnimator(LoadConfigMgr.GetResourceCode(ToastPrefabPath[(int)toastType]));
			Toast component = animatorTools.GetComponent<Toast>();
			component.ToastAnim = animatorTools;
			component.ParentNode = parentNode;
			Instance.AddAndPlayToast(component);
			return component;
		}

		public static void MakeBattleUIText(string str, GameObject parentNode)
		{
			if (!string.IsNullOrEmpty(str))
			{
				(Play(ToastType.ToastText, parentNode) as ToastText).text.text = str;
			}
		}

		public static void MakeUIText(string str)
		{
			if (!string.IsNullOrEmpty(str))
			{
				(Play(ToastType.GameManaTips) as GameManaTips).text.text = str;
			}
		}

		private void AddAndPlayToast(Toast toast)
		{
			Kind kind;
			if (toast.ParentNode == null)
			{
				toast.ParentNode = GameObject.Find("LayerUI");
				kind = Kind.Top;
			}
			else
			{
				kind = Kind.World;
			}
			ToastPlayer value = null;
			if (!_mToasts.TryGetValue(toast.ParentNode, out value))
			{
				// The original passes the Kind as the PlayMode (Top -> LastPlayEnd, World -> MinPlayTick).
				value = ToastPlayer.Create((ToastPlayer.PlayMode)kind);
				value.SetParent(toast.ParentNode, kind);
				_mToasts.Add(toast.ParentNode, value);
				value.enabled = false;
			}
			value.Play(toast);
		}

		private void Run()
		{

		}

		private string GetTypeName(ToastType t)
		{
			return LoadConfigMgr.GetResourceCode(ToastPrefabPath[(int)t]);
		}
	}
}
