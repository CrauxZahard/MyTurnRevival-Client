// Ported from the 2.1 arm64 build (Game.UI.Logic.UIHeroVoiceItem). All methods ported, incl. the nested HeroVoice.
using System;
using Game.Manager;
using Game.Manager.RedMgr;
using Game.Model;
using Protocol;
using SuperScrollView;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIHeroVoiceItem : LoopListViewItem
	{
		public class HeroVoice
		{
			public string voiceType;

			public string voiceWords;

			public string voicePath;

			public int condition;

			public CardDetailModel.VoiceType type;

			public HeroVoice(string voiceType, string voiceWords, string voicePath, CardDetailModel.VoiceType type, int condition = 0)
			{
				this.voiceType = voiceType;
				this.voiceWords = voiceWords;
				this.voicePath = voicePath;
				this.condition = condition;
				this.type = type;
			}

			public bool IsUnlocked(int conditionValue)
			{
				return condition <= conditionValue;
			}
		}

		public Text ContentTxt;

		public Image PlayIcon;

		public GameObject DisabledObj;

		public Text UnlockTips;

		public RectTransform RedPointTrans;

		private const string PLAYING_ICON_PATH = "Ux_Lobby_CardInfo_PlayingIcon";

		private const string DEFAULT_ICON_PATH = "Ux_Lobby_CardInfo_PlayIcon1";

		private Action<UIHeroVoiceItem> _onClickPlayEvent;

		private HeroVoice _heroVoice;

		private int _heroId;

		private bool _ownHero;

		private int _conditionValue;

		private bool _playing;

		public string VoiceWords
		{
			get
			{
				return _heroVoice != null ? _heroVoice.voiceWords : null;
			}
		}

		public string VoicePath
		{
			get
			{
				return _heroVoice != null ? _heroVoice.voicePath : null;
			}
		}

		public bool playing
		{
			get
			{
				return _playing;
			}
			set
			{
				if (_playing != value)
				{
					_playing = value;
					SetPlayIconState(value);
				}
			}
		}

		public bool IsUnlocked
		{
			get
			{
				// The bond voices (Bound1..Bound5) unlock with the hero's bond level; all others are always unlocked.
				if (_heroVoice.type < CardDetailModel.VoiceType.Bound1 || _heroVoice.type > CardDetailModel.VoiceType.Bound5)
				{
					return true;
				}
				if (_ownHero && _heroVoice != null)
				{
					return _heroVoice.IsUnlocked(_conditionValue);
				}
				return false;
			}
		}

		public void Init(HeroVoice heroVoice, int heroId, bool ownHero, int conditionValue, Action<UIHeroVoiceItem> onClickPlayEvent)
		{
			_onClickPlayEvent = onClickPlayEvent;
			_heroVoice = heroVoice;
			_heroId = heroId;
			_ownHero = ownHero;
			_conditionValue = conditionValue;
			InitUI();
		}

		private void OnDestroy()
		{
		}

		private void InitUI()
		{
			if (_heroVoice == null)
			{
				return;
			}
			ContentTxt.text = _heroVoice.voiceType;
			SetPlayIconState(false);
			SetState();
			bool available = false;
			if (IsUnlocked && _heroVoice.type >= CardDetailModel.VoiceType.Bound2 && _heroVoice.type <= CardDetailModel.VoiceType.Bound5)
			{
				available = Singleton<RedPointModel>.Ref().GetRedPossNumFromID((int)RedPosType.Voice, _heroId, (int)_heroVoice.type - 15) > 0
					|| Singleton<RedPointModel>.Ref().GetRedPointNumFromLocal(RedPosType.Voice, _heroId, (int)_heroVoice.type - 15) > 0;
			}
			RefreshRedPoint(available);
		}

		private void SetPlayIconState(bool playing)
		{
			if (PlayIcon != null)
			{
				PlayIcon.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(LoadConfigMgr.GetResourceCode(playing ? "Ux_Lobby_CardInfo_PlayingIcon" : "Ux_Lobby_CardInfo_PlayIcon1"));
			}
		}

		private void SetState()
		{
			if (_heroVoice == null)
			{
				return;
			}
			DisabledObj.SetActive(!IsUnlocked);
			UnlockTips.text = _heroVoice.condition >= 1 ? string.Format(LanguageMgr.LanguageUI("UI_Lobby_AudioContent_Prefab_21"), _heroVoice.condition) : LanguageMgr.LanguageUI("UI_Lobby_AudioContent_Prefab_22");
		}

		private void RefreshRedPoint(bool available)
		{
			Singleton<RedPointController>.Ref().CreateRedPoint(RedPointTrans, RedPointType.Img, available ? 1 : 0);
		}

		public void OnClickItem()
		{
			if (_onClickPlayEvent != null)
			{
				_onClickPlayEvent(this);
			}
			if (IsUnlocked && _heroVoice != null && _heroVoice.type >= CardDetailModel.VoiceType.Bound2 && _heroVoice.type <= CardDetailModel.VoiceType.Bound5)
			{
				RefreshRedPoint(false);
				Singleton<RedPointController>.Ref().OnSyncStateRedPossProto(RedPosType.Voice, _heroId, (int)_heroVoice.type - 15);
			}
		}
	}
}
