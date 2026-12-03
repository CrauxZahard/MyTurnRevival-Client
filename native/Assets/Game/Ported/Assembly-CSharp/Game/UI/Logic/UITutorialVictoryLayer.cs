// Ported from the 2.1 arm64 build (Game.UI.Logic.UITutorialVictoryLayer). All methods ported. ParseConfig splits the
// alignment / move-direction numbers into decimal digits (Mathf.Log10 / Mathf.Pow, as in the original).
// Revival: none needed.
using Tools;
using Game.Config;
using Game.Controller;
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UITutorialVictoryLayer : BaseDialogLayer
	{
		public const string TutorialLevelKey = "TutorialLevel";

		public Transform EmotionFieldTrans;

		private const string OnAutoPlayNextTutorialFunc = "OnPlayNextEmotionField";

		private const string OnTouchEnabledFunc = "OnTouchEnabled";

		private const float DELAY_ALLOW_TOUCH_TIME = 0.5f;

		private UITutorialEmotionFieldItem _emotionFieldItem;

		private Cfg_Tutorial_JsonData _cfg;

		private string[] _tips;

		private string[] _emotionIcons;

		private int[] _emotionAlignments;

		private int[] _moveDirections;

		private int _index;

		private bool _allowTouch;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				int tutorialLevel = extras.GetInt("TutorialLevel");
				_cfg = UITutorialLayer.GetTutorialConfig((int)((tutorialLevel == 1) ? TutorialController.TutorialType.Victory_Level1 : TutorialController.TutorialType.Victory_Level2));
			}
			InitUI();
		}

		public override void OnRegisterEvent()
		{
			UITools.ReceiveMessage("BattleReconnectController.ReconnectEvent", OnReconnectEvent);
		}

		public override void OnExit()
		{
			base.OnExit();
			CancelInvoke("OnPlayNextEmotionField");
			CancelInvoke("OnTouchEnabled");
		}

		private void InitUI()
		{
			ParseConfig(_cfg);
			InitEmotionField(0);
		}

		private void ParseConfig(Cfg_Tutorial_JsonData cfg)
		{
			if (cfg == null)
			{
				return;
			}
			_tips = _cfg.tips.Split(';');
			_emotionIcons = _cfg.emotionIcon.Split(';');
			int digits = (int)Mathf.Log10(_cfg.emotionAlignment);
			_emotionAlignments = new int[digits + 1];
			for (int i = digits; i >= 0; i--)
			{
				_emotionAlignments[digits - i] = _cfg.emotionAlignment / (int)Mathf.Pow(10f, i) % 10;
			}
			digits = (int)Mathf.Log10(_cfg.moveDirection);
			_moveDirections = new int[digits + 1];
			for (int j = digits; j >= 0; j--)
			{
				_moveDirections[digits - j] = _cfg.moveDirection / (int)Mathf.Pow(10f, j) % 10;
			}
		}

		private void InitEmotionField(int index)
		{
			if (_cfg != null)
			{
				Vector2 position = new Vector2(_cfg.position[index * 2], _cfg.position[index * 2 + 1]);
				string content = (_tips != null && _tips.Length > index) ? _tips[index] : string.Empty;
				Vector4 anchors = new Vector4(_cfg.anchors[index * 4], _cfg.anchors[index * 4 + 1], _cfg.anchors[index * 4 + 2], _cfg.anchors[index * 4 + 3]);
				Vector2 pivot = new Vector2(_cfg.pivot[index * 2], _cfg.pivot[index * 2 + 1]);
				TutorialModel.TutorialTextField textField = new TutorialModel.TutorialTextField(content, string.Empty, position, anchors, pivot);
				string emotionIconPath = (_emotionIcons != null && _emotionIcons.Length > index) ? _emotionIcons[index] : string.Empty;
				TutorialModel.TutorialEmotionField emotionField = new TutorialModel.TutorialEmotionField(textField, emotionIconPath, _emotionAlignments[index], _moveDirections[index]);
				InitEmotionField(emotionField);
				if (_cfg.time > 0f)
				{
					Invoke("OnPlayNextEmotionField", _cfg.time);
				}
			}
		}

		private void InitEmotionField(TutorialModel.TutorialEmotionField emotionField)
		{
			if (_emotionFieldItem == null)
			{
				_emotionFieldItem = UIView<UITutorialEmotionFieldItem>.Load(EmotionFieldTrans);
			}
			if (_emotionFieldItem != null)
			{
				Bundle bundle = new Bundle();
				bundle.PutObject("EmotionField", emotionField);
				_emotionFieldItem.OnEnter(bundle);
			}
			_allowTouch = false;
			CancelInvoke("OnTouchEnabled");
			Invoke("OnTouchEnabled", 0.5f);
		}

		private void OnTouchEnabled()
		{
			_allowTouch = true;
		}

		private void OnCloseLayer()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_Tutorial_Victory_Prefab), true);
		}

		public void OnPlayNextEmotionField()
		{
			if (_allowTouch)
			{
				if (_tips != null && _index < _tips.Length - 1)
				{
					CancelInvoke("OnPlayNextEmotionField");
					_index++;
					InitEmotionField(_index);
				}
				else
				{
					OnCloseLayer();
				}
			}
		}

		private void OnReconnectEvent(params object[] param)
		{
			OnCloseLayer();
		}
	}
}
