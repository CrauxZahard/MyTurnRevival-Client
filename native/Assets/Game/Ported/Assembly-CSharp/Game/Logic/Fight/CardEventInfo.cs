// Ported from the 2.1 arm64 build (Game.Logic.Fight.CardEventInfo). All methods ported.
// Revival: none needed.
using System.Collections.Generic;
using Game.Controller;
using Game.Model.PVP;
using Protocol;
using Tools;

namespace Game.Logic.Fight
{
	public class CardEventInfo : FrameEventInfo
	{
		public TeamType teamType;

		public List<BCard> Cards;

		public override void Play()
		{
			Singleton<PvpNCardController>.Ref().AddCard2Cache(Cards, SkillUid, teamType);
			Singleton<PvpNCardController>.Ref().PlayCard();
		}
	}
}
