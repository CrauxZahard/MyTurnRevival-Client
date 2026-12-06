// Ported from the 2.1 arm64 build (Game.UI.Logic.PlayerName). All methods ported (incl. ctor field initializer).
// REVIVAL: name badges (Revival.Game.NameBadges): a name the server marked shows without the mark and with its badge on
// OfficialFlag (the original gold Official icon; it shows for Official || badge).
using Game.Manager;
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class PlayerName : RecycleAsset
	{
		public Text NickName;

		public GameObject BattlePassFlag;

		public GameObject FriendAttentionFlag;

		public GameObject OfficialFlag;

		[HideInInspector]
		public int FontSize;

		[HideInInspector]
		public string FontColor = "";

		private LayoutElement battlePassIconLayout;

		private LayoutElement attentionIconLayout;

		private LayoutElement officialIconLayout;

		private PlayerNameModel.PlayerNickName _dicNickNameData;

		private PlayerNameModel.PlayerNickName _nickNameData;

		private bool _official;

		private bool _badge;   // REVIVAL: the shown name carries a badge (NameBadges)

		private bool _officialShown;   // REVIVAL: OfficialFlag as the original sets it (Official setter on, ResetUI off)

		/// <summary>REVIVAL: whether OfficialFlag shows a name badge (Circle replies reserve its room like the Official icon's).</summary>
		public bool HasBadge
		{
			get
			{
				return _badge;
			}
		}

		public PlayerNameModel.PlayerNickName NickNameData
		{
			get
			{
				return _nickNameData;
			}
			set
			{
				ResetUI();
				_nickNameData = value;
				InitUI();
			}
		}

		public bool Official
		{
			get
			{
				return _official;
			}
			set
			{
				_official = value;
				_officialShown = value;
				SetTransformAcitve(OfficialFlag, value || _badge);   // REVIVAL: a badge keeps the icon (original: value)
			}
		}

		public void Awake()
		{
			battlePassIconLayout = BattlePassFlag.transform.GetComponent<LayoutElement>();
			attentionIconLayout = FriendAttentionFlag.transform.GetComponent<LayoutElement>();
			officialIconLayout = OfficialFlag.transform.GetComponent<LayoutElement>();
		}

		public override void OnReset()
		{
			base.OnReset();
			UITools.ReceiveMessage("PlayerController.RefreshPlayerNameEvent", OnRefreshPlayerNameData);
		}

		public override void OnRecycle()
		{
			base.OnRecycle();
			_nickNameData = null;
			UITools.RemoveMessage("PlayerController.RefreshPlayerNameEvent", OnRefreshPlayerNameData);
		}

		public void ChangeFriendAttention(bool attention)
		{
			if (_nickNameData != null)
			{
				_nickNameData.attentionFlag = attention;
				SetTransformAcitve(FriendAttentionFlag, _nickNameData.attentionFlag);
			}
		}

		public void ChangeBattlePass(bool isBuy)
		{
			if (_nickNameData != null)
			{
				_nickNameData.battlePassFlag = isBuy;
				SetTransformAcitve(BattlePassFlag, _nickNameData.battlePassFlag);
			}
		}

		public void ChangeNickName(string name)
		{
			if (_nickNameData != null)
			{
				_nickNameData.name = name;
				SetNickName();   // REVIVAL: (original: NickName.text = _nickNameData.name) the name without its mark, and its badge
			}
		}

		private void ResetUI()
		{
			SetTransformAcitve(BattlePassFlag, false);
			SetTransformAcitve(FriendAttentionFlag, false);
			SetTransformAcitve(OfficialFlag, false);
			// REVIVAL: no badge until the next name is set (InitUI -> SetNickName)
			_badge = false;
			_officialShown = false;
			Revival.Game.NameBadges.Restore(OfficialFlag != null ? OfficialFlag.GetComponent<Image>() : null);
		}

		private void InitUI()
		{
			if (_nickNameData != null)
			{
				FriendModel.Friend friend = Singleton<FriendModel>.Ref().FindById(_nickNameData.playerId);
				GetDicNickNameData();
				SetNickName();
				SetNickNameFontSize();
				SetFriendAttention(friend);
				SetBattlePassFlag(friend);
			}
		}

		private void GetDicNickNameData()
		{
			_dicNickNameData = Singleton<PlayerNameModel>.Ref().GetPlayerNameData(_nickNameData.playerId);
		}

		private void SetNickName()
		{
			// REVIVAL: the server's badge mark comes off the shown name and becomes the badge on OfficialFlag (original:
			// NickName.text = _nickNameData.name)
			string name = _nickNameData.name;
			NickName.text = Revival.Game.NameBadges.Strip(name);
			Revival.Game.NameBadges.Badge badge = Revival.Game.NameBadges.Find(name);
			_badge = badge != null;
			Image icon = OfficialFlag != null ? OfficialFlag.GetComponent<Image>() : null;
			if (badge != null)
			{
				Revival.Game.NameBadges.Apply(icon, badge);
			}
			else
			{
				Revival.Game.NameBadges.Restore(icon);
			}
			SetTransformAcitve(OfficialFlag, _officialShown || _badge);
		}

		private void SetFriendAttention(FriendModel.Friend friend)
		{
			bool attention;
			if (friend != null)
			{
				attention = friend.attention;
			}
			else
			{
				attention = _dicNickNameData != null && _dicNickNameData.attentionFlag;
			}
			_nickNameData.attentionFlag = attention;
			SetTransformAcitve(FriendAttentionFlag, _nickNameData.attentionFlag);
		}

		private void SetBattlePassFlag(FriendModel.Friend friend)
		{
			bool flag;
			if (friend != null)
			{
				flag = friend.activeState;
			}
			else if (Singleton<PlayerModel>.Ref().AccountInfo.userId == _nickNameData.playerId)
			{
				ActiveTaskModel activeTaskModel = Singleton<ActiveTaskModel>.Ref();
				flag = activeTaskModel.curActive != null && Singleton<ActiveTaskModel>.Ref().curActive.pState;
			}
			else
			{
				flag = _dicNickNameData != null && _dicNickNameData.battlePassFlag;
			}
			_nickNameData.battlePassFlag = flag;
			SetTransformAcitve(BattlePassFlag, _nickNameData.battlePassFlag);
		}

		private void SetNickNameFontSize()
		{
			Color color;
			ColorUtility.TryParseHtmlString(FontColor, out color);
			NickName.color = color;
			NickName.fontSize = FontSize;
			SetBattlePassIconSize();
			SetAttentionIconSize();
			SetOfficialIconSize();
		}

		private void SetBattlePassIconSize()
		{
			float size = (float)FontSize * 21.76f / 18f;
			battlePassIconLayout.preferredWidth = size;
			battlePassIconLayout.preferredHeight = size;
			(BattlePassFlag.transform as RectTransform).sizeDelta = new Vector2(size, size);
		}

		private void SetAttentionIconSize()
		{
			attentionIconLayout.preferredHeight = (float)FontSize * 17.92f / 18f;
			attentionIconLayout.preferredWidth = (float)FontSize * 20.48f / 18f;
			(FriendAttentionFlag.transform as RectTransform).sizeDelta = new Vector2((float)FontSize * 17.92f / 18f, (float)FontSize * 20.48f / 18f);
		}

		private void SetOfficialIconSize()
		{
			float size = (float)FontSize * 21.76f / 18f;
			officialIconLayout.preferredWidth = size;
			officialIconLayout.preferredHeight = size;
			(OfficialFlag.transform as RectTransform).sizeDelta = new Vector2(size, size);
		}

		private void SetTransformAcitve(GameObject obj, bool show)
		{
			if (!(obj == null) && obj.activeSelf != show)
			{
				obj.SetActive(show);
			}
		}

		private void OnRefreshPlayerNameData(object[] param)
		{
			if (param != null && _nickNameData != null && param.Length >= 4 && _nickNameData.playerId == (int)param[0])
			{
				string name = param[1] as string;
				bool attention = (bool)param[2];
				bool isBuy = (int)param[3] > 0;
				ChangeNickName(name);
				ChangeBattlePass(isBuy);
				ChangeFriendAttention(attention);
			}
		}
	}
}
