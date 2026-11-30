// Ported from the 2.1 arm64 build (Game.Model.PlayerModel incl. Account, Base, CoolDown, Profile (+ItemProfile), Cheese and
// all compiler-generated closures). All methods ported.
// Revival: ParseAccount no longer reports the user id to Bugly (BuglyAgent.SetUserId) or Unity Cloud crash reporting
// (CrashReportHandler.SetUserMetadata); neither exists in this project.
using System.Collections.Generic;
using System.Linq;
using Game.Config;
using Game.Manager;
using Google.Protobuf.Collections;
using Protocol;
using Tools;

namespace Game.Model
{
	public class PlayerModel : BaseModel
	{
		public class Account
		{
			public string uuid;

			public string deviceUuid;

			public int userId;

			public string nickname;

			public string password;

			public long subExpires;

			public int comebackAwardTime;
		}

		public class Base
		{
			public int userState;

			public int gameId;

			public int vipLevel;

			public int vipExp;

			public int language;

			public string stateTime;

			public string channel;

			public string languageStr;

			public int battleCount;

			public int countAwardFlag;

			public int playerLv;

			public int playerExp;

			public int offlineTime;

			public int friendReceiveGold;

			public string sign;

			public int avatarID;

			public int avatarFrameID;

			public bool isQuestionnaire;

			public int favouriteCardId;

			public bool isNewbie;

			public int logCount;

			private int _maxLog;

			public bool[] moduleRedDotState = new bool[2];

			private string _avatar;

			public bool IsLogLimited
			{
				get
				{
					return logCount >= _maxLog;
				}
			}

			public string avatar
			{
				get
				{
					return _avatar;
				}
				set
				{
					_avatar = value;
					CollectingModel.ParseAvatar(value, ref avatarID, ref avatarFrameID);
				}
			}

			public Base()
			{
				int.TryParse(LoadConfigMgr.GetGlobalConfig("maxNumOfNewPlayerLog").value, out _maxLog);
			}
		}

		public class CoolDown
		{
			public int hour;

			public string what;

			public int count;

			public int nextTime;
		}

		public class Profile
		{
			public class ItemProfile
			{
				public int cfgId;

				public int type;

				public string iconPath;

				public int winNum;

				public float winRate;

				public bool own;

				public int battleWinRate;

				public ItemProfile(int id, int type, string iconPath, int winNum, bool own)
				{
					cfgId = id;
					this.type = type;
					this.iconPath = iconPath;
					this.winNum = winNum;
					this.own = own;
				}
			}

			public int userId;

			public string nickname;

			public string sign;

			public int avatarID;

			public int avatarFrameID;

			public int loginDays;

			public int roleCollect;

			public int equipCollect;

			public int emojiCollect;

			public int accWins;

			public int totalWins;

			public int winCount;

			public int stars;

			public List<Role> roles;

			public List<Equip> equips;

			public List<BattleRecord> records;

			public List<ItemProfile> roleProfiles = new List<ItemProfile>();

			public List<ItemProfile> equipProfiles = new List<ItemProfile>();

			public List<ItemProfile> cardProfiles = new List<ItemProfile>();

			public List<ArenaRecord> rankRecords;

			public List<ArenaRecord> standardRecords;

			public List<ArenaRecord> peakRecords;

			public List<Card> cards;

			public bool attention;

			public CareerData careerData;

			public int collectNum;

			public int cardTotalLv;

			public int favoriteId;

			public int vistors;

			public int likes;

			public int fans;

			public int friendState;

			public int chapter;

			public int respect;

			public bool isLike;

			public int ownHeroCardNum;

			public MapField<int, int> cardWins;

			private string _avatar;

			public string avatar
			{
				set
				{
					_avatar = value;
					CollectingModel.ParseAvatar(value, ref avatarID, ref avatarFrameID);
				}
			}

