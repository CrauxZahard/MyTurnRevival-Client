// Ported from the 2.1 arm64 build (Game.UI.Logic.UIStoryLayer). All methods ported, incl. the .ctor (_bgMusic = "")
// and the [Header] strings read from the .so. Revival: none needed (FmodComponent's BGM calls stay; FMOD is a no-op there).
using Tools;
using System;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIStoryLayer : BaseDialogLayer
	{
		public const string StoryModelKey = "StoryModel";

		public const string CallbackKey = "Callback";

		public const string OptionViewAppearedEvent = "UIStoryLayer.OptionViewAppearedEvent";

		public const string OptionClickedEvent = "UIStoryLayer.OptionClickedEvent";

		public const string ViewWillDismiss = "UIStoryLayer.ViewWillDismiss";

		public Image Background;

		[Header("立绘")]
		public UIStoryPortraitItem Left;

		public UIStoryPortraitItem Middle;

		public UIStoryPortraitItem Right;

		[Header("对话")]
		public Canvas UIStoryNodeCanvas;

		public GameObject DialogObj;

		public UIStoryDialogItem DialogItem;

		public GameObject JumpButton;

		[Header("选项")]
		public UIStoryOptionItem Option1;

		public UIStoryOptionItem Option2;

		public UIStoryOptionItem Option3;

		public RectTransform OptionLayout;

		private StoryModel _storyMode;

		private StoryModel.StoryNode _curNode;

		private Action _callback;

		private string _bgMusic = string.Empty;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_storyMode = extras.GetObject<StoryModel>("StoryModel");
				_callback = extras.GetObject<Action>("Callback");
				_curNode = _storyMode.First();
			}
			InitUI();
		}

		public override void OnExit()
		{
			base.OnExit();
			AudioMgr.FadeVocal(true);
			if (_callback != null)
			{
				_callback();
			}
		}

		private void InitUI()
		{
			if (_curNode != null)
			{
				int sortingOrder = _uiRootCanvas.sortingOrder;
				Left.Init(sortingOrder + 1);
				Middle.Init(sortingOrder + 1);
				Right.Init(sortingOrder + 1);
				UIStoryNodeCanvas.sortingOrder = sortingOrder + 2;
				DialogItem.OnClickedEvent = OnDialogClicked;
				Option1.OnClickedEvent = OnOptionClicked;
				Option2.OnClickedEvent = OnOptionClicked;
				Option3.OnClickedEvent = OnOptionClicked;
				RefreshUI();
			}
		}

		private void RefreshUI()
		{
			AudioMgr.FadeVocal(true);
			if (_curNode == null)
			{
				return;
			}
			Left.node = _curNode.left;
			Middle.node = _curNode.middle;
			Right.node = _curNode.right;
			DialogObj.SetActive(_curNode.type == StoryNodeType.Dialog);
			OptionLayout.gameObject.SetActive(_curNode.type == StoryNodeType.Options);
			JumpButton.SetActive(false);
			switch (_curNode.type)
			{
			case StoryNodeType.Options:
			{
				StoryModel.StoryOptionsNode optionsNode = _curNode.node as StoryModel.StoryOptionsNode;
				if (optionsNode != null)
				{
					Option1.node = optionsNode.IndexOf(0);
					Option2.node = optionsNode.IndexOf(1);
					Option3.node = optionsNode.IndexOf(2);
					UITools.DispatchMessage("UIStoryLayer.OptionViewAppearedEvent");
				}
				break;
			}
			case StoryNodeType.Dialog:
				DialogItem.node = _curNode.node as StoryModel.StoryDialogNode;
				JumpButton.SetActive(_storyMode.CanJump(_curNode));
				break;
			}
			if (!_bgMusic.Equals(_curNode.bgMusic))
			{
				_bgMusic = _curNode.bgMusic;
				FmodComponent.Instance.StopBGM();
				FmodComponent.Instance.PlayBGM(_curNode.bgMusic);
			}
			LoadBackground(_curNode.cgPath);
		}

		private void LoadBackground(string bgPath)
		{
			Background.gameObject.SetActive(!string.IsNullOrEmpty(bgPath));
			Background.sprite = UITools.LoadObject<Sprite>(bgPath);
		}

		private void OnClose()
		{
			OnCloseLayer();
			UITools.DispatchMessage("UIStoryLayer.ViewWillDismiss");
		}

		private void OnCloseLayer()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_Common_Story_Prefab), true);
		}

		public void OnDialogClicked(StoryModel.StoryDialogNode dialogNode)
		{
			if (_curNode == null)
			{
				return;
			}
			if (string.IsNullOrEmpty(_curNode.funcName))
			{
				StoryModel.StoryNode nextNode = _storyMode.Next(_curNode);
				if (nextNode != null)
				{
					_curNode = nextNode;
					RefreshUI();
				}
				else
				{
					OnClose();
				}
			}
			else
			{
				Singleton<StoryController>.Ref().ExcuteTriggeredEvent(_curNode.funcName, _curNode.parameters, _curNode.nextID);
			}
		}

		public void OnOptionClicked(StoryModel.StoryOptionNode storyOption)
		{
			UITools.DispatchMessage("UIStoryLayer.OptionClickedEvent");
			if (storyOption == null)
			{
				return;
			}
			if (string.IsNullOrEmpty(storyOption.funcName))
			{
				StoryModel.StoryNode nextNode = _storyMode.Next(storyOption);
				if (nextNode != null)
				{
					_curNode = nextNode;
					RefreshUI();
				}
				else
				{
					OnClose();
				}
			}
			else
			{
				Singleton<StoryController>.Ref().ExcuteTriggeredEvent(storyOption.funcName, storyOption.parameters, storyOption.nextID);
			}
		}

		public void OnJumpClicked()
		{
			StoryModel.StoryNode nextNode = null;
			if (_storyMode.Jump(_curNode, out nextNode))
			{
				if (nextNode != null)
				{
					_curNode = nextNode;
					RefreshUI();
				}
				else
				{
					OnClose();
				}
			}
		}

		[EventMethod("StoryController.TriggerNextEvent")]
		private void OnTriggerNextEvent(params object[] param)
		{
			if (param != null && param.Length != 0)
			{
				int id = (int)param[0];
				if (id >= 1)
				{
					_curNode = _storyMode.Find(id);
					RefreshUI();
				}
			}
		}

		[EventMethod("BattleReconnectController.ReconnectEvent")]
		private void OnReconnectEvent(params object[] param)
		{
		}
	}
}
