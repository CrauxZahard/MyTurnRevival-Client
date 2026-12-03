// Ported from the 2.1 arm64 build (Game.UI.Logic.UITutorialLayer). All methods ported, incl. the .ctor
// (_tutorialType = FirstHero). InitUI(cfg)'s switch on cfg.type (TutorialItemType): jump table read from the .so; the
// colour divisor 255 and the 0.01 time threshold read from the .so too. Revival: none needed.
using Tools;
using System;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UITutorialLayer : BaseDialogLayer
	{
		public const string TutorialTypeKey = "TutorialType";

		public const string ParamKey = "Param";

		public const string PrepareViewDisappearEvent = "UITutorialLayer.PrepareViewDisappearEvent";

		public const string ViewWillDisappearEvent = "UITutorialLayer.ViewWillDisappearEvent";

		public const float ViewDisappearAnimTime = 0.3f;

		public RectTransform RectTrans;

		private const string OnViewWillDisappearFunc = "OnViewWillDisappear";

		private const string OnTimeStoppedFunc = "OnCloseLayer";

		private TutorialController.TutorialType _tutorialType = TutorialController.TutorialType.FirstHero;

		private object[] _params;

		private Action _callback;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_tutorialType = (TutorialController.TutorialType)extras.GetInt("TutorialType");
				_params = extras.GetObjects("Param");
				_callback = (_params != null && _params.Length != 0) ? (_params[_params.Length - 1] as Action) : null;
			}
			InitUI();
		}

		public override void OnExit()
		{
			base.OnExit();
			CancelInvoke("OnViewWillDisappear");
			CancelInvoke("OnCloseLayer");
			if (_callback != null)
			{
				_callback();
			}
		}

		private void InitUI()
		{
			Cfg_Tutorial_JsonData tutorialConfig = GetTutorialConfig((int)_tutorialType);
			if (tutorialConfig != null)
			{
				InitUI(tutorialConfig);
				if ((double)tutorialConfig.time > 0.01)
				{
					Invoke("OnViewWillDisappear", tutorialConfig.time);
					Invoke("OnCloseLayer", tutorialConfig.time + 0.3f);
				}
			}
		}

		private void InitUI(Cfg_Tutorial_JsonData cfg)
		{
			Vector4 anchors = new Vector4(cfg.anchors[0], cfg.anchors[1], cfg.anchors[2], cfg.anchors[3]);
			Vector2 pivot = new Vector2(cfg.pivot[0], cfg.pivot[1]);
			Vector2 position = (cfg.position != null && cfg.position.Count > 0) ? new Vector2(cfg.position[0], cfg.position[1]) : Vector2.zero;
			switch ((TutorialItemType)cfg.type)
			{
			case TutorialItemType.TextField:
			{
				Color backgroundColor = new Color((float)cfg.param[0] / 255f, (float)cfg.param[1] / 255f, (float)cfg.param[2] / 255f, (float)cfg.param[3] / 255f);
				Color fontColor = new Color((float)cfg.param[4] / 255f, (float)cfg.param[5] / 255f, (float)cfg.param[6] / 255f, (float)cfg.param[7] / 255f);
				if (_params != null && _params.Length != 0)
				{
					position = (Vector2)_params[0];
				}
				TutorialModel.TutorialTextField textField = new TutorialModel.TutorialTextField(cfg.tips, cfg.vocal, position, anchors, pivot);
				UITutorialColoredTextFieldItem.Create(new TutorialModel.TutorialColoredTextField(textField, backgroundColor, fontColor), RectTrans);
				break;
			}
			case TutorialItemType.MultiTextField:
			{
				Color backgroundColor2 = new Color((float)cfg.param[0] / 255f, (float)cfg.param[1] / 255f, (float)cfg.param[2] / 255f, (float)cfg.param[3] / 255f);
				Color fontColor2 = new Color((float)cfg.param[4] / 255f, (float)cfg.param[5] / 255f, (float)cfg.param[6] / 255f, (float)cfg.param[7] / 255f);
				if (_params == null || _params.Length == 0 || _params[0] == null)
				{
					break;
				}
				Vector3[] screenPoints = (Vector3[])_params[0];
				if (screenPoints.Length != 0)
				{
					TutorialModel.TutorialColoredTextField[] coloredTextFields = new TutorialModel.TutorialColoredTextField[screenPoints.Length];
					for (int i = 0; i < screenPoints.Length; i++)
					{
						Vector2 textPosition = ScreenPointToLocalPointInRectangle(RectTrans, screenPoints[i]) + new Vector2(cfg.param[8], cfg.param[9]);
						TutorialModel.TutorialTextField textField2 = new TutorialModel.TutorialTextField(cfg.tips, cfg.vocal, textPosition, anchors, pivot);
						coloredTextFields[i] = new TutorialModel.TutorialColoredTextField(textField2, backgroundColor2, fontColor2);
					}
					UITutorialMultiTextCompositeFieldItem.Create(coloredTextFields, RectTrans);
				}
				break;
			}
			case TutorialItemType.EmotionField:
			case TutorialItemType.ArrowedEmotionField:
			{
				RectTransform rectTransform = (_params != null && _params.Length != 0) ? (_params[0] as RectTransform) : null;
				if (rectTransform != null)
				{
					position = rectTransform.anchoredPosition + new Vector2(cfg.param[0], cfg.param[1]);
				}
				TutorialModel.TutorialTextField textField3 = new TutorialModel.TutorialTextField(cfg.tips, cfg.vocal, position, anchors, pivot);
				UITutorialEmotionFieldItem.Create(new TutorialModel.TutorialEmotionField(textField3, cfg.emotionIcon, cfg.emotionAlignment, cfg.moveDirection), RectTrans);
				break;
			}
			case TutorialItemType.ArrowStyle1TextField:
			{
				TutorialModel.TutorialTextField textField4 = new TutorialModel.TutorialTextField(cfg.tips, cfg.vocal, position, anchors, pivot);
				UITutorialArrowStyle1TextFieldItem.Create(new TutorialModel.TutorialArrowedTextField(textField4, cfg.arrowDirection / 10, cfg.arrowDirection % 10), RectTrans);
				break;
			}
			case TutorialItemType.ArrowStyle2TextField:
			{
				TutorialModel.TutorialTextField textField5 = new TutorialModel.TutorialTextField(cfg.tips, cfg.vocal, position, anchors, pivot);
				UITutorialArrowStyle2TextFieldItem.Create(new TutorialModel.TutorialArrowedTextField(textField5, cfg.arrowDirection / 10, cfg.arrowDirection % 10), RectTrans);
				break;
			}
			case TutorialItemType.Decorated2DEmotionCompositeField:
			{
				TutorialModel.TutorialTextField textField6 = new TutorialModel.TutorialTextField(cfg.tips, cfg.vocal, position, anchors, pivot);
				TutorialModel.TutorialEmotionField emotionField = new TutorialModel.TutorialEmotionField(textField6, cfg.emotionIcon, cfg.emotionAlignment, cfg.moveDirection);
				Vector2 decoratedPosition = new Vector2(cfg.position[2], cfg.position[3]);
				Vector4 decoratedAnchors = new Vector4(cfg.effectParam[0], cfg.effectParam[1], cfg.effectParam[2], cfg.effectParam[3]);
				Vector2 decoratedPivot = new Vector2(cfg.effectParam[4], cfg.effectParam[5]);
				TutorialModel.Tutorial2DDecoratedField decorated2DField = new TutorialModel.Tutorial2DDecoratedField(cfg.effectPath, decoratedPosition, decoratedAnchors, decoratedPivot);
				UI2DDecoratedEmotionCompositeFieldItem.Create(new TutorialModel.Tutorial2DDecoratedEmotionCompositeField(emotionField, decorated2DField), RectTrans);
				break;
			}
			case TutorialItemType.Decorated2DEmotionArrowStyle1TextCompositeField:
			{
				string[] tips = cfg.tips.Split(';');
				string content = (tips != null && tips.Length != 0) ? tips[0] : string.Empty;
				TutorialModel.TutorialTextField textField7 = new TutorialModel.TutorialTextField(content, cfg.vocal, position, anchors, pivot);
				TutorialModel.TutorialEmotionField emotionField2 = new TutorialModel.TutorialEmotionField(textField7, cfg.emotionIcon, cfg.emotionAlignment, cfg.moveDirection);
				Vector3 screenPoint = (_params != null && _params.Length != 0) ? ((Vector3)_params[0]) : Vector3.zero;
				Vector4 decoratedAnchors2 = new Vector4(cfg.effectParam[0], cfg.effectParam[1], cfg.effectParam[2], cfg.effectParam[3]);
				Vector2 decoratedPivot2 = new Vector2(cfg.effectParam[4], cfg.effectParam[5]);
				TutorialModel.Tutorial2DDecoratedField decorated2DField2 = new TutorialModel.Tutorial2DDecoratedField(cfg.effectPath, screenPoint, decoratedAnchors2, decoratedPivot2);
				TutorialModel.Tutorial2DDecoratedEmotionCompositeField decorated2DEmotionCompositeField = new TutorialModel.Tutorial2DDecoratedEmotionCompositeField(emotionField2, decorated2DField2);
				string content2 = (tips != null && tips.Length > 1) ? tips[1] : string.Empty;
				Vector2 textPosition2 = ScreenPointToLocalPointInRectangle(RectTrans, screenPoint) + new Vector2(cfg.param[0], cfg.param[1]);
				Vector4 anchors2 = new Vector4(cfg.anchors[4], cfg.anchors[5], cfg.anchors[6], cfg.anchors[7]);
				Vector2 pivot2 = new Vector2(cfg.pivot[2], cfg.pivot[3]);
				TutorialModel.TutorialTextField textField8 = new TutorialModel.TutorialTextField(content2, cfg.vocal, textPosition2, anchors2, pivot2);
				TutorialModel.TutorialArrowedTextField arrowedTextField = new TutorialModel.TutorialArrowedTextField(textField8, cfg.arrowDirection / 10, cfg.arrowDirection % 10);
				UI2DDecoratedEmotionArrowTextCompositeFieldItem.Create(new TutorialModel.Tutorial2DDecoratedEmotionArrowTextCompositeField(decorated2DEmotionCompositeField, arrowedTextField, 0), RectTrans);
				break;
			}
			case TutorialItemType.Decorated3DEmotionArrowStyle1TextCompositeField:
			{
				string[] tips2 = cfg.tips.Split(';');
				string content3 = (tips2 != null && tips2.Length != 0) ? tips2[0] : string.Empty;
				TutorialModel.TutorialTextField textField9 = new TutorialModel.TutorialTextField(content3, cfg.vocal, position, anchors, pivot);
				TutorialModel.TutorialEmotionField emotionField3 = new TutorialModel.TutorialEmotionField(textField9, cfg.emotionIcon, cfg.emotionAlignment, cfg.moveDirection);
				Transform effectParent = (_params != null && _params.Length != 0) ? (_params[0] as Transform) : null;
				Vector3 screenPoint2 = (_params != null && _params.Length > 1) ? ((Vector3)_params[1]) : Vector3.zero;
				Vector2 textPosition3 = ScreenPointToLocalPointInRectangle(RectTrans, screenPoint2) + new Vector2(cfg.param[0], cfg.param[1]);
				TutorialModel.Tutorial3DDecoratedEmotionCompositeField decorated3DEmotionCompositeField = new TutorialModel.Tutorial3DDecoratedEmotionCompositeField(emotionField3, cfg.effectPath, effectParent, true);
				string content4 = (tips2 != null && tips2.Length > 1) ? tips2[1] : string.Empty;
				Vector4 anchors3 = new Vector4(cfg.anchors[4], cfg.anchors[5], cfg.anchors[6], cfg.anchors[7]);
				Vector2 pivot3 = new Vector2(cfg.pivot[2], cfg.pivot[3]);
				TutorialModel.TutorialTextField textField10 = new TutorialModel.TutorialTextField(content4, cfg.vocal, textPosition3, anchors3, pivot3);
				TutorialModel.TutorialArrowedTextField arrowedTextField2 = new TutorialModel.TutorialArrowedTextField(textField10, cfg.arrowDirection / 10, cfg.arrowDirection % 10);
				UI3DDecoratedEmotionArrowTextCompositeFieldItem.Create(new TutorialModel.Tutorial3DDecoratedEmotionArrowTextCompositeField(decorated3DEmotionCompositeField, arrowedTextField2, 0), RectTrans);
				break;
			}
			case TutorialItemType.Decorated3DEmotionArrowStyle2TextCompositeField:
			{
				string[] tips3 = cfg.tips.Split(';');
				string content5 = (tips3 != null && tips3.Length != 0) ? tips3[0] : string.Empty;
				TutorialModel.TutorialTextField textField11 = new TutorialModel.TutorialTextField(content5, cfg.vocal, position, anchors, pivot);
				TutorialModel.TutorialEmotionField emotionField4 = new TutorialModel.TutorialEmotionField(textField11, cfg.emotionIcon, cfg.emotionAlignment, cfg.moveDirection);
				RectTransform rectTransform2 = (_params != null && _params.Length != 0) ? (_params[0] as RectTransform) : null;
				Vector2 textPosition4 = (rectTransform2 != null) ? (rectTransform2.anchoredPosition + new Vector2(cfg.param[0], cfg.param[1])) : Vector2.zero;
				TutorialModel.Tutorial3DDecoratedEmotionCompositeField decorated3DEmotionCompositeField2 = new TutorialModel.Tutorial3DDecoratedEmotionCompositeField(emotionField4, cfg.effectPath, rectTransform2, true);
				string content6 = (tips3 != null && tips3.Length > 1) ? tips3[1] : string.Empty;
				Vector4 anchors4 = new Vector4(cfg.anchors[4], cfg.anchors[5], cfg.anchors[6], cfg.anchors[7]);
				Vector2 pivot4 = new Vector2(cfg.pivot[2], cfg.pivot[3]);
				TutorialModel.TutorialTextField textField12 = new TutorialModel.TutorialTextField(content6, cfg.vocal, textPosition4, anchors4, pivot4);
				TutorialModel.TutorialArrowedTextField arrowedTextField3 = new TutorialModel.TutorialArrowedTextField(textField12, cfg.arrowDirection / 10, cfg.arrowDirection % 10);
				UI3DDecoratedEmotionArrowTextCompositeFieldItem.Create(new TutorialModel.Tutorial3DDecoratedEmotionArrowTextCompositeField(decorated3DEmotionCompositeField2, arrowedTextField3, 1), RectTrans);
				break;
			}
			case TutorialItemType.MixedDecoratedEmotionTextCompositeField:
			{
				string[] tips4 = cfg.tips.Split(';');
				string content7 = (tips4 != null && tips4.Length != 0) ? tips4[0] : string.Empty;
				string[] effectPaths = cfg.effectPath.Split(';');
				string effectPath = (effectPaths != null && effectPaths.Length != 0) ? effectPaths[0] : string.Empty;
				TutorialModel.TutorialTextField textField13 = new TutorialModel.TutorialTextField(content7, cfg.vocal, position, anchors, pivot);
				TutorialModel.TutorialEmotionField emotionField5 = new TutorialModel.TutorialEmotionField(textField13, cfg.emotionIcon, cfg.emotionAlignment, cfg.moveDirection);
				Transform effectParent2 = (_params != null && _params.Length != 0) ? (_params[0] as Transform) : null;
				TutorialModel.Tutorial3DDecoratedEmotionCompositeField decorated3DEmotionCompositeField3 = new TutorialModel.Tutorial3DDecoratedEmotionCompositeField(emotionField5, effectPath, effectParent2, false);
				Vector3 screenPoint3 = (_params != null && _params.Length > 1) ? ((Vector3)_params[1]) : Vector3.zero;
				Vector4 decoratedAnchors3 = new Vector4(cfg.effectParam[0], cfg.effectParam[1], cfg.effectParam[2], cfg.effectParam[3]);
				Vector2 decoratedPivot3 = new Vector2(cfg.effectParam[4], cfg.effectParam[5]);
				Vector2 localPoint = ScreenPointToLocalPointInRectangle(RectTrans, screenPoint3);
				Vector2 decoratedPosition2 = localPoint + new Vector2(cfg.param[8], cfg.param[9]);
				string path = (effectPaths != null && effectPaths.Length > 1) ? effectPaths[1] : string.Empty;
				TutorialModel.Tutorial2DDecoratedField decorated2DField3 = new TutorialModel.Tutorial2DDecoratedField(path, decoratedPosition2, decoratedAnchors3, decoratedPivot3);
				Color backgroundColor3 = new Color((float)cfg.param[0] / 255f, (float)cfg.param[1] / 255f, (float)cfg.param[2] / 255f, (float)cfg.param[3] / 255f);
				Color fontColor3 = new Color((float)cfg.param[4] / 255f, (float)cfg.param[5] / 255f, (float)cfg.param[6] / 255f, (float)cfg.param[7] / 255f);
				string content8 = (tips4 != null && tips4.Length > 1) ? tips4[1] : string.Empty;
				Vector4 anchors5 = new Vector4(cfg.anchors[4], cfg.anchors[5], cfg.anchors[6], cfg.anchors[7]);
				Vector2 pivot5 = new Vector2(cfg.pivot[2], cfg.pivot[3]);
				Vector2 textPosition5 = localPoint + new Vector2(cfg.param[10], cfg.param[11]);
				TutorialModel.TutorialTextField textField14 = new TutorialModel.TutorialTextField(content8, cfg.vocal, textPosition5, anchors5, pivot5);
				TutorialModel.TutorialColoredTextField coloredTextField = new TutorialModel.TutorialColoredTextField(textField14, backgroundColor3, fontColor3);
				TutorialModel.Tutorial2DDecoratedTextField decorated2DTextField = new TutorialModel.Tutorial2DDecoratedTextField(coloredTextField, decorated2DField3);
				UIMixedDecoratedEmotionTextCompositeFieldItem.Create(new TutorialModel.TutorialMixedDecoratedEmotionTextCompositeField(decorated3DEmotionCompositeField3, decorated2DTextField), RectTrans);
				break;
			}
			}
		}

		private static Vector2 ScreenPointToLocalPointInRectangle(RectTransform rect, Vector3 screenPoint)
		{
			Vector2 localPoint = default(Vector2);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, screenPoint, PvpScene.Instance.UICamera, out localPoint);
			return localPoint;
		}

		private void OnViewWillDisappear()
		{
			UITools.DispatchMessage("UITutorialLayer.ViewWillDisappearEvent", 0.3f);
			Invoke("OnCloseLayer", 0.3f);
		}

		private void OnCloseLayer()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_Tutorial_Prefab), true);
		}

		public static Cfg_Tutorial_JsonData GetTutorialConfig(int id)
		{
			Cfg_Tutorial_JsonData value = null;
			if (id < 1)
			{
				return null;
			}
			Cfg_Tutorial_JsonReader cfg_Tutorial_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Tutorial_Json.json") as Cfg_Tutorial_JsonReader;
			if (cfg_Tutorial_JsonReader == null)
			{
				return null;
			}
			cfg_Tutorial_JsonReader.DataInFile.TryGetValue(id, out value);
			return value;
		}

		[EventMethod("BattleReconnectController.ReconnectEvent")]
		private void OnReconnectEvent(params object[] param)
		{
			OnCloseLayer();
		}

		[EventMethod("UITutorialLayer.PrepareViewDisappearEvent")]
		private void OnPrepareViewDisappearEvent(params object[] param)
		{
			if (param != null && param.Length != 0 && (bool)param[0])
			{
				OnViewWillDisappear();
			}
			else
			{
				OnCloseLayer();
			}
		}
	}
}
