// Ported from the 2.1 arm64 build (Game.UI.Logic.UIBattleStatusHelpCell). All methods ported.
using System.Collections.Generic;
using Game.Manager;
using Game.Model.Battle;
using Mosframe;
using Tools;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UIBattleStatusHelpCell : IDynamicScrollViewItem
	{
		public RectTransform[] Boxes;

		private int _listItemLength;

		private int _maxBagItemNum;

		private BattleStatusModel _battleStatusModel;

		private List<BattleStatusModel.BattleStatus> _battleStatusList;

		protected override void Awake()
		{
			base.Awake();
			_battleStatusModel = Singleton<BattleStatusModel>.Ref();
			_listItemLength = Boxes.Length;
			_battleStatusList = _battleStatusModel.Get();
			_maxBagItemNum = _battleStatusList.Count;
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			for (int i = 0; i < Boxes.Length; i++)
			{
				UIBattleStatusHelpItem item = Boxes[i].GetComponentInChildren<UIBattleStatusHelpItem>();
				if (item != null)
				{
					item.DoRecycle();
				}
			}
			Boxes = null;
		}

		public override void OnUpdateItem(int index)
		{
			base.OnUpdateItem(index);
			int start = _listItemLength * index;
			for (int i = 0; i < _listItemLength; i++)
			{
				int dataIndex = start + i;
				UIBattleStatusHelpItem item = Boxes[i].GetComponentInChildren<UIBattleStatusHelpItem>();
				if (dataIndex < _maxBagItemNum)
				{
					if (item != null && !item.gameObject.activeSelf)
					{
						item.gameObject.SetActive(true);
					}
					if (item == null)
					{
						item = AssetBundleManager.Instance.LoadPrefab<UIBattleStatusHelpItem>(LoadConfigMgr.GetResourceCode(BattleStatusModel.UIBattleStatusHelpItemPath));
						item.transform.SetParent(Boxes[i], false);
						item.transform.localPosition = Vector3.zero;
						item.transform.localScale = Vector3.one;
					}
					item.Init(_battleStatusList[dataIndex]);
				}
				else if (item != null && item.gameObject.activeSelf)
				{
					item.gameObject.SetActive(false);
				}
			}
		}
	}
}
