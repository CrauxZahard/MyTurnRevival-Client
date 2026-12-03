// Ported from the 2.1 arm64 build (Game.UI.Logic.UIDrawCardRecordItem). All methods ported. Revival: none needed.
using Game.Config;
using Game.Manager;
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIDrawCardRecordItem : MonoBehaviour
	{
		public Image TypeIcon;

		public Image RarityIcon;

		public Text Description;

		public GameObject NewObj;

		public Text Time;

		public DrawCardRecordModel.DrawCardRecordItem record
		{
			set
			{
				Reset();
				Init(value);
			}
		}

		private void Init(DrawCardRecordModel.DrawCardRecordItem record)
		{
			if (record == null)
			{
				return;
			}
			if (!string.IsNullOrEmpty(record.TypeIcon))
			{
				TypeIcon.enabled = true;
				TypeIcon.sprite = UITools.LoadObject<Sprite>(record.TypeIcon);
			}
			if (!string.IsNullOrEmpty(record.RarityIcon))
			{
				RarityIcon.enabled = true;
				RarityIcon.sprite = UITools.LoadObject<Sprite>(record.RarityIcon);
				RarityIcon.SetNativeSize();
			}
			if (!string.IsNullOrEmpty(record.Name))
			{
				Description.text = record.Name
					+ ((record.ItemType == ItemType.TalentStone) ? LanguageMgr.LanguageUI("UI_Lobby_DrawCard_Records_Prefab_12") : string.Empty)
					+ (record.IsUp ? LanguageMgr.LanguageUI("UI_Lobby_DrawCard_Records_Prefab_8") : string.Empty);
			}
			if (record.IsNew)
			{
				NewObj.SetActive(true);
			}
			Time.text = TimeTools.ConvertMsToDateTime(record.Time).ToString("MM/dd HH:mm:ss");
		}

		public void Reset()
		{
			TypeIcon.enabled = false;
			RarityIcon.enabled = false;
			Description.text = string.Empty;
			Time.text = string.Empty;
			NewObj.SetActive(false);
		}
	}
}
