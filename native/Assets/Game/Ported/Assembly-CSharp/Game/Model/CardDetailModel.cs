// Ported from the 2.1 arm64 build (Game.Model.CardDetailModel incl. CollectingItem, FlashCardItem, TalentItem, VoiceItem,
// HeroVoices). All methods ported.
using System.Collections.Generic;
using Game.Config;
using Game.Manager;
using Game.Manager.RedMgr;
using Protocol;
using Tools;

namespace Game.Model
{
	public class CardDetailModel : BaseModel
	{
		public enum VoiceType
		{
			Thinking = 1,
			Timing = 2,
			LackOfMana = 3,
			Banning = 4,
			SuperSkillIsReady = 5,
			Die = 6,
			Victory = 7,
			GeneralPrologue = 8,
			Questioning = 9,
			Replying = 10,
			Unlock = 11,
			Upgrade = 12,
			Like = 13,
			Dislike = 14,
			Bound1 = 15,
			Bound2 = 16,
			Bound3 = 17,
			Bound4 = 18,
			Bound5 = 19,
			Count = 20
		}

		public class CollectingItem
		{
			public int ID;

			public int ActivateItemID;

			public string IconPath;

			public string Name;

			public string Description;

			public int ConsumeID;

			public CollectingStatus Status;

			public int Order;

			public CollectingItem(int id, int activateItemId, string iconPath, string name, string description, int consumeID, CollectingStatus status, int order)
			{
				ID = id;
				ActivateItemID = activateItemId;
				IconPath = iconPath;
				Name = name;
				Description = description;
				ConsumeID = consumeID;
				Status = status;
				Order = order;
			}
		}

		public class FlashCardItem : CollectingItem
		{
			public int CardType;

			public FlashCardItem(int id, int activateItemId, string iconPath, string name, string description, int consumeID, CollectingStatus status, int order, int cardType)
				: base(id, activateItemId, iconPath, name, description, consumeID, status, order)
			{
				CardType = cardType;
			}
		}

		public class TalentItem : CollectingItem
		{
			public int HeroID;

			public string SkillDescription;

			public int ForgetStartTime;

			public int ForgetEndTime;

			public TalentItem(int id, int activateItemId, string iconPath, string name, string description, int consumeID, CollectingStatus status, int order, int heroID, string skillDescription, int forgetStartTime = 0, int forgetEndTime = 0)
				: base(id, activateItemId, iconPath, name, description, consumeID, status, order)
			{
				HeroID = heroID;
				SkillDescription = skillDescription;
				ForgetStartTime = forgetStartTime;
				ForgetEndTime = forgetEndTime;
			}

			public bool CanForgetTalent(bool trialMode = false)
			{
				return Singleton<TalentModel>.Ref().CanForgetTalent(ID, trialMode);
			}
		}

		public class VoiceItem
		{
			public string VoiceWords;

			public string VoicePath;

			public VoiceItem(string voiceWords, string voicePath)
			{
				VoiceWords = voiceWords;
				VoicePath = voicePath;
			}
		}

		public class HeroVoices
		{
			public int Id;

			public int index;

			public List<VoiceItem> VoiceList = new List<VoiceItem>();

			private const string VOICE_UNLOCK_CONDITION = "voiceUnlockStars";

			public void Clear()
			{
				VoiceList.Clear();
			}

