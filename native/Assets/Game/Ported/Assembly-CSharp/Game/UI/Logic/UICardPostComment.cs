// Ported from the 2.1 arm64 build (Game.UI.Logic.UICardPostComment). All methods ported.
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.UI.UIMgr;
using Protocol;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UICardPostComment : BaseDialogLayer
	{
		public const string CardIdKey = "CardId";

		public const string CommentKey = "Comment";

		public Text Title;

		public InputField ContentInputField;

		public Text OverWordsLimitTxt;

		public Color ApproachedMaxLimitColor = Color.white;

		public Color OverWordsColor = Color.red;

		public Button SubmitButton;

		public Text SubmitButtonTxt;

		public Color NormalColor = Color.white;

		public Color DisabledColor = Color.gray;

		private const int MAX_CHARACTER_LIMIT = 660;

		private const int APPROACHED_MAX_LIMIT = 40;

		private int _cardId;

		private string _comment = string.Empty;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_cardId = extras.GetInt("CardId");
				_comment = extras.GetString("Comment");
			}
			InitUI();
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.PostCardComment);
		}

		public override void OnExit()
		{
			base.OnExit();
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.Idle);
		}

		private void InitUI()
		{
			SetOverWordsLimitTxt(-MAX_CHARACTER_LIMIT);
			SetSubmitButtonEnabled(true);
			Title.text = LanguageMgr.LanguageUI(string.IsNullOrEmpty(_comment) ? "UI_Lobby_Card_Post_Comment_Prefab_1" : "UI_Lobby_Card_Post_Comment_Prefab_4");
			if (!string.IsNullOrEmpty(_comment))
			{
				ContentInputField.text = _comment;
				OnInputFieldEndEdit();
			}
		}

		private void Reset()
		{
			SetOverWordsLimitTxt(-MAX_CHARACTER_LIMIT);
			SetSubmitButtonEnabled(true);
		}

		private void SetOverWordsLimitTxt(int overWords)
		{
			if (OverWordsLimitTxt != null)
			{
				OverWordsLimitTxt.gameObject.SetActive(overWords > -APPROACHED_MAX_LIMIT);
				OverWordsLimitTxt.color = overWords >= 1 ? OverWordsColor : ApproachedMaxLimitColor;
				// Chinese, Japanese, ChineseSimplified and ChineseTraditional count two places per character.
				SystemLanguage language = Singleton<LanguageMgr>.Ref().GetLanguage();
				int divisor = 1;
				if (language == SystemLanguage.Chinese || language == SystemLanguage.Japanese || language == SystemLanguage.ChineseSimplified || language == SystemLanguage.ChineseTraditional)
				{
					divisor = 2;
				}
				OverWordsLimitTxt.text = (-overWords / divisor).ToString();
			}
		}

		private void SetSubmitButtonEnabled(bool enabled = true)
		{
			if (SubmitButton != null)
			{
				SubmitButton.enabled = enabled;
				SubmitButton.image.sprite = enabled ? SubmitButton.spriteState.pressedSprite : SubmitButton.spriteState.disabledSprite;
			}
			if (SubmitButtonTxt != null)
			{
				SubmitButtonTxt.color = enabled ? NormalColor : DisabledColor;
			}
		}

		public void OnInputFieldEndEdit()
		{
			SetOverWordsLimitTxt(-MAX_CHARACTER_LIMIT);
			SetSubmitButtonEnabled(true);
			int places = Utility.CalculatePlaces(ContentInputField.text);
			SetSubmitButtonEnabled(places <= MAX_CHARACTER_LIMIT);
			SetOverWordsLimitTxt(places - MAX_CHARACTER_LIMIT);
		}

		public void OnSubmitClicked()
		{
			if (ContentInputField == null || string.IsNullOrEmpty(ContentInputField.text))
			{
				return;
			}
			string dest;
			if (Cfg_NameFilter_JsonReader.Replace(ContentInputField.text.Trim(), out dest, '*'))
			{
				ContentInputField.text = dest;
				AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.UiCardError.ToString(), null, false, true);
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("profile_21"));
				return;
			}
			bool isNew = string.IsNullOrEmpty(_comment);
			CardController cardController = Singleton<CardController>.Ref();
			if (isNew)
			{
				cardController.OnReq4000(_cardId, dest, delegate
				{
					AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn002.ToString(), null, false, true);
					Close();
				});
			}
			else
			{
				cardController.OnReq4001(_cardId, dest, delegate
				{
					AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn002.ToString(), null, false, true);
					Close();
				});
			}
		}

		public void Close()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_Lobby_Post_Card_Comment), true);
		}
	}
}
