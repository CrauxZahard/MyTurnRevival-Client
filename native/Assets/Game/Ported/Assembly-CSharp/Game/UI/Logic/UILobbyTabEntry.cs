// Ported from the 2.1 arm64 build (Game.UI.Logic.UILobbyTabEntry). All methods ported. Revival: none.
using DG.Tweening;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UILobbyTabEntry : UITabEntry
	{
		public RectTransform ImgIcon;

		public Text Title;

		public RectTransform RedPoint;

		private Animator anim;

		private float _iconYOffset = 10f;

		private string[] colorStrs = new string[2] { "#F7D5A6", "#FFFAAD" };

		private string[] outlineColorStrs = new string[2] { "#5A2C19", "#C45C0C" };

		private Color[] colors = new Color[2]
		{
			Color.black,
			Color.black
		};

		private Color[] outlineColors = new Color[2]
		{
			Color.black,
			Color.black
		};

		private void Awake()
		{
			RegisterMessage();
			anim = ImgIcon.GetComponent<Animator>();
		}

		private void Start()
		{
			ColorUtility.TryParseHtmlString(colorStrs[0], out colors[0]);
			ColorUtility.TryParseHtmlString(colorStrs[1], out colors[1]);
			ColorUtility.TryParseHtmlString(outlineColorStrs[0], out outlineColors[0]);
			ColorUtility.TryParseHtmlString(outlineColorStrs[1], out outlineColors[1]);
			ShowHaveRedPointEvent();
		}

		public override void OnDestroy()
		{
			base.OnDestroy();
			UnRegisterMessage();
		}

		private void RegisterMessage()
		{
			UITools.ReceiveMessage("MainUIController.OnCreateMainUIRedPointEvent", OnCheckRedPoint);
		}

		private void UnRegisterMessage()
		{
			UITools.RemoveMessage("MainUIController.OnCreateMainUIRedPointEvent", OnCheckRedPoint);
		}

		private void OnCheckRedPoint(object[] param)
		{
			ShowHaveRedPointEvent();
		}

		private bool HaveRedPoint()
		{
			CommonRedPoint[] componentsInChildren = RedPoint.GetComponentsInChildren<CommonRedPoint>();
			if (componentsInChildren != null && componentsInChildren.Length != 0)
			{
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					if (componentsInChildren[i].gameObject.activeSelf)
					{
						return true;
					}
				}
			}
			return false;
		}

		private void ShowHaveRedPointEvent()
		{
			bool flag = HaveRedPoint();
			SetTextColor(flag);
			if (anim != null)
			{
				anim.Play(flag ? "out" : "stop");
			}
		}

		private void SetTextColor(bool isIn)
		{
			Title.color = colors[isIn ? 1 : 0];
		}

		public override void SwapIn()
		{
			if (anim != null)
			{
				anim.Play("in");
			}
			if (ImgIcon != null)
			{
				ImgIcon.DOAnchorPos(new Vector2(ImgIcon.anchoredPosition.x, _iconYOffset), 0.4f).SetEase(Ease.OutQuad);
			}
			Title.gameObject.SetActive(true);
		}

		public override void SwapOut()
		{
			if (anim != null)
			{
				anim.Play("out");
			}
			if (ImgIcon != null)
			{
				ImgIcon.DOAnchorPos(new Vector2(ImgIcon.anchoredPosition.x, 0f), 0.4f).SetEase(Ease.OutQuad);
			}
			Title.gameObject.SetActive(false);
		}
	}
}