			public void CreateRoleProfiles()
			{
				roleProfiles.Clear();
				Cfg_Hero_JsonReader cfg_Hero_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Hero_Json.json") as Cfg_Hero_JsonReader;
				if (cfg_Hero_JsonReader == null)
				{
					return;
				}
				int value = 0;
				foreach (KeyValuePair<int, Cfg_Hero_JsonData> item in cfg_Hero_JsonReader.DataInFile)
				{
					KeyValuePair<int, Cfg_Hero_JsonData> heroData = item;
					Role role = roles.Find((Role r) => r.Rolecfgid == heroData.Key);
					cardWins.TryGetValue(heroData.Key, out value);
					if (value > 0 || (heroData.Value.active != 0 && Singleton<TimeTools>.Ref().IsEqualOrGreaterThan(heroData.Value.beginDate)))
					{
						string iconPath = heroData.Value.GetBattleLifeIcon(0);
						if (role != null)
						{
							iconPath = heroData.Value.GetBattleLifeIcon(role.Skin);
						}
						roleProfiles.Add(new ItemProfile(heroData.Key, heroData.Value.heroType, iconPath, value, role != null));
					}
				}
				roleProfiles.Sort((ItemProfile a, ItemProfile b) => -a.winNum.CompareTo(b.winNum));
				if (roleProfiles.Count >= 1)
				{
					int maxWinNum = roleProfiles[0].winNum;
					if (maxWinNum >= 1)
					{
						roleProfiles.ForEach(delegate(ItemProfile p)
						{
							p.winRate = (float)p.winNum / (float)maxWinNum;
						});
					}
				}
			}

			public void CreateEquipProfiles()
			{
				equipProfiles.Clear();
				Cfg_Equip_JsonReader cfg_Equip_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Equip_Json.json") as Cfg_Equip_JsonReader;
				if (cfg_Equip_JsonReader == null)
				{
					return;
				}
				int value = 0;
				foreach (KeyValuePair<int, Cfg_Equip_JsonData> item in cfg_Equip_JsonReader.DataInFile)
				{
					KeyValuePair<int, Cfg_Equip_JsonData> equipData = item;
					Equip equip = equips.Find((Equip e) => e.EquipId == equipData.Key);
					cardWins.TryGetValue(equipData.Key, out value);
					if (value > 0 || (equipData.Value.isActive != 0 && Singleton<TimeTools>.Ref().IsEqualOrGreaterThan(equipData.Value.beginDate)))
					{
						equipProfiles.Add(new ItemProfile(equipData.Key, 6, equipData.Value.icon, value, equip != null));
					}
				}
				equipProfiles.Sort((ItemProfile a, ItemProfile b) => -a.winNum.CompareTo(b.winNum));
				if (equipProfiles.Count >= 1)
				{
					int maxWinNum = equipProfiles[0].winNum;
					if (maxWinNum >= 1)
					{
						equipProfiles.ForEach(delegate(ItemProfile p)
						{
							p.winRate = (float)p.winNum / (float)maxWinNum;
						});
					}
				}
			}

			public void ClearCaches()
			{
				roleProfiles.Clear();
				equipProfiles.Clear();
				cardProfiles.Clear();
			}

