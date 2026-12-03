// Ported from the 2.1 arm64 build (Game.Model.PVP.Card). All methods ported. Revival: none needed.
using System;
using System.Collections.Generic;
using Game.Config;
using Game.Manager;
using Game.UI.Logic;

namespace Game.Model.PVP
{
	[Serializable]
	public class Card
	{
		public string Id;

		public int Lv;

		public int Revol;

		public string SkillId;

		public string Name;

		public int Owner;

		public string OwnerCellId;

		public string OwnerName;

		public int OwnerPos;

		public int Power;

		public int ServerPower;

		public int UnDirectUse;

		public string Desc;

		public CardType Type;

		public Dictionary<int, int> MagicCardType;

		public bool IsZoom;

		public bool IsError;

		public int CfgSkillType;

		public PvpBaseCardView CardView;

		public bool IsEnemy;

		public List<State> Buffs;

		public CardRemoveFlag RemoveFlag;

		public ChooseCardFlag CurChooseCardFlag;

		public RecycleAsset StateEffectObjOnly;

		public bool InitDiscard;

		public CardEventType Cety;

		public Cfg_SkillDefine_JsonData Cfg;

		public HistoryCardView HistoryCardView;

		public int HistoryPower;

		public string HistoryDesc;

		public bool ServerReplaceCard;

		public bool CardOwnerDie;

		public bool CanAcion;

		public bool CanUseDirectly
		{
			get
			{
				return UnDirectUse != 1;
			}
		}

		public Card()
		{
			MagicCardType = new Dictionary<int, int>();
		}

		public Card Clone()
		{
			return (Card)MemberwiseClone();
		}
	}
}
