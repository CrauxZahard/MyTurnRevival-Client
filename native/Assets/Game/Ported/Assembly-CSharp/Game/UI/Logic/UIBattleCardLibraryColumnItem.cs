// Ported from the 2.1 arm64 build (Game.UI.Logic.UIBattleCardLibraryColumnItem). All methods ported, incl. the
// lambdas <Init>b__5_0 (OnItemHandlerParamChanged) and <>c.<Clear>b__6_0 (DoRecycle each view).
using System;
using System.Collections.Generic;
using Game.Model.PVP;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UIBattleCardLibraryColumnItem : MonoBehaviour
	{
		public GameObject EmptyObj;

		public Transform LayoutTrans;

		private List<UIBattleSimpleCardView> views = new List<UIBattleSimpleCardView>();

		private Action<Card> onClicked;

		public void Init(Action<Card> onClicked)
		{
			this.onClicked = onClicked;
		}

		public void Init(List<CardLibraryItemHandlerParam> handerParams)
		{
			if (handerParams != null && handerParams.Count >= 1)
			{
				handerParams.ForEach(delegate(CardLibraryItemHandlerParam param)
				{
					OnItemHandlerParamChanged(param);
				});
			}
			else
			{
				Clear();
			}
		}

		private void Clear()
		{
			views.ForEach(delegate(UIBattleSimpleCardView view)
			{
				if (view != null)
				{
					view.DoRecycle();
				}
			});
			views.Clear();
		}

		private void OnDestroy()
		{
			Clear();
		}

		private void OnItemHandlerParamChanged(CardLibraryItemHandlerParam param)
		{
			if (param == null)
			{
				return;
			}
			UIBattleSimpleCardView view = null;
			switch (param.handleType)
			{
			case CardLibrarySlotItemHandleType.Insert:
				view = UIBattleSimpleCardView.CreateSimpleCardView(LayoutTrans);
				if (view != null)
				{
					view.Init(onClicked);
					views.Insert(param.index, view);
				}
				break;
			case CardLibrarySlotItemHandleType.Move:
				if (views.Count > param.index && views.Count > param.secondIndex)
				{
					view = views[param.secondIndex];
				}
				break;
			case CardLibrarySlotItemHandleType.Remove:
				if (views.Count > param.index)
				{
					views[param.index].DoRecycle();
					views.RemoveAt(param.index);
				}
				break;
			}
			if (view != null && view.transform != null)
			{
				if (view.transform != null)
				{
					view.transform.SetSiblingIndex(param.index);
				}
				view.card = param.card;
			}
		}
	}
}