			public void CreateCardsProfiles(int cardType, int SelectSesson, int SelectMode)
			{
				cardProfiles.Clear();
				List<Card> cardlist = GetCardlist(cardType);
				if (cardlist == null)
				{
					return;
				}
				foreach (Card item in cardlist)
				{
					Card card = item;
					int[] cardWinRate = GetCardWinRate(card.BattleWinData.ToList(), SelectSesson, SelectMode);
					if (card.CardType == 3)
					{
						Role role = roles.Find((Role r) => r.Rolecfgid == card.CardId);
						ItemProfile itemProfile = new ItemProfile(card.CardId, GetRoleType(card.CardId), GetRoleSkin(card.CardId), cardWinRate[1], role != null);
						itemProfile.winRate = 3f;
						itemProfile.battleWinRate = cardWinRate[0];
						cardProfiles.Add(itemProfile);
					}
					else if (card.CardType == 5)
					{
						Equip equip = equips.Find((Equip e) => e.EquipId == card.CardId);
						ItemProfile itemProfile2 = new ItemProfile(card.CardId, 6, GetEquipSkin(card.CardId), cardWinRate[1], equip != null);
						itemProfile2.winRate = 2f;
						itemProfile2.battleWinRate = cardWinRate[0];
						cardProfiles.Add(itemProfile2);
					}
					else if (card.CardType == 6)
					{
						ItemProfile itemProfile3 = new ItemProfile(card.CardId, 6, GetItemSkin(card.CardId), cardWinRate[1], false);
						itemProfile3.winRate = 1f;
						itemProfile3.battleWinRate = cardWinRate[0];
						cardProfiles.Add(itemProfile3);
					}
				}
				cardProfiles.Sort(delegate(ItemProfile a, ItemProfile b)
				{
					if (a.winNum == b.winNum)
					{
						return -a.winRate.CompareTo(b.winRate);
					}
					return -a.winNum.CompareTo(b.winNum);
				});
				if (cardProfiles.Count >= 1)
				{
					int maxWinNum = cardProfiles[0].winNum;
					cardProfiles.ForEach(delegate(ItemProfile p)
					{
						p.winRate = ((maxWinNum >= 1) ? ((float)p.winNum / (float)maxWinNum) : 0f);
					});
				}
			}

			private string GetRoleSkin(int rolefgid)
			{
				string result = "";
				Cfg_Hero_JsonReader cfg_Hero_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Hero_Json.json") as Cfg_Hero_JsonReader;
				if (cfg_Hero_JsonReader == null)
				{
					return result;
				}
				foreach (KeyValuePair<int, Cfg_Hero_JsonData> item in cfg_Hero_JsonReader.DataInFile)
				{
					KeyValuePair<int, Cfg_Hero_JsonData> heroData = item;
					if (heroData.Key == rolefgid)
					{
						result = heroData.Value.GetBattleLifeIcon(0);
						Role role = roles.Find((Role r) => r.Rolecfgid == heroData.Key);
						if (role != null)
						{
							result = heroData.Value.GetBattleLifeIcon(role.Skin);
						}
						break;
					}
				}
				return result;
			}

			private int GetRoleType(int rolefgid)
			{
				Cfg_Hero_JsonReader cfg_Hero_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Hero_Json.json") as Cfg_Hero_JsonReader;
				if (cfg_Hero_JsonReader == null)
				{
					return 1;
				}
				foreach (KeyValuePair<int, Cfg_Hero_JsonData> item in cfg_Hero_JsonReader.DataInFile)
				{
					if (item.Key == rolefgid)
					{
						return item.Value.heroType;
					}
				}
				return 1;
			}

			public string GetEquipSkin(int equipId)
			{
				string result = "";
				Cfg_Equip_JsonReader cfg_Equip_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Equip_Json.json") as Cfg_Equip_JsonReader;
				if (cfg_Equip_JsonReader == null)
				{
					return result;
				}
				foreach (KeyValuePair<int, Cfg_Equip_JsonData> item in cfg_Equip_JsonReader.DataInFile)
				{
					if (item.Key == equipId)
					{
						result = item.Value.icon;
						break;
					}
				}
				return result;
			}

			public string GetItemSkin(int itemId)
			{
				string result = "";
				Cfg_Item_JsonReader cfg_Item_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader;
				if (cfg_Item_JsonReader == null)
				{
					return result;
				}
				foreach (KeyValuePair<int, Cfg_Item_JsonData> item in cfg_Item_JsonReader.DataInFile)
				{
					if (item.Key == itemId)
					{
						result = item.Value.avatarIcon;
						break;
					}
				}
				return result;
			}

			public List<Card> GetCardlist(int cardType = -1)
			{
				if (cardType == -1)
				{
					return cards;
				}
				return cards.FindAll((Card c) => c.CardType == cardType);
			}

