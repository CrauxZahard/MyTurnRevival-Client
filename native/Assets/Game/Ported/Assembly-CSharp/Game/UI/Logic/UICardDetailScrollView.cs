// Ported from the 2.1 arm64 build (Game.UI.Logic.UICardDetailScrollView incl. <>c). All methods ported.
using System.Collections.Generic;
using FancyScrollView;
using Game.Model;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UICardDetailScrollView : FancyScrollView<CardModel.CardDetail>
	{
		[SerializeField]
		public ScrollPositionController scrollPositionController;

		private void Awake()
		{
			scrollPositionController.OnUpdatePosition(delegate(float p)
			{
				UpdatePosition(p);
			});
		}

		public void UpdateData(List<CardModel.CardDetail> data)
		{
			cellData.Clear();
			cellData = data;
			int index = data.FindIndex((CardModel.CardDetail c) => c.ty == CardModel.CardDetailType.HeroCard);
			scrollPositionController.SetDataCount(cellData.Count);
			scrollPositionController.JumpTo(index);
			UpdateContents();
		}
	}
}
