// Ported from the 2.1 arm64 build (Game.UI.Logic.ItemTips). All methods ported.
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class ItemTips : BaseDialogLayer
	{
		public RectTransform TipsBg;

		public Text TextName;

		public Text TextDesc;

		public RectTransform TextDescRectTransform;

		private string _name;

		private string _desc;

		private float _descTextHeight;

		private int _changeAlignment;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			_name = extras.GetString("name");
			_desc = extras.GetString("desc");
			_changeAlignment = extras.GetInt("changeAlignment");
			_descTextHeight = TextDesc.preferredHeight;
			InitUI();
		}

		private void Start()
		{
			SetTipsPostion();
		}

		private void SetTipsPostion()
		{
			if (TextDesc.preferredHeight != _descTextHeight)
			{
				TipsBg.sizeDelta = new Vector2(TipsBg.sizeDelta.x, TipsBg.sizeDelta.y + (TextDesc.preferredHeight - _descTextHeight) + 5f);
				TextDescRectTransform.sizeDelta = new Vector2(TextDescRectTransform.sizeDelta.x, TextDescRectTransform.sizeDelta.y + (TextDesc.preferredHeight - _descTextHeight));
			}
			Vector2 screenPos;
			if (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.Android)
			{
				if (Input.touchCount <= 0)
				{
					TipsBg.pivot = Vector2.one * 0.5f;
					TipsBg.anchoredPosition = Vector2.zero;
					return;
				}
				screenPos = Input.GetTouch(0).position;
			}
			else
			{
				screenPos = Input.mousePosition;
			}
			Vector2 size = TipsBg.sizeDelta;
			Canvas canvas = LayerManager.GetInstance().GetRootCanvas().GetComponent<Canvas>();
			CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
			Camera worldCamera = canvas.worldCamera;
			Vector2 localPoint = Vector2.zero;
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas.transform as RectTransform, screenPos, worldCamera, out localPoint))
			{
				float x = localPoint.x - size.x > scaler.referenceResolution.x * -0.5f
					? localPoint.x - size.x * 0.5f + -10f
					: size.x * 0.5f + localPoint.x + 10f;
				float belowY = localPoint.y + -10f;
				float y = localPoint.y - size.y > scaler.referenceResolution.y * -0.5f
					? belowY
					: size.y + localPoint.y + 10f;
				if (!(belowY - size.y > scaler.referenceResolution.y * -0.5f))
				{
					y = size.y + scaler.referenceResolution.y * -0.5f;
				}
				TipsBg.anchoredPosition = new Vector2(x, y);
			}
		}

		private void InitUI()
		{
			TextName.text = _name;
			TextDesc.text = _desc;
			TextDesc.alignment = (TextAnchor)_changeAlignment;
		}
	}
}