			public int[] GetCardWinRate(List<BattleWinData> datas, int seasonId = -1, int modeType = -1)
			{
				int num = 0;
				int num2 = 0;
				foreach (BattleWinData data in datas)
				{
					if (seasonId == -1 || data.SeasonId == seasonId)
					{
						if (modeType == -1 || modeType == 0)
						{
							num += data.ArenaBattleCount;
							num2 += data.ArenaWinCount;
						}
						if (modeType == -1 || modeType == 2)
						{
							num += data.PeakBattleCount;
							num2 += data.PeakWinCount;
						}
						if (modeType == -1 || modeType == 1)
						{
							num += data.RankBattleCount;
							num2 += data.RankingWinCount;
						}
					}
				}
				int[] array = new int[2];
				int num3 = 0;
				if (num >= 1)
				{
					num3 = UnityEngine.Mathf.FloorToInt((float)num2 / (float)num * 100f);
				}
				array[0] = num3;
				array[1] = num2;
				return array;
			}

			public int GetOwnCardNum()
			{
				int num = 0;
				foreach (Card card in cards)
				{
					if (card.CardType == 3 || card.CardType == 5 || card.CardType == 6)
					{
						num++;
					}
				}
				return num;
			}

			public float GetWinRate()
			{
				float result = 0f;
				if (careerData != null && careerData.BattleData != null)
				{
					List<BattleData> list = careerData.BattleData.ToList();
					List<BattleData> list2 = list.FindAll((BattleData d) => d.IsWin);
					float num = ((list.Count >= 1) ? ((float)list.Count) : 1f);
					result = (float)list2.Count / num * 100f;
				}
				return result;
			}

			public Card GetFavouriteCard()
			{
				return cards.Find((Card c) => c.CardId == favoriteId);
			}

			public int GetCardTotalWinNum(Card cardData)
			{
				int num = 0;
				if (cardData == null || cardData.BattleWinData == null)
				{
					return num;
				}
				foreach (BattleWinData battleWinDatum in cardData.BattleWinData)
				{
					num = num + battleWinDatum.ArenaWinCount + battleWinDatum.RankingWinCount + battleWinDatum.PeakWinCount;
				}
				return num;
			}

			public CardModel.CardDetail GetFavouriteRoleDetail()
			{
				Role role = roles.Find((Role r) => r.Rolecfgid == favoriteId);
				if (role == null)
				{
					return null;
				}
				CardModel.HeroCard heroCard = new CardModel.HeroCard(role.Rolecfgid);
				heroCard.ty = CardModel.CardItemType.HeroCard;
				heroCard.uid = role.Roleuid;
				heroCard.id = role.Rolecfgid;
				heroCard.lv = role.Rolelv;
				heroCard.activeSkinID = role.Skin;
				heroCard.active = role.RoleState == 0;
				heroCard.arenaWinCount = role.ArenaWinCount;
				heroCard.peakWinCount = role.PeakWinCount;
				heroCard.flashCard = role.FlashCard;
				CardModel.CardDetail cardDetail = new CardModel.CardDetail();
				cardDetail.id = heroCard.id;
				cardDetail.lv = heroCard.lv;
				cardDetail.num = 1;
				cardDetail.flashCardType = heroCard.flashCardType;
				cardDetail.colorTy = heroCard.colorTy;
				cardDetail.active = heroCard.active;
				cardDetail.name = heroCard.cfg.hero_name;
				cardDetail.icon = heroCard.cfg.GetUIem(heroCard.activeSkinID);
				cardDetail.iconBig = heroCard.cfg.GetPeakPortrait(heroCard.activeSkinID);
				cardDetail.ty = CardModel.CardDetailType.HeroCard;
				cardDetail.mp = heroCard.mp;
				return cardDetail;
			}
		}

		public class Cheese
		{
			public int cheeseNum;

			public int cheeseMaxNum;

			public int cheeseIncreaseInterval;

			public long cheeseUpdateTime;
		}

		public MapField<string, int> functionSweitchMap;

		public Profile ProfileData;

		public Account AccountInfo;

		public Base BaseInfo;

		public Cheese CheeseData;

		private List<CoolDown> _Cools = new List<CoolDown>();

		public string CountryCode = "US";

		public static bool IsMyTeam(int userID)
		{
			return Singleton<PlayerModel>.Ref().CheckTeam(userID);
		}

		public static bool IsMyTeam(string teamID)
		{
			return Singleton<PlayerModel>.Ref().CheckTeam(teamID);
		}

