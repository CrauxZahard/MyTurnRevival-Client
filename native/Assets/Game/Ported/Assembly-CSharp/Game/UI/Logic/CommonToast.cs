// Ported from the 2.1 arm64 build (Game.UI.Logic.CommonToast, incl. <>c). All methods ported.
using DG.Tweening;
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class CommonToast : BaseDialogLayer
	{
		public RectTransform RectPos;

		public Text TextDesc;

		public RectTransform TextDescRectTransform;

		private string _fontSize;

		private string _fontColor;

		private string _desc;

		private Vector3 _posVect;

		private Vector2 _fixVect;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			_fontSize = extras.GetString("fontSize");
			_fontColor = extras.GetString("fontColor");
			_desc = extras.GetString("desc");
			_posVect = (Vector3)extras.GetObject("pos");
			_fixVect = (Vector2)extras.GetObject("fixPos");
			FillUI();
		}

		private void Start()
		{
			ResetTipsPostion();
		}

		private void ResetTipsPostion()
		{
			TextDescRectTransform.sizeDelta = new Vector2(TextDesc.preferredWidth, TextDesc.preferredHeight);
			RectPos.position = _posVect;
			RectPos.anchoredPosition3D = new Vector3(RectPos.anchoredPosition3D.x + _fixVect.x, RectPos.anchoredPosition3D.y + _fixVect.y, 0f);
			PlayAnim();
		}

		private void FillUI()
		{
			int result = 0;
			Color color = default(Color);
			if (!string.IsNullOrEmpty(_fontSize))
			{
				int.TryParse(_fontSize, out result);
				TextDesc.fontSize = result;
			}
			if (!string.IsNullOrEmpty(_fontColor))
			{
				ColorUtility.TryParseHtmlString(_fontColor, out color);
				TextDesc.color = color;
			}
			TextDesc.text = _desc;
		}

		private void PlayAnim()
		{
			TextDesc.DOFade(0f, 0f);
			DOTween.Sequence().Insert(0f, TextDesc.DOFade(1f, 0.5f)).Insert(0f, TextDesc.transform.DOLocalMoveY(15f, 0.5f))
				.Insert(0.5f, TextDesc.transform.DOLocalMoveY(18f, 0.4f))
				.Insert(0.9f, TextDesc.DOFade(0f, 0.5f))
				.Insert(0.9f, TextDesc.transform.DOLocalMoveY(28f, 0.5f))
				.OnComplete(delegate
				{
					LayerManager.CloseLayerJustName(new Intent(LayerType.UI_Lobby_CommonToast_Prefab), true);
				});
		}
	}
}
