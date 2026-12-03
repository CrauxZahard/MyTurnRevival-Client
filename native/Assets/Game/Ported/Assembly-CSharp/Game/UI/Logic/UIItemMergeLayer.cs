// Ported from the 2.1 arm64 build (Game.UI.Logic.UIItemMergeLayer). All methods ported, incl. the lambdas
// <CreateVfx>b__32_0, <PlayAnimFinish>b__34_0, <PlayCardScaleAnim>b__37_0, <PlayProgressAnim>b__39_0,
// <>c__DisplayClass33_0 (RefreshItemNumText per item) and <>c__DisplayClass36_0 (item scale callback), and the .ctor
// initializers. vfxPlayTime read from global-metadata (<PrivateImplementationDetails>.A45179AD...: 0.6, 1.2, 1.8);
// tween float literals read from the .so.
using System;
using Game.Config;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using DG.Tweening;
using TMPro;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIItemMergeLayer : BaseDialogLayer
	{
		[Serializable]
		public struct PathNode
		{
			public Transform[] points;
		}

		public Transform vfxParent;

		private string[] vfxs = new string[3] { "UI_Lobby_Basic_ItemMerge_01_Fx", "UI_Lobby_Basic_ItemMerge_02_Fx", "UI_Lobby_Basic_ItemMerge_03_Fx" };

		private string[] vfxsFullColor = new string[3] { "UI_Lobby_Basic_ItemMerge_Rainbow_01_Fx", "UI_Lobby_Basic_ItemMerge_Rainbow_02_Fx", "UI_Lobby_Basic_ItemMerge_Rainbow_03_Fx" };

		private float _itemProgressAnimTime;

		private float[] vfxPlayTime = new float[3] { 0.6f, 1.2f, 1.8f };

		private float vfxDelayTime = 1.1f;

		private RecycleAsset vfxObj;

		public const string MagicDustItemIdKey = "MagicDustItemId";

		public const string AwardKey = "Award";

		public const string OnClickCallBackKey = "OnClickCallBack";

		public Image Icon;

		public RectTransform CardTran;

		public RectTransform ItemTran;

		public TextMeshProUGUI TextCardNum;

		public TextMeshProUGUI TextItemNum;

		public GameObject CardMaskVfx;

		private Action _onClickCallBack;

		private int _magicDustItemId;

		private AwardModel _awardModel;

		private CommonCardItem _commonCardItem;

		private Animator _animMain;

		private int _itemColorType;

		private int _itemNum;

		private UIMagicDustAsh _UIMagicDustAsh;

		private readonly string[] ashColors = new string[6] { "#4D4845B4", "#8C6E17B4", "#8C1717B4", "#17438CB4", "#368C17B4", "#86178CB4" };

		private const string progressGrowAudio = "StarRaise";

		private int progressGrowAudioID;

		private void Awake()
		{
			_animMain = GetComponent<Animator>();
			_UIMagicDustAsh = CardMaskVfx.GetComponent<UIMagicDustAsh>();
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_magicDustItemId = extras.GetInt("MagicDustItemId");
				_awardModel = extras.GetObject<AwardModel>("Award");
				_onClickCallBack = (Action)extras.GetObject("OnClickCallBack");
			}
			if (_awardModel != null)
			{
				InitUI();
			}
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			if (vfxObj != null)
			{
				vfxObj.DoRecycle();
			}
		}

		private void InitUI()
		{
			if (_awardModel.OverviewItemList != null && _awardModel.OverviewItemList.Count >= 1)
			{
				CardModel.ItemCard itemCard = _awardModel.OverviewItemList[0];
				_itemNum = itemCard.num;
				_commonCardItem = UxShareManager.CreateShareUI<CommonCardItem>("CommonCardItem", CardTran);
				_commonCardItem.Init(itemCard.id, -1, -1, -1, -1);
				_commonCardItem.ShowProgress(false);
				_commonCardItem.SetTalentActive(false);
				TextCardNum.text = string.Format("+{0}", _itemNum);
				TextItemNum.text = string.Format("x{0}", UISelectAwardLayer.ResItemNum);
			}
			if (Icon != null)
			{
				Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(_magicDustItemId);
				if (config != null)
				{
					Icon.sprite = UITools.LoadObject<Sprite>(config.icon);
					_itemColorType = config.para3;
				}
			}
		}

		private void CreateVfx()
		{
			int resItemNum = UISelectAwardLayer.ResItemNum;
			string[] dustEffect = LoadConfigMgr.GetGlobalConfig("dustEffect").value.Split(';');
			int level;
			if (resItemNum >= int.Parse(dustEffect[2]))
			{
				level = 2;
			}
			else if (resItemNum >= int.Parse(dustEffect[1]))
			{
				level = 1;
			}
			else
			{
				level = 0;
			}
			string[] vfxNames = (_itemColorType != 0) ? vfxs : vfxsFullColor;
			vfxObj = CreateResPrefab(vfxParent, LoadConfigMgr.GetResourceCode(vfxNames[level]));
			_itemProgressAnimTime = vfxPlayTime[level];
			UIMagicDustAsh magicDustAsh = vfxObj.GetComponentInChildren<UIMagicDustAsh>();
			if (magicDustAsh != null)
			{
				Debug.LogWarning("UIMagicDustAsh:" + ashColors[_itemColorType]);
				Color color;
				ColorUtility.TryParseHtmlString(ashColors[_itemColorType], out color);
				magicDustAsh.SetColor(color);
			}
			DOTween.Sequence().SetDelay(vfxDelayTime).OnComplete(delegate
			{
				PlayProgressAnim();
			});
		}

		private void PlayAnimCallback()
		{
			_animMain.enabled = false;
			CreateVfx();
			int num = UISelectAwardLayer.ResItemNum;
			Action<int> callback = null;
			for (int i = 0; i < num; i++)
			{
				float delayTime = _itemProgressAnimTime / (float)num * (float)i + vfxDelayTime + 0.1f;
				if (callback == null)
				{
					callback = delegate(int index)
					{
						RefreshItemNumText(num - index - 1);
					};
				}
				PlayItemScaleAnim(delayTime, i, callback);
			}
		}

		private void PlayAnimFinish()
		{
			DOTween.Sequence().SetDelay(0.5f).OnComplete(delegate
			{
				_animMain.enabled = true;
				_animMain.SetInteger("status", 1);
			});
		}

		private void RefreshItemNumText(int num)
		{
			TextItemNum.text = string.Format("{0}", num);
		}

		private void PlayItemScaleAnim(float delayTime, int index, Action<int> callback)
		{
			ItemTran.transform.localScale = Vector3.one;
			DOTween.Sequence().SetDelay(delayTime).Append(ItemTran.DOScale(1f, 0.04f))
				.AppendCallback(delegate
				{
					if (callback != null)
					{
						callback(index);
					}
				})
				.Append(ItemTran.DOScale(1f, 0.02f));
		}

		private void PlayCardScaleAnim()
		{
			CardTran.transform.localScale = Vector3.one;
			DOTween.Sequence().Append(CardTran.DOScale(1.1f, 0.06f)).AppendCallback(delegate
			{
				CardMaskVfx.SetActive(false);
				CardMaskVfx.SetActive(true);
			})
				.Append(CardTran.DOScale(1f, 0.03f));
		}

		public void OnClickClose()
		{
			LayerManager.CloseLayer();
		}

		private void PlayProgressAnim()
		{
			_commonCardItem.DoProcressWithAnimation(_commonCardItem.CurNum, _itemNum, false, 0f, _itemProgressAnimTime, delegate
			{
				PlayAnimFinish();
			});
		}

		private RecycleAsset CreateResPrefab(Transform parent, string prefabPath)
		{
			Debug.LogWarning(prefabPath);
			RecycleAsset recycleAsset = AssetBundleManager.Instance.LoadPrefab<RecycleAsset>(prefabPath);
			recycleAsset.transform.SetParent(parent, false);
			recycleAsset.transform.localScale = Vector3.one;
			return recycleAsset;
		}

		public override void OnExit()
		{
			base.OnExit();
			if (_onClickCallBack != null)
			{
				_onClickCallBack();
			}
		}
	}
}