		public CoolDown GetCoolDownByKey(string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				return null;
			}
			if (_Cools == null)
			{
				return null;
			}
			return _Cools.Find((CoolDown c) => c.what.Equals(key));
		}

		public void AddCoolDown(RepeatedField<Protocol.CoolDown> cools)
		{
			_Cools.Clear();
			if (cools == null)
			{
				return;
			}
			foreach (Protocol.CoolDown cool in cools)
			{
				CoolDown coolDown = ParseCoolDown(cool);
				if (coolDown != null)
				{
					_Cools.Add(coolDown);
				}
			}
		}

		public CoolDown UpdateCoolDown(Protocol.CoolDown coolDown)
		{
			if (coolDown == null)
			{
				return null;
			}
			CoolDown coolDownByKey = GetCoolDownByKey(coolDown.What);
			if (coolDownByKey != null)
			{
				coolDownByKey.hour = coolDown.Hour;
				coolDownByKey.what = coolDown.What;
				coolDownByKey.count = coolDown.Count;
				coolDownByKey.nextTime = coolDown.NextTime;
			}
			else
			{
				coolDownByKey = ParseCoolDown(coolDown);
				if (coolDownByKey != null)
				{
					_Cools.Add(coolDownByKey);
				}
			}
			return coolDownByKey;
		}

		public CoolDown ParseCoolDown(Protocol.CoolDown coolDownData)
		{
			if (coolDownData == null)
			{
				return null;
			}
			CoolDown coolDown = new CoolDown();
			coolDown.hour = coolDownData.Hour;
			coolDown.what = coolDownData.What;
			coolDown.count = coolDownData.Count;
			coolDown.nextTime = coolDownData.NextTime;
			return coolDown;
		}

		public RenameState GetReNameState()
		{
			CoolDown reNameCoolDown = GetReNameCoolDown();
			if (reNameCoolDown == null || reNameCoolDown.count == -1)
			{
				return RenameState.ReName_First;
			}
			// The binary returns count + 1 for any non-zero count (0 stays 0).
			return (RenameState)((reNameCoolDown.count != 0) ? (reNameCoolDown.count + 1) : 0);
		}

		public CoolDown GetReNameCoolDown()
		{
			return _Cools.Find((CoolDown c) => c.what == "changeName");
		}

		public int GetCardExchangeCount()
		{
			return GetCoolDownByKey("Card_Swap_Limit")?.count ?? 0;
		}

		public int GetCardExchangeCount(int rarity)
		{
			string key;
			switch (rarity)
			{
			case 1:
				key = "friendCopperCardExchangeCount";
				break;
			case 2:
				key = "friendSilverCardExchangeCount";
				break;
			case 3:
				key = "friendGoldCardExchangeCount";
				break;
			default:
				key = string.Empty;
				break;
			}
			return GetCoolDownByKey(key)?.count ?? 0;
		}

		public int GetRarityByCardExchangeKey(string key)
		{
			int result = ("friendCopperCardExchangeCount".Equals(key) ? 1 : ("friendSilverCardExchangeCount".Equals(key) ? 2 : 0));
			if ("friendGoldCardExchangeCount".Equals(key))
			{
				result = 3;
			}
			return result;
		}

		public bool IsReNameFirst()
		{
			CoolDown reNameCoolDown = GetReNameCoolDown();
			if (reNameCoolDown == null)
			{
				return true;
			}
			return reNameCoolDown.count == -1;
		}

		public bool IsNeedLimitConfirm()
		{
			CoolDown reNameCoolDown = GetReNameCoolDown();
			if (reNameCoolDown == null)
			{
				return false;
			}
			return reNameCoolDown.count != -1 && reNameCoolDown.count != 0;
		}

		public void ParsePlayerInfoReNameData(string nickName, Protocol.CoolDown cd)
		{
			AccountInfo.nickname = nickName;
			UpdateCoolDown(cd);
		}

		public void ParsePlayerInfo(Protocol.Account account, Protocol.Base baseData)
		{
			ParseAccount(account);
			ParseBase(baseData);
		}