			public static void GetVoice(Cfg_HeroSkin_JsonData heroSkinData, VoiceType type, out string voiceWords, out string voicePath)
			{
				voiceWords = string.Empty;
				voicePath = string.Empty;
				if (heroSkinData == null)
				{
					return;
				}
				switch (type)
				{
				case VoiceType.Thinking:
					voiceWords = heroSkinData.thinkingWords;
					voicePath = heroSkinData.thinkingVoice;
					break;
				case VoiceType.Timing:
					voiceWords = heroSkinData.timingWords;
					voicePath = heroSkinData.timingVoice;
					break;
				case VoiceType.LackOfMana:
					voiceWords = heroSkinData.manaWords;
					voicePath = heroSkinData.manaVoice;
					break;
				case VoiceType.Banning:
					voiceWords = heroSkinData.banningWords;
					voicePath = heroSkinData.banningVoice;
					break;
				case VoiceType.SuperSkillIsReady:
					voiceWords = heroSkinData.readyWords;
					voicePath = heroSkinData.readyVoice;
					break;
				case VoiceType.Die:
					voiceWords = heroSkinData.dieWords;
					voicePath = heroSkinData.dieVoice;
					break;
				case VoiceType.Victory:
					voiceWords = heroSkinData.victoryWords;
					voicePath = heroSkinData.victoryVoice;
					break;
				case VoiceType.Unlock:
					voiceWords = heroSkinData.unlockWords;
					voicePath = heroSkinData.unlockVoice;
					break;
				case VoiceType.Upgrade:
					voiceWords = heroSkinData.levelupWords;
					voicePath = heroSkinData.levelupVoice;
					break;
				case VoiceType.Like:
					voiceWords = heroSkinData.likesWords;
					voicePath = heroSkinData.likesVoice;
					break;
				case VoiceType.Dislike:
					voiceWords = heroSkinData.dislikesWords;
					voicePath = heroSkinData.dislikesVoice;
					break;
				case VoiceType.Bound1:
					voiceWords = heroSkinData.bound1Words;
					voicePath = heroSkinData.bound1Voice;
					break;
				case VoiceType.Bound2:
					voiceWords = heroSkinData.bound2Words;
					voicePath = heroSkinData.bound2Voice;
					break;
				case VoiceType.Bound3:
					voiceWords = heroSkinData.bound3Words;
					voicePath = heroSkinData.bound3Voice;
					break;
				case VoiceType.Bound4:
					voiceWords = heroSkinData.bound4Words;
					voicePath = heroSkinData.bound4Voice;
					break;
				case VoiceType.Bound5:
					voiceWords = heroSkinData.bound5Words;
					voicePath = heroSkinData.bound5Voice;
					break;
				}
			}

			public HeroVoices(CardModel.BaseCard heroCard)
			{
				int unlockStar = 0;
				if (heroCard == null || !heroCard.active)
				{
					return;
				}
				Id = heroCard.id;
				Cfg_HeroSkin_JsonData config = Cfg_HeroSkin_JsonReader.GetConfig(SkinModel.GetCfgSkinID(0, heroCard.id));
				if (config == null)
				{
					return;
				}
				string[] stars = LoadConfigMgr.GetGlobalConfig("voiceUnlockStars").value.Split(';');
				for (int i = 0; i < 5; i++)
				{
					GetVoice(config, (VoiceType)(i + 15), out string voiceWords, out string voicePath);
					if (i < stars.Length)
					{
						int.TryParse(stars[i], out unlockStar);
						if (heroCard.star < unlockStar)
						{
							continue;
						}
					}
					VoiceList.Add(new VoiceItem(voiceWords, voicePath));
				}
				for (int j = 13; j < 15; j++)
				{
					GetVoice(config, (VoiceType)j, out string voiceWords2, out string voicePath2);
					VoiceList.Add(new VoiceItem(voiceWords2, voicePath2));
				}
			}
		}

		private const string ILLUSTRATION_UNLOCK_CONDITION = "illustrationUnlockStars";

		private const string VOICE_UNLOCK_CONDITION = "voiceUnlockStars";

		public static void CheckUnlock(ItemModel.Item item)
		{
			if (item == null || item.cfg == null || item.cfg.GetItemType() != ItemType.Skin)
			{
				return;
			}
			int skinId = item.cfg.para1;
			Cfg_HeroSkin_JsonData config = Cfg_HeroSkin_JsonReader.GetConfig(skinId);
			int heroId = (config != null) ? config.heroId : 0;
			Singleton<RedPointModel>.Ref().AddLocalRedPos((int)RedPosType.Skin, heroId, skinId);
		}

		public static void CheckUnlock(Card oldCard, Card card)
		{
			int unlockStar = 0;
			if (card == null || card.CardType != 3)
			{
				return;
			}
			int oldStar = (oldCard != null) ? oldCard.MaxStar : 0;
			if (oldStar == card.MaxStar)
			{
				return;
			}
			int.TryParse(LoadConfigMgr.GetGlobalConfig("illustrationUnlockStars").value, out int illustrationStar);
			if (oldStar < illustrationStar && card.MaxStar >= illustrationStar)
			{
				Singleton<RedPointModel>.Ref().AddLocalRedPos((int)RedPosType.Picture, card.CardId, card.CardId);
			}
			string[] stars = LoadConfigMgr.GetGlobalConfig("voiceUnlockStars").value.Split(';');
			if (stars == null || stars.Length < 1)
			{
				return;
			}
			for (int i = 0; i < stars.Length; i++)
			{
				int.TryParse(stars[i], out unlockStar);
				if (oldStar < unlockStar)
				{
					if (card.MaxStar < unlockStar)
					{
						break;
					}
					Singleton<RedPointModel>.Ref().AddLocalRedPos((int)RedPosType.Voice, card.CardId, i);
				}
			}
		}
	}
}
