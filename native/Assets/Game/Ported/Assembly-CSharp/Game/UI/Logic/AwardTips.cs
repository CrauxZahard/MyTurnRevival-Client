// Ported from the 2.1 arm64 build (Game.UI.Logic.AwardTips). All methods ported.
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class AwardTips : BaseDialogLayer
	{
		public RectTransform TipsBg;

		public Text TextDesc;

		public RectTransform TextDescRectTransform;

		public GameObject ImgRowRight;

		public GameObject ImgRowLeft;

		private string _desc;

		private float _descTextHeight;

		private Vector3 _posVect;

		private Vector2 _fixVect;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			_desc = extras.GetString("desc");
			_posVect = (Vector3)extras.GetObject("pos");
			_fixVect = (Vector2)extras.GetObject("fixPos");
			FillUI();
			_descTextHeight = TextDesc.preferredHeight; // PORT?: Text vtable slot 0x628, read as preferredHeight
		}

		private void Start()
		{
			ResetTipsPostion();
		}

		private void ResetTipsPostion()
		{
			TipsBg.sizeDelta = new Vector2(TipsBg.sizeDelta.x + 20f, _descTextHeight + 60f);
			TextDescRectTransform.sizeDelta = new Vector2(TextDescRectTransform.sizeDelta.x, _descTextHeight);
			TipsBg.position = _posVect;
			float posX = TipsBg.anchoredPosition3D.x;
			ImgRowLeft.SetActive(posX < 0f);
			ImgRowRight.SetActive(posX >= 0f);
			float anchoredX = TipsBg.anchoredPosition3D.x;
			if (posX < 0f)
			{
				float width = TipsBg.sizeDelta.x;
				TipsBg.anchoredPosition3D = new Vector3(anchoredX + _fixVect.x + width * 0.5f, TipsBg.anchoredPosition3D.y - _fixVect.y, 0f);
			}
			else
			{
				float width = TipsBg.sizeDelta.x;
				TipsBg.anchoredPosition3D = new Vector3(anchoredX - _fixVect.x + width * -0.5f, TipsBg.anchoredPosition3D.y - _fixVect.y, 0f);
			}
		}

		private void FillUI()
		{
			TextDesc.text = _desc;
		}
	}
}
