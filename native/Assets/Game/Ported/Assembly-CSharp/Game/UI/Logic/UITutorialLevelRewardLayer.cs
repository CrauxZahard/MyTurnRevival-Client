// Ported from the 2.1 arm64 build (Game.UI.Logic.UITutorialLevelRewardLayer). All methods ported, incl. the .ctor
// (lists, _titleTransInitPos), <CreateItems>d__19 and <FadeInContinueButton>b__20_0. Float literals read from the .so
// (title offset -60, fades 0.22, title move 0.3, item interval 0.1, + 0.4 before the continue button).
// Revival: none needed.
using Tools;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UITutorialLevelRewardLayer : BaseDialogLayer
	{
		public const string CardDetailListKey = "CardDetailListKey";

		public CanvasGroup CanvasGrp;

		public GridLayoutGroup Grid;

		public GameObject RewardItemPrefab;

		public Transform TitleTrans;

		public Button ContinueButton;

		public Text ContinueButtonTxt;

		private const float BG_ALPHA_FADE_TIME = 0.22f;

		private const float TITLE_TRANS_MOVE_Y_TIME = 0.3f;

		private const float CONTINUE_BUTTON_ALPHA_FADE_TIME = 0.5f;

		private const float CREATE_ITEM_AFTER_SECONDS = 0.1f;

		private const float ITEM_ANIM_TIME = 0.4f;

		private Vector3 _titleTransInitPos = Vector3.zero;

		private const float TitleOffsetY = 60f;

		private List<CardModel.CardDetail> _cardDetailList = new List<CardModel.CardDetail>();

		private List<UITutorialLevelRewardItem> _rewardItems = new List<UITutorialLevelRewardItem>();

		private void Awake()
		{
			_titleTransInitPos = TitleTrans.transform.localPosition;
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_cardDetailList = extras.GetObject("CardDetailListKey") as List<CardModel.CardDetail>;
			}
			InitUI();
		}

		private void InitUI()
		{
			TitleTrans.localPosition = new Vector3(_titleTransInitPos.x, _titleTransInitPos.y + -60f, 0f);
			TitleTrans.DOLocalMoveY(_titleTransInitPos.y, 0.3f);
			SetContinueButtonEnabled(false);
			Color color = ContinueButtonTxt.color;
			ContinueButtonTxt.color = new Color(color.r, color.g, color.b, 0f);
			CanvasGrp.alpha = 0f;
			CanvasGrp.DOFade(1f, 0.22f);
			StartCoroutine("CreateItems");
			Invoke("FadeInContinueButton", (float)(_cardDetailList.Count - 1) * 0.1f + 0.4f);
		}

		private IEnumerator CreateItems()
		{
			for (int i = 0; i < _cardDetailList.Count; i++)
			{
				GameObject go = Object.Instantiate(RewardItemPrefab, Vector3.zero, Quaternion.identity, Grid.transform);
				if (go != null)
				{
					AssetBundleManager.Instance.AddSpecialComponent(go);
					go.transform.localPosition = Vector3.zero;
					UITutorialLevelRewardItem component = go.GetComponent<UITutorialLevelRewardItem>();
					component.Init(_cardDetailList[i]);
					_rewardItems.Add(component);
				}
			}
			yield return new WaitForEndOfFrame();
			Grid.enabled = false;
			for (int index = 0; index < _rewardItems.Count; index++)
			{
				UITutorialLevelRewardItem rewardItem = _rewardItems[index];
				if (rewardItem != null)
				{
					rewardItem.PlayRewardAnim();
				}
				yield return new WaitForSeconds(0.1f);
			}
		}

		private void FadeInContinueButton()
		{
			ContinueButtonTxt.DOFade(1f, 0.22f).OnComplete(delegate
			{
				SetContinueButtonEnabled(true);
			});
		}

		private void SetContinueButtonEnabled(bool enabled = true)
		{
			ContinueButton.enabled = enabled;
		}

		public void OnContinueGame()
		{
			LayerManager.CloseLayer();
			OnNext();
		}

		private void OnNext()
		{
			Singleton<TutorialController>.Ref().OnNext();
		}
	}
}
