// Ported from the 2.1 arm64 build (Game.Controller.PVPCardSortController incl. the <PlayNext>b__7_0/7_1 lambdas).
// All methods ported. Revival: none needed.
using Game.Model.PVP;
using Tools;

namespace Game.Controller
{
	public class PVPCardSortController
	{
		private bool _isSort;

		private bool _isPlaySort;

		private PvpCardModel _pvpCardModel = Singleton<PvpCardModel>.Ref();

		private PvpSceneController _pvpSceneController = Singleton<PvpSceneController>.Ref();

		private PvpSceneModel _pvpSceneModel = Singleton<PvpSceneModel>.Ref();

		public void Clear()
		{
			_pvpCardModel.ClearSortCardData();
		}

		private void PlayNext()
		{
			SortCard sortCard;
			while ((sortCard = _pvpCardModel.GetFristSortCardData()) != null)
			{
				_isPlaySort = true;
				Card card = _pvpCardModel.GetCard(TeamType.Other, sortCard.id);
				if (card != null && card.CardView != null)
				{
					switch (sortCard.ty)
					{
					case SortCardType.Auto:
						// the view calls back when done; the callback removes the entry and plays the next one
						card.CardView.Zoom(() =>
						{
							_pvpCardModel.RemoveFristSortCardData();
							PlayNext();
						});
						return;
					case SortCardType.In:
						card.CardView.Zoom(SortCardType.In, null);
						break;
					case SortCardType.Out:
					case SortCardType.Reset:
						card.CardView.ReZoom();
						break;
					case SortCardType.Drag:
						card.CardView.AnimDrag(() =>
						{
							_pvpCardModel.RemoveFristSortCardData();
							PlayNext();
						});
						return;
					default:
						// unknown type: stop without clearing _isPlaySort (as the original)
						return;
					}
				}
				_pvpCardModel.RemoveFristSortCardData();
			}
			_isPlaySort = false;
		}

		public void StartSort()
		{
			_isSort = true;
		}

		public void StopSort()
		{
			_pvpCardModel.ClearSortCardData();
			_isSort = false;
		}

		public void PlaySortCard()
		{
			if (!_isPlaySort)
			{
				PlayNext();
			}
		}

		public void SendSortCardData(string id, SortCardType ty = SortCardType.Auto)
		{
			if (!_isSort && _pvpSceneModel.CheckTurnMe())
			{
				_pvpSceneController.Req1118(id, ty);
			}
		}

		public void SendSortCardDataForInitCard(string id)
		{
			_pvpSceneController.Req1118(id, SortCardType.Auto);
		}
	}
}
