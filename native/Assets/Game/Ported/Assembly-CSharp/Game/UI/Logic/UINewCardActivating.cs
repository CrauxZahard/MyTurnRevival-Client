// Ported from the 2.1 arm64 build (Game.UI.Logic.UINewCardActivating). All methods ported.
// Virtual calls resolved by vtable slot: 17 InitUI, 18 OnClose, 19 get_DELAY_TIME (base: 1f).
using System;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public abstract class UINewCardActivating : BaseLayer, INewCardActivating
	{
		public const string CardActivatingModelKey = "CardActivatingModel";

		public const string CallbackKey = "Callback";

		public Image Background;

		public Text NameTxt;

		public Text NameOverlayTxt;

		public Text DescriptionTxt;

		public Button CloseButton;

		public Canvas UICanvas;

		public SortingGroup BackgroundLayer;

		public SortingGroup ForegroundLayer;

		private const string BACKGROUND_ASSET_PATH = "SglPic_HeroSkinBG";

		protected NewCardActivatingModel.NewCardItem _cardItem;

		protected Action _callback;

		protected virtual float DELAY_TIME
		{
			get
			{
				return 1f;
			}
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_cardItem = extras.GetObject<NewCardActivatingModel.NewCardItem>("CardActivatingModel");
				_callback = extras.GetObject<Action>("Callback");
			}
			AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.ItemGet.ToString(), null, false, true);
			InitUI();
		}

		public override void OnExit()
		{
			base.OnExit();
			CancelInvoke("OnViewTouchEnabled");
			if (_callback != null)
			{
				_callback();
			}
		}

		protected virtual void InitUI()
		{
			if (_cardItem == null)
			{
				return;
			}
			SetTouchEnabled(false);
			NameTxt.text = _cardItem.Name;
			NameOverlayTxt.text = _cardItem.Name;
			DescriptionTxt.text = _cardItem.Description;
			LoadImage(Background, LoadConfigMgr.GetResourceCode("SglPic_HeroSkinBG"));
			Invoke("OnViewTouchEnabled", DELAY_TIME);
			SortLayers();
		}

		protected static void LoadImage(Image img, string path, bool nativeSize = false)
		{
			if (string.IsNullOrEmpty(path) || img == null)
			{
				return;
			}
			Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(path);
			if (sprite != null)
			{
				img.sprite = sprite;
				if (nativeSize)
				{
					img.SetNativeSize();
				}
			}
		}

		public abstract void OnClose();

		protected void SetTouchEnabled(bool enable = true)
		{
			if (CloseButton != null)
			{
				CloseButton.enabled = enable;
			}
		}

		protected void OnViewTouchEnabled()
		{
			SetTouchEnabled(true);
		}

		protected void SortLayers()
		{
			int sortingOrder = _uiRootCanvas.sortingOrder;
			if (BackgroundLayer != null)
			{
				BackgroundLayer.sortingOrder = sortingOrder;
			}
			if (UICanvas != null)
			{
				UICanvas.sortingOrder = sortingOrder + 1;
			}
			if (ForegroundLayer != null)
			{
				ForegroundLayer.sortingOrder = sortingOrder + 2;
			}
		}

		public void OnParticleSystemStoppedEvent()
		{
		}

		public void OnCloseClicked()
		{
			OnClose();
		}
	}
}
