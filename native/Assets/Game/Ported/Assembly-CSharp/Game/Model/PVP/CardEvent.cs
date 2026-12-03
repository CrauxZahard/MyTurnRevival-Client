// Ported from the 2.1 arm64 build (Game.Model.PVP.CardEvent). Only the .cctor had code (CardPowerFull).
// Revival: none needed.
namespace Game.Model.PVP
{
	public class CardEvent
	{
		public const string Init = "PVP.CardEvent.Init";

		public const string DealCard = "PVP.CardEvent.DealCard";

		public const string DealCardEnemy = "PVP.CardEvent.DealCardEnemy";

		public const string PlayCard = "PVP.CardEvent.PlayCard";

		public const string ExitCard = "PVP.CardEvent.ExitCard";

		public const string EnterCard = "PVP.CardEvent.EnterCard";

		public const string KeepTransform = "PVP.CardEvent.KeepTransform";

		public static readonly string CardPowerFull = "PVP.CardEvent.CardPowerFull";

		public const string CardPowerHide = "PVP.CardEvent.CardPowerHide";

		public const string AddPowerEvent = "PVP.CardEvent.AddPower";

		public const string UpdateBuffEvent = "CardEvent.UpdateBuffEvent";

		public const string CardTiredEvent = "CardEvent.CardTiredEvent";

		public const string CardOwnerDieEvent = "CardEvent.CardOwnerDieEvent";

		public const string CancelDirectivityCardEvent = "CardEvent.CancelDirectivityCardEvent";

		public const string ExecuteDirectivityCardEvent = "CardEvent.ExecuteDirectivityCardEvent";

		public const string EnableSkillActionEvent = "CardEvent.EnableSkillActionEvent";

		public const string EventRefreshCurCardNum = "CardEvent.EventRefreshCurCardNum";

		public const string EventHideInitCard = "CardEvent.EventHideInitCard";

		public const string EventCardEndFragment = "CardEvent.CardEndFragment";

		public const string EventSkillEndFragmentd = "CardEvent.SkillEndFragment";

		public const string EventTurnEvent = "CardEvent.TurnEvent";

		public const string EventCardError = "CardEvent.CardError";

		public const string ShowKeyWord = "CardEvent.ShowKeyWord";

		public const string Reset = "CardEvent.Reset";
	}
}
