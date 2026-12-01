// Ported from the 2.1 arm64 build (Game.UI.Logic.UITabGroup). All methods ported (incl. ctor field initializer, closures).
// Note: RemoveEntryAt/SetEntryActive bound checks are "index < 0 || index > Count" as in the original (b.ge).
using System.Collections.Generic;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UITabGroup : MonoBehaviour
	{
		[SerializeField]
		private bool AllowRepeatSelected;

		private List<UITabEntry> entries = new List<UITabEntry>();

		private UITabEntry selectedTabEntry;

		public void ClearEntry()
		{
			foreach (UITabEntry entry in entries)
			{
				entry.OnDestroy();
				entry.gameObject.Destroy();
			}
			entries.Clear();
		}

		protected virtual void OnDestroy()
		{
			foreach (UITabEntry entry in entries)
			{
				entry.OnDestroy();
			}
			selectedTabEntry = null;
		}

		public virtual void SelectTabIndex(int index)
		{
			if (index >= 0 && entries.Count > index)
			{
				OnSelectEntry(entries[index]);
			}
		}

		public virtual void SelectTabEntry(int tabIndex)
		{
			if (entries.Count >= 1)
			{
				OnSelectEntry(entries.Find((UITabEntry entry) => entry.TabIndex == tabIndex));
			}
		}

		public virtual UITabEntry GetEntry(int tabIndex)
		{
			if (entries.Count < 1)
			{
				return null;
			}
			return entries.Find((UITabEntry entry) => entry.TabIndex == tabIndex);
		}

		public virtual void AddEntry(UITabEntry entry)
		{
			if (entry != null)
			{
				entry.Callback = OnSelectEntry;
				AddButtonListener(entry);
				entries.Add(entry);
			}
		}

		public virtual void RemoveEntry(UITabEntry entry)
		{
			if (entry != null)
			{
				entries.Remove(entry);
			}
		}

		public virtual void RemoveEntryAt(int tabIndex)
		{
			if (tabIndex >= 0 && entries.Count >= tabIndex)
			{
				entries.RemoveAt(tabIndex);
			}
		}

		public virtual void SetEntryActive(int tabIndex, bool active = true)
		{
			if (tabIndex >= 0 && entries.Count >= tabIndex)
			{
				entries[tabIndex].gameObject.SetActive(active);
			}
		}

		protected void AddButtonListener(UITabEntry entry)
		{
			entry.Tab.onClick.AddListener(delegate
			{
				OnPreSelectEntry(entry);
			});
		}

		protected void OnPreSelectEntry(UITabEntry entry)
		{
			if (entry != selectedTabEntry || AllowRepeatSelected)
			{
				if (entry.OnPreSelected != null)
				{
					entry.OnPreSelected(entry);
				}
				else
				{
					OnSelectEntry(entry);
				}
			}
		}

		protected void OnSelectEntry(UITabEntry entry)
		{
			if (AllowRepeatSelected && entry == selectedTabEntry)
			{
				if (entry.OnSelected != null)
				{
					entry.OnSelected(entry);
				}
				return;
			}
			if (selectedTabEntry != null)
			{
				selectedTabEntry.SwapOut();
			}
			entry.SwapIn();
			if (entry.OnSelected != null)
			{
				entry.OnSelected(entry);
			}
			selectedTabEntry = entry;
		}
	}
}