		private void ParseAccount(Protocol.Account account)
		{
			Account account2 = new Account();
			account2.uuid = account.Uuid;
			account2.deviceUuid = account.DeviceUuid;
			account2.userId = account.UserId;
			account2.nickname = account.Nickname;
			account2.subExpires = account.SubExpires;
			account2.comebackAwardTime = account.ComebackAwardTime;
			AccountInfo = account2;
			// REVIVAL: no Bugly. Original: BuglyAgent.SetUserId(AccountInfo.userId.ToString());
			// REVIVAL: no Unity Cloud crash reporting (module not in the project). Original:
			// CrashReportHandler.SetUserMetadata("userID", AccountInfo.userId.ToString());
		}

		public void ParseBase(Protocol.Base baseData)
		{
			Base @base = new Base();
			@base.channel = baseData.Channel;
			@base.gameId = baseData.GameId;
			@base.language = baseData.Language;
			@base.languageStr = baseData.LanguageStr;
			@base.stateTime = baseData.StateTime;
			@base.userState = baseData.UserState;
			@base.vipExp = baseData.VipExp;
			@base.vipLevel = baseData.VipLevel;
			@base.battleCount = baseData.BattleCount;
			@base.countAwardFlag = baseData.CountAwardFlag;
			@base.playerLv = baseData.PlayerLv;
			@base.playerExp = baseData.PlayerExp;
			@base.sign = baseData.Signature;
			@base.avatar = baseData.Avatar;
			@base.isQuestionnaire = baseData.Questionnaire == 1;
			@base.friendReceiveGold = baseData.FriendReceiveGold;
			@base.favouriteCardId = baseData.FavouriteCardId;
			@base.isNewbie = baseData.NewHandChangeName;
			@base.logCount = baseData.BeatPoints;
			BaseInfo = @base;
			CheeseData.cheeseUpdateTime = baseData.CheeseUpdateTime;
			Singleton<CollectingModel>.Ref().Parse(baseData.MyCollects);
			Singleton<AchieveTaskModel>.Ref().ParseBase(baseData);
		}

		public void UpdateFavouriteCardId(int cardId)
		{
			if (BaseInfo != null)
			{
				BaseInfo.favouriteCardId = cardId;
			}
		}

		public void SetNewbie(bool isNewbie = true)
		{
			if (BaseInfo != null)
			{
				BaseInfo.isNewbie = isNewbie;
			}
		}

		public Profile ParseProfile(response1608 response)
		{
			Profile profile = new Profile();
			profile.userId = response.UserId;
			profile.nickname = response.Nickname;
			profile.sign = response.Sign;
			profile.avatar = response.Avatar;
			profile.loginDays = response.Logindays;
			profile.roleCollect = response.RoleCollect;
			profile.equipCollect = response.EquipCollect;
			profile.emojiCollect = response.EmojiCollect;
			profile.accWins = response.AccWins;
			profile.totalWins = response.TotalWins;
			profile.winCount = response.WinCount;
			profile.stars = response.Stars;
			profile.roles = response.Roles.ToList();
			profile.equips = response.Equips.ToList();
			profile.records = response.Records.ToList();
			profile.rankRecords = response.RankRecords.ToList();
			profile.standardRecords = response.StandardRecords.ToList();
			profile.peakRecords = response.PeakRecords.ToList();
			profile.cardWins = response.CardWins;
			profile.attention = response.Attention;
			profile.cards = response.Cards.ToList();
			profile.careerData = response.CareerData;
			profile.collectNum = response.Collection;
			profile.cardTotalLv = response.CardTotalLv;
			profile.favoriteId = response.FavouriteCardId;
			profile.vistors = response.Vistors;
			profile.likes = response.Likes;
			profile.fans = response.Fans;
			profile.friendState = response.FriendState;
			profile.chapter = response.Chapter;
			profile.respect = response.Respect;
			profile.isLike = response.IsLike;
			if (profile.records != null)
			{
				profile.records.Sort(delegate(BattleRecord a, BattleRecord b)
				{
					int time = a.Time;
					return -time.CompareTo(b.Time);
				});
			}
			if (profile.cards != null)
			{
				profile.ownHeroCardNum = profile.GetOwnCardNum();
			}
			return profile;
		}

