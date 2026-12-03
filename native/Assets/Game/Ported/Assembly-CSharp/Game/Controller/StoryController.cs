// Ported from the 2.1 arm64 build (Game.Controller.StoryController incl. <>c__DisplayClass9_0). All methods ported.
// Revival: none.
using System;
using System.Reflection;
using Game.Model;
using Game.UI.UIMgr;
using Tools;

namespace Game.Controller
{
	public class StoryController
	{
		public enum StoryType
		{
			ChangeName = 1
		}

		public const string TriggerNextEvent = "StoryController.TriggerNextEvent";

		private StoryModel _storyModel;

		public StoryController()
		{
			_storyModel = Singleton<StoryModel>.Ref();
		}

		public bool Trigger(StoryType storyType, Action callback = null)
		{
			if (Singleton<StoryModel>.Ref().Init((int)storyType))
			{
				ShowStoryLayer(_storyModel, callback);
				return true;
			}
			if (callback != null)
			{
				callback();
			}
			return false;
		}

		public void Trigger(int storyNodeId)
		{
			UITools.DispatchMessage(TriggerNextEvent, new object[] { storyNodeId });
		}

		public void ExcuteTriggeredEvent(string funcName, string[] parameters, int nextNodeId = 0)
		{
			if (string.IsNullOrEmpty(funcName))
			{
				return;
			}
			// 0x24 = BindingFlags.Instance | BindingFlags.NonPublic
			// PORT?: the type handle's GOT slot is unannotated in the disassembly; typeof(StoryController) assumed (its handlers are private instance methods of this class)
			MethodInfo method = typeof(StoryController).GetMethod(funcName, BindingFlags.Instance | BindingFlags.NonPublic);
			if (method == null)
			{
				return;
			}
			if (nextNodeId >= 1)
			{
				string[] args = new string[parameters != null ? parameters.Length + 1 : 1];
				args[0] = nextNodeId.ToString();
				if (parameters != null)
				{
					for (int i = 0; i < parameters.Length; i++)
					{
						args[i + 1] = parameters[i];
					}
				}
				parameters = args;
			}
			method.Invoke(this, parameters);
		}

		public static void ShowStoryLayer(StoryModel storyModel, Action callback)
		{
			Intent intent = new Intent(LayerType.UI_Common_Story_Prefab);
			intent.SetAction(Intent.ACTION_TOUCH_BLOCK | Intent.ACTION_BG_NONE | Intent.ACTION_ANIM_NONE);
			Bundle bundle = new Bundle();
			bundle.PutObject("StoryModel", storyModel);
			bundle.PutObject("Callback", callback);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public static void CloseStoryLayer()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_Common_Story_Prefab), true);
		}

		private void OnForcePlayerChangeNickName(string node)
		{
			int nodeId = ParseNodeId(node);
			TutorialController.ShowChangeNameLayer(delegate
			{
				Trigger(nodeId);
			});
			TutorialController.LogByStep(10604);
		}

		private static int ParseNodeId(string node)
		{
			int result = 0;
			if (string.IsNullOrEmpty(node))
			{
				return -1;
			}
			int.TryParse(node, out result);
			return result;
		}
	}
}
