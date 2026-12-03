// Ported from the 2.1 arm64 build (Game.UI.Logic.UITutorialLevelPreludeTaskLayer). All methods ported, incl. the .ctor
// (_initCornerPos) and <PlayAnim>d__19. Float literals read from the .so (effect move 0.05, wait 0.3).
// Revival: none needed.
using Tools;
using System.Collections;
using DG.Tweening;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.Model.PVP;
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UITutorialLevelPreludeTaskLayer : BaseDialogLayer
	{
		public GameObject FirstLevelObj;

		public Text FirstLevelTitleTxt;

		public Image FirstLevelCurTaskImg;

		public GameObject OtherLevelObj;

		public Text TitleTxt;

		public Image CurTaskImg;

		public Transform CornerTrans;

		public GridLayoutGroup GridLayout;

		public GameObject CompleteEffect;

		public UITutorialLevelPreludeTaskItem[] TaskItems;

		private const int FIRST_LEVEL_TASK_ID = 1;

		private const float DELAY_TIME = 1f;

		private const float TASK_MOVE_ANIM_TIME = 0.05f;

		private const float TASK_COMPLETE_EFFECT_TIME = 0.25f;

		private Vector3 _initCornerPos = Vector3.zero;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			InitUI();
		}

		public override void OnRegisterEvent()
		{
			UITools.ReceiveMessage("BattleReconnectController.ReconnectEvent", OnReconnectEvent);
		}

		private void InitUI()
		{
			Cfg_NewerLevel_JsonData value = null;
			Cfg_NewerLevel_JsonData value2 = null;
			SetEffectLayer();
			TutorialModel.TutorialLevel tutorialLevel = Singleton<TutorialModel>.Ref().CurTutorialLevel();
			FirstLevelObj.SetActive(tutorialLevel < TutorialModel.TutorialLevel.Level2);
			OtherLevelObj.SetActive(tutorialLevel > TutorialModel.TutorialLevel.Level1);
			Cfg_NewerLevel_JsonReader cfg_NewerLevel_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_NewerLevel_Json.json") as Cfg_NewerLevel_JsonReader;
			cfg_NewerLevel_JsonReader.DataInFile.TryGetValue((int)tutorialLevel, out value);
			string text = (value != null) ? value.name : string.Empty;
			Sprite sprite = (value != null) ? AssetBundleManager.Instance.LoadAsset<Sprite>(value.levelPicPath) : null;
			int prevTutorialLevel = (int)(tutorialLevel - 1);
			if (prevTutorialLevel <= 0)
			{
				FirstLevelTitleTxt.text = text;
				FirstLevelCurTaskImg.sprite = sprite;
				FirstLevelCurTaskImg.SetNativeSize();
				return;
			}
			TitleTxt.text = text;
			CurTaskImg.sprite = sprite;
			CurTaskImg.SetNativeSize();
			for (int i = 0; i < TaskItems.Length; i++)
			{
				UITutorialLevelPreludeTaskItem taskItem = TaskItems[i];
				cfg_NewerLevel_JsonReader.DataInFile.TryGetValue(taskItem.TaskID, out value2);
				string imagePath = (value2 != null) ? value2.levelIconPath : string.Empty;
				taskItem.Init(imagePath, OnStartFight);
				if (taskItem.TaskID != (int)tutorialLevel)
				{
					taskItem.InactivateTask(taskItem.TaskID < (int)tutorialLevel, taskItem.TaskID < prevTutorialLevel);
				}
			}
			_initCornerPos = CornerTrans.localPosition;
			StartCoroutine("PlayAnim");
		}

		private void SetEffectLayer()
		{
			if (CompleteEffect != null)
			{
				int sortingOrder = base.transform.GetComponent<Canvas>().sortingOrder;
				SpriteRenderer[] componentsInChildren = CompleteEffect.GetComponentsInChildren<SpriteRenderer>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].sortingOrder = sortingOrder + 1;
				}
			}
		}

		private IEnumerator PlayAnim()
		{
			int curTutorialLevel = (int)Singleton<TutorialModel>.Ref().CurTutorialLevel();
			_initCornerPos.x += (GridLayout.cellSize.x + GridLayout.spacing.x) * (float)(curTutorialLevel - 2);
			CornerTrans.localPosition = _initCornerPos;
			yield return new WaitForSeconds(1f);
			UITutorialLevelPreludeTaskItem completedItem = TaskItems[curTutorialLevel - 2];
			RectTransform effectRectTrans = CompleteEffect.GetComponent<RectTransform>();
			Vector3 localPosition = completedItem.transform.localPosition;
			CompleteEffect.transform.localPosition = new Vector3(localPosition.x - effectRectTrans.rect.width, localPosition.y - effectRectTrans.rect.height, 0f);
			CompleteEffect.SetActive(true);
			CompleteEffect.transform.DOLocalMove(localPosition, 0.05f);
			yield return new WaitForSeconds(0.3f);
			_initCornerPos.x += GridLayout.cellSize.x + GridLayout.spacing.x;
			CornerTrans.localPosition = _initCornerPos;
			UITutorialLevelPreludeTaskItem curItem = TaskItems[curTutorialLevel - 1];
			if (curItem != null)
			{
				curItem.ActivateCurTask();
			}
		}

		public void OnStartFight()
		{
			UITools.DispatchMessage(CardEvent.CardPowerFull);
			LayerManager.CloseLayerByName(new Intent(LayerType.UI_TutorialLevel_Prelude_Task_Prefab));
			Singleton<TutorialController>.Ref().OnStartFight();
		}

		private void OnReconnectEvent(params object[] param)
		{
			OnCloseLayer();
		}

		private void OnCloseLayer()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_TutorialLevel_Prelude_Task_Prefab), true);
		}
	}
}