		private bool CheckTeam(int userID)
		{
			PVP.PvpSceneModel pvpSceneModel = Singleton<PVP.PvpSceneModel>.Ref();
			if (pvpSceneModel.IsWatch || Singleton<PVP.PvpSceneModel>.Ref().IsTv)
			{
				return Singleton<PVP.PvpSceneModel>.Ref().WatcherUserID == userID;
			}
			return AccountInfo.userId == userID;
		}

		private bool CheckTeam(string teamID)
		{
			if (string.IsNullOrEmpty(teamID))
			{
				return false;
			}
			if (Singleton<PVP.PvpSceneModel>.Ref().IsWatch || Singleton<PVP.PvpSceneModel>.Ref().IsTv)
			{
				return teamID.Equals(Singleton<PVP.PvpSceneModel>.Ref().WatcherUserID.ToString());
			}
			return teamID.Equals(AccountInfo.userId.ToString());
		}

		public void InitCheeseData()
		{
			if (CheeseData == null)
			{
				int result = 0;
				int result2 = 0;
				int.TryParse(LoadConfigMgr.GetGlobalConfig("cheeseMaxNum").value, out result);
				int.TryParse(LoadConfigMgr.GetGlobalConfig("cheeseIncreaseInterval").value, out result2);
				Cheese cheese = new Cheese();
				cheese.cheeseMaxNum = result;
				cheese.cheeseIncreaseInterval = result2;
				CheeseData = cheese;
			}
			CheeseData.cheeseNum = 0;
			CheeseData.cheeseUpdateTime = 0L;
		}

		public void ParseCheese(CheeseAward cheeseAward)
		{
			Singleton<ItemModel>.Ref().ParseAward(cheeseAward.Award);
			CheeseData.cheeseUpdateTime = cheeseAward.CheeseUpdateTime;
			RefreshCheese();
		}

		public void RefreshCheese()
		{
			ItemModel.Item item = Singleton<ItemModel>.Ref().GetItem(120604);
			if (item != null)
			{
				CheeseData.cheeseNum = item.num;
			}
		}

		private string GetFunctionName(FunctionType funcType)
		{
			switch (funcType)
			{
			case FunctionType.Func_ExchangeCode:
				return "exchangeCodeSwitch";
			case FunctionType.Func_GuideScore:
				return "guideSwitch";
			case FunctionType.Func_DuelMode:
				return "duelModeSwitch";
			case FunctionType.Func_PeakMode:
				return "peakModSwitch";
			case FunctionType.Func_TaskSwitch:
				return "taskSwitch";
			case FunctionType.Func_signInAwardSwitch:
				return "signInAwardSwitch";
			case FunctionType.Func_crystalExtractPurchaseSwitch:
				return "crystalExtractPurchaseSwitch";
			default:
				return "";
			}
		}

		public bool GetFunctionIsOpen(FunctionType funcType)
		{
			int value = 0;
			if (functionSweitchMap != null && functionSweitchMap.TryGetValue(GetFunctionName(funcType), out value))
			{
				return value == 1;
			}
			return false;
		}

		public response1616.Types.state GetFunctionState(FunctionType funcType)
		{
			int value = 0;
			if (functionSweitchMap != null)
			{
				if (!functionSweitchMap.TryGetValue(GetFunctionName(funcType), out value))
				{
					return response1616.Types.state.Close;
				}
				return (response1616.Types.state)value;
			}
			return response1616.Types.state.Close;
		}

		public int GetFunctionParameter(FunctionType funcType)
		{
			Cfg_FunctionSwitch_JsonData value = null;
			(Singleton<CfgMgr>.Ref().GetFile("Cfg_FunctionSwitch_Json.json") as Cfg_FunctionSwitch_JsonReader).DataInFile.TryGetValue(GetFunctionName(funcType), out value);
			return value.parameter;
		}
	}
}
