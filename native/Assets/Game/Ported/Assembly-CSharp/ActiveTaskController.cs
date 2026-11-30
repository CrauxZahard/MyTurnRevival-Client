// Ported from the 2.1 arm64 build (ActiveTaskController incl. <>c, <>c__DisplayClass45_0/46_0/72_0/72_1/74_0).
// All methods ported (incl. .ctor message registration and .cctor PIDs). The SDK call in OnRsp2069 stays
// (SDKManager is a no-op in the revival).
using System;
using System.Collections.Generic;
using System.IO;
using Game;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Manager.RedMgr;
using Game.Model;
using Game.SDK;
using Game.UI.Logic;
using Game.UI.UIMgr;
using Google.Protobuf.Collections;
using Google.Protobuf.WellKnownTypes;
using Protocol;
using Tools;
using UnityEngine;

public class ActiveTaskController
{
	private PBNetMgr mPBNetMgr;

	public const string ProtRsp2061 = "Rsp2061";

	public static readonly int PID2061 = 2061;

	public const string ProtRsp2064 = "Rsp2064";

	public static readonly int PID2064 = 2064;

	public const string ProtRsp2065 = "Rsp2065";

	public static readonly int PID2065 = 2065;

	public const string ProtRsp2066 = "Rsp2066";

	public static readonly int PID2066 = 2066;

	public static readonly int PID2067 = 2067;

	public const string ProtRsp2068 = "Rsp2068";

	public static readonly int PID2068 = 2068;

	public const string ProtRsp2069 = "Rsp2069";

	public static readonly int PID2069 = 2069;

	public const string ProtRsp2070 = "Rsp2070";

	public static readonly int PID2070 = 2070;

	public const string ProtRsp2071 = "Rsp2071";

	public static readonly int PID2071 = 2071;

	public const string ProtRsp2072 = "Rsp2072";

	public static readonly int PID2072 = 2072;

	public const string ProtRsp2505 = "Rsp2505";

	public static readonly int PID2505 = 2505;

	public const string ProtRsp2506 = "Rsp2506";

	public static readonly int PID2506 = 2506;

	public const string ProtRsp2507 = "Rsp2507";

	public static readonly int PID2507 = 2507;

	public const string ProtRsp2508 = "Rsp2508";

	public static readonly int PID2508 = 2508;

	public static readonly int PID2509 = 2509;

	public static readonly int PID2073 = 2073;

	public static readonly int PID2510 = 2510;

	public const string ProtRsp2510 = "Rsp2510";

	public const string RedPointRefreshEvent = "ActiveTaskController.OnRedPointRefresh";

	public const string RefreshActiveTotalExp = "ActiveTaskController.OnRefreshTotalExp";

	public const string RefreshSignData = "ActiveTaskController.OnRefreshSignData";

	public const string RedPointSignEvent = "ActiveTaskController.OnRedPointSign";

	public const string RefreshActivity = "ActiveTaskController.RefreshActivity";

	public const string RefreshActivityAward = "AtiveTaskController.RefreshActivityAward";

	public const string RedPointNewTask = "ActiveTaskController.OnRedPointNewTask";

	public ActiveTaskController()
	{
		mPBNetMgr = Singleton<PBNetMgr>.Ref();
		mPBNetMgr.RegMessage(PID2061, OnRsp2061);
		mPBNetMgr.RegMessage(PID2064, OnRsp2064);
		mPBNetMgr.RegMessage(PID2065, OnRsp2065);
		mPBNetMgr.RegMessage(PID2066, OnRsp2066);
		mPBNetMgr.RegMessage(PID2067, OnRsp2067);
		mPBNetMgr.RegMessage(PID2068, OnRsp2068);
		mPBNetMgr.RegMessage(PID2069, OnRsp2069);
		mPBNetMgr.RegMessage(PID2070, OnRsp2070);
		mPBNetMgr.RegMessage(PID2071, OnRsp2071);
		mPBNetMgr.RegMessage(PID2072, OnRsp2072);
		mPBNetMgr.RegMessage(PID2505, OnRsp2505);
		mPBNetMgr.RegMessage(PID2506, OnRsp2506);
		mPBNetMgr.RegMessage(PID2507, OnRsp2507);
		mPBNetMgr.RegMessage(PID2508, OnRsp2508);
		mPBNetMgr.RegMessage(PID2510, OnRsp2510);
	}

	public void OnReq2061(Action<AddField> action = null)
	{
		request2061 request = new request2061();
		mPBNetMgr.SendMessage(PID2061, request, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
	}

	private bool OnRsp2061(AddField extMessage, Stream stream)
	{
		response2061 response = response2061.Parser.ParseFrom(stream);
		Singleton<ActiveTaskModel>.Ref().ParseActive(response.Active);
		Singleton<PlayerNameModel>.Ref().Clear();
		UITools.DispatchMessage("Rsp2061");
		UITools.DispatchMessage("ActiveTaskController.OnRedPointRefresh");
		UITools.DispatchMessage("MainUIController.RefreshWarOrderEvent");
		return true;
	}

	public void OnReq2062(Action<AddField> action = null)
	{
	}

	private bool OnRsp2062(AddField extMessage, Stream stream)
	{
		return true;
	}

	public void OnReq2064(int activeLv, int awardType, Action<AddField> action = null)
	{
		request2064 request = new request2064();
		request.ActiveLv = activeLv;
		request.AwardType = awardType;
		mPBNetMgr.SendMessage(PID2064, request, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
	}

	private bool OnRsp2064(AddField extMessage, Stream stream)
	{
		response2064 response = response2064.Parser.ParseFrom(stream);
		int activeLv = response.ActiveLv;
		int awardType = response.AwardType;
		int rewardType = response.RewardType;
		RepeatedField<CAwardMsg> awards = response.Awards;
		RepeatedField<ItemRecord> items = response.Items;
		switch (rewardType)
		{
		case 1:
			Singleton<ActiveTaskModel>.Ref().ParseActive(response.Active);
			UITools.DispatchMessage("ActiveTaskController.OnRedPointRefresh");
			if (awards != null && awards.Count > 0)
			{
				ShowActiveAward(awards, activeLv, awardType);
			}
			else
			{
				UITools.DispatchMessage("Rsp2064", activeLv, awardType);
			}
			break;
		case 2:
			if (items != null && items.Count >= 1)
			{
				AwardController.ShowSelectAwardLayer(0, items, null, delegate(int itemId)
				{
					if (itemId >= 1)
					{
						Singleton<ActiveTaskController>.Ref().OnReq2065(activeLv, awardType, itemId, Constant.EnumAnimType.Merge);
					}
				}, "", true, true);
			}
			break;
		case 3:
			if (items != null && items.Count >= 1)
			{
				AwardController.ShowSelectItemLayer(items, delegate(int itemId)
				{
					if (itemId >= 1)
					{
						Singleton<ActiveTaskController>.Ref().OnReq2065(activeLv, awardType, itemId);
					}
				}, "", true);
			}
			break;
		}
		return true;
	}

	public void ShowActiveAward(RepeatedField<CAwardMsg> awards, int awardLevel, int awardType)
	{
		CAwardMsg cAwardMsg = awards[0];
		if (cAwardMsg.RealAward.Bagitem != null && (cAwardMsg.RealAward.Bagitem.Itemid == 120600 || cAwardMsg.RealAward.Bagitem.Itemid == 120601 || cAwardMsg.RealAward.Bagitem.Itemid == 120607))
		{
			AwardController.RefreshAwardNotDispatchMessage(awards);
			Singleton<ResourceAnimController>.Ref().Play(cAwardMsg);
			UITools.DispatchMessage("Rsp2064", awardLevel, awardType);
			return;
		}
		Singleton<AwardController>.Ref().ShowCommonAward(awards, true, "", true, delegate
		{
			UITools.DispatchMessage("Rsp2064", awardLevel, awardType);
		});
		Singleton<RedPointController>.Ref().SetRedPointNodeData("Lobby.Shop");
	}

	public void OnReq2065(int activeLv, int awardType, int itemId = 0, Constant.EnumAnimType animType = Constant.EnumAnimType.None, Action<AddField> action = null)
	{
		request2065 request = new request2065();
		request.ActiveLv = activeLv;
		request.AwardType = awardType;
		request.SItemId = itemId;
		request.AnimType = (int)animType;
		mPBNetMgr.SendMessage(PID2065, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
	}

	private bool OnRsp2065(AddField extMessage, Stream stream)
	{
		response2065 response = response2065.Parser.ParseFrom(stream);
		Singleton<ActiveTaskModel>.Ref().ParseActive(response.Active);
		UITools.DispatchMessage("Rsp2065", response.ActiveLv, response.AwardType, response.ShowAwards, response.SecondAwards, response.Awards, response.ItemId);
		UITools.DispatchMessage("ActiveTaskController.OnRedPointRefresh");
		UITools.DispatchMessage("PlayerController.RefreshPlayerInfo");
		Singleton<RedPointController>.Ref().SetRedPointNodeData("Lobby.Shop");
		return true;
	}

	public void OnReq2066(Action<AddField> action = null)
	{
		request2066 request = new request2066();
		mPBNetMgr.SendMessage(PID2066, request, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
	}

	private bool OnRsp2066(AddField extMessage, Stream stream)
	{
		UITools.HideCommonLoadingIcon();
		response2066 response = response2066.Parser.ParseFrom(stream);
		Singleton<ActiveTaskModel>.Ref().ParseActive(response.Active);
		Singleton<AwardController>.Ref().ShowCommonAward(response.Awards, true, "", true, null);
		UITools.DispatchMessage("Rsp2066", response.Awards);
		UITools.DispatchMessage("ActiveTaskController.OnRedPointRefresh");
		UITools.DispatchMessage("PlayerController.RefreshPlayerInfo");
		UITools.DispatchMessage("MainUIController.RefreshWarOrderEvent");
		return true;
	}

	public void OnReq2067(Action<AddField> action = null)
	{
		mPBNetMgr.SendMessage(PID2067, new request2067(), action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
	}

	private bool OnRsp2067(AddField extMessage, Stream stream)
	{
		Singleton<ActiveTaskModel>.Ref().SetResetPromptState(true);
		return true;
	}

	public void OnReq2068(Action<AddField> action = null)
	{
		mPBNetMgr.SendMessage(PID2068, new request2068(), action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
	}

	private bool OnRsp2068(AddField extMessage, Stream stream)
	{
		response2068 response = response2068.Parser.ParseFrom(stream);
		Singleton<ActiveTaskModel>.Ref().ParseActiveTaskData(response.ActiveTasks);
		UITools.DispatchMessage("Rsp2068");
		return true;
	}

	public void OnReq2069(ActiveType activeType, int taskID, int sItemId, Action<AddField> action = null)
	{
		request2069 request = new request2069();
		request.ActiveType = (int)activeType;
		request.TaskId = taskID;
		request.SItemId = sItemId;
		mPBNetMgr.SendMessage(PID2069, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
	}

	private bool OnRsp2069(AddField extMessage, Stream stream)
	{
		response2069 response = response2069.Parser.ParseFrom(stream);
		Singleton<ActiveTaskModel>.Ref().RefreshActiveTaskData(response.TaskId, response.ActiveType);
		ShowAward(response.Awards, true);
		UITools.DispatchMessage("Rsp2069");
		// SDK: no-op in the revival (SDKManager.IsUsingSDK is false).
		SDKManager.AddSDKEvents("reportFinishTask", 0f, "");
		return true;
	}

	public void OnReq2070(Action<AddField> action = null)
	{
		mPBNetMgr.SendMessage(PID2070, new request2070(), action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
	}

	private bool OnRsp2070(AddField extMessage, Stream stream)
	{
		AwardModel awardModel = null;
		response2070 response = response2070.Parser.ParseFrom(stream);
		Singleton<ActiveTaskModel>.Ref().ParseActive(response.Active);
		AwardController.OnRefreshAward(response.ConsumeAwards, out awardModel);
		UITools.DispatchMessage("PlayerController.RefreshPlayerInfo");
		UITools.DispatchMessage("Rsp2070");
		UITools.DispatchMessage("MainUIController.RefreshWarOrderEvent");
		return true;
	}

	public void OnReq2071(Action<AddField> action = null)
	{
		mPBNetMgr.SendMessage(PID2071, new request2071(), action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
	}

	private bool OnRsp2071(AddField exMessage, Stream stream)
	{
		response2071 response = response2071.Parser.ParseFrom(stream);
		if (response.ShowAwards != null && response.ShowAwards.Count >= 1)
		{
			ShowMergeAndCommonAwardPreview(response.ShowAwards[0].ItemId, response.ShowAwards[0].ItemNum);
		}
		return true;
	}

	public void ShowMergeAndCommonAwardPreview(int itemID, int itemNum)
	{
		Cfg_Item_JsonData value = null;
		(Singleton<CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader).DataInFile.TryGetValue(itemID, out value);
		if (value.GetItemType() == ItemType.TargetedCard)
		{
			UISelectAwardLayer.ResItemNum = itemNum;
			RepeatedField<ItemRecord> targetedItems = Singleton<ItemModel>.Ref().GetTargetedItems(itemID, itemNum);
			if (targetedItems != null && targetedItems.Count >= 1)
			{
				AwardController.ShowSelectAwardLayer(itemID, targetedItems, null, delegate(int selectId)
				{
					if (selectId >= 1)
					{
						Singleton<ActiveTaskController>.Ref().OnReq2072(selectId, Constant.EnumAnimType.Merge);
					}
				}, "", true, true);
			}
		}
		else
		{
			Singleton<ActiveTaskController>.Ref().OnReq2072(itemID);
		}
	}

	public void OnReq2072(int selectItemId, Constant.EnumAnimType animType = Constant.EnumAnimType.None, Action<AddField> action = null)
	{
		request2072 request = new request2072();
		request.SelectItemId = selectItemId;
		request.AnimType = (int)animType;
		mPBNetMgr.SendMessage(PID2072, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
	}

	private bool OnRsp2072(AddField exMessage, Stream stream)
	{
		response2072 response = response2072.Parser.ParseFrom(stream);
		if (response.AnimType != 0)
		{
			Singleton<AwardController>.Ref().ShowMergeAward(response.ItemId, response.Awards, true, null);
		}
		else
		{
			ShowAward(response.Awards, false);
		}
		Singleton<ActiveTaskModel>.Ref().UpdateActiveExtraCheeseConvert(response.ExtraAwardNum);
		UITools.DispatchMessage("Rsp2072");
		return true;
	}

	public void OnReq2073(Action<AddField> action = null)
	{
		mPBNetMgr.SendMessage(PID2073, new request2073(), action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
	}

	// isSortOrderBattlePassLayer: when true, MainUIController.RefreshTaskEvent is also dispatched for a task-progress award.
	private void ShowAward(RepeatedField<CAwardMsg> awards, bool isSortOrderBattlePassLayer = false)
	{
		if (awards == null)
		{
			return;
		}
		if (awards.Count < 2)
		{
			CAwardMsg cAwardMsg = awards[0];
			if (cAwardMsg.RealAward.Bagitem != null && cAwardMsg.RealAward.Bagitem.Itemid == 120603)
			{
				AwardController.RefreshAwardNotDispatchMessage(awards);
				UITools.DispatchMessage("MainUIController.OnResetTaskProgressEvent");
				if (isSortOrderBattlePassLayer)
				{
					UITools.DispatchMessage("MainUIController.RefreshTaskEvent");
				}
				Singleton<ResourceAnimController>.Ref().Play(cAwardMsg);
				return;
			}
		}
		Singleton<AwardController>.Ref().ShowCommonAward(awards, true, "", true, null);
	}

	public void OnReq2505(int signId, int itemId = 0, Action<AddField> action = null)
	{
		request2505 request = new request2505();
		request.SignId = signId;
		request.ItemId = itemId;
		mPBNetMgr.SendMessage(PID2505, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
	}

	private bool OnRsp2505(AddField extMessage, Stream stream)
	{
		response2505 response = response2505.Parser.ParseFrom(stream);
		Singleton<ActivityModel>.Ref().RefreshSignActivity(response.SignData);
		if (response.Awards != null && response.Awards.Count >= 1)
		{
			Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(response.MagicItemId);
			if (config != null)
			{
				ItemType itemType = config.GetItemType();
				if (itemType == (ItemType)22)
				{
					AwardController.ShowSingleDrawCardLayer(response.ShowAwards, null, true, null);
					goto IL_RedPoint;
				}
				if (itemType == ItemType.TargetedCard)
				{
					Singleton<AwardController>.Ref().ShowMergeAward(response.MagicItemId, response.Awards, true, null);
					goto IL_RedPoint;
				}
			}
			ShowSignAward(response.Awards);
		}
		IL_RedPoint:
		Singleton<RedPointController>.Ref().SetRedPointLeafNodeData("Lobby.Active");
		UITools.DispatchMessage("ActiveTaskController.OnRedPointSign");
		UITools.DispatchMessage("ActiveTaskController.OnRefreshSignData");
		return true;
	}

	private void ShowSignAward(RepeatedField<CAwardMsg> awards)
	{
		if (awards == null || awards.Count < 1)
		{
			return;
		}
		if (awards.Count < 2)
		{
			CAwardMsg cAwardMsg = awards[0];
			if (cAwardMsg.RealAward.Bagitem != null && !Singleton<ActiveTaskModel>.Ref().IsOptionalItemReward && (cAwardMsg.RealAward.Bagitem.Itemid == 120600 || cAwardMsg.RealAward.Bagitem.Itemid == 120601 || cAwardMsg.RealAward.Bagitem.Itemid == 120607))
			{
				AwardController.RefreshAwardNotDispatchMessage(awards);
				Singleton<ResourceAnimController>.Ref().Play(cAwardMsg);
				return;
			}
		}
		Singleton<AwardController>.Ref().ShowCommonAward(awards, true, "", true, null);
	}

	public void OnReq2506(Action<AddField> action = null)
	{
		Debug.LogWarning("OnReq2506");
		mPBNetMgr.SendMessage(PID2506, new request2506(), action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
	}

	private bool OnRsp2506(AddField extMessage, Stream stream)
	{
		Debug.LogWarning("OnRsp2506");
		UITools.HideCommonLoadingIcon();
		Singleton<ActivityModel>.Ref().ClearActivityList();
		response2506 response = response2506.Parser.ParseFrom(stream);
		foreach (KeyValuePair<int, Any> activity in response.Activitys)
		{
			if (activity.Value.Is(MagicLimbec.Descriptor))
			{
				MagicLimbec magicLimbec = activity.Value.Unpack<MagicLimbec>();
				Singleton<PlayerModel>.Ref().AccountInfo.subExpires = magicLimbec.SubExpires;
				Singleton<ActivityModel>.Ref().ParseActivityMagiclimbec(activity.Key, magicLimbec);
			}
			else if (activity.Value.Is(CommonActivity.Descriptor))
			{
				CommonActivity commonAct = activity.Value.Unpack<CommonActivity>();
				Singleton<ActivityModel>.Ref().ParseCommonActivity(activity.Key, commonAct);
			}
			else if (activity.Value.Is(Protocol.SignStats.Descriptor))
			{
				Protocol.SignStats signStats = activity.Value.Unpack<Protocol.SignStats>();
				Singleton<ActivityModel>.Ref().ParseSignActivity(activity.Key, signStats);
			}
		}
		Singleton<ActivityModel>.Ref().SetInitActivity();
		Singleton<ActivityModel>.Ref().InitActiviyConfig();
		Singleton<RedPointController>.Ref().SetRedPointLeafNodeData("Lobby.Active");
		UITools.DispatchMessage("ActiveTaskController.RefreshActivity");
		return true;
	}

	public void OnReq2507(int activityId, int taskId, int selectId = 0, Action<AddField> action = null)
	{
		request2507 request = new request2507();
		request.ActivityId = activityId;
		request.TaskId = taskId;
		request.SelectId = selectId;
		mPBNetMgr.SendMessage(PID2507, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
	}

	private bool OnRsp2507(AddField extMessage, Stream stream)
	{
		response2507 response = response2507.Parser.ParseFrom(stream);
		int activityTaskAwardId = Singleton<ActivityModel>.Ref().GetActivityTaskAwardId(response.ActivityId, response.TaskId);
		RepeatedField<AwardResult> awardsResult = response.AwardsResult.AwardsResult;
		_ = response.AwardsResult.AwardsResult2; // read and unused in the original
		RepeatedField<CAwardMsg> awards = response.AwardsResult.Awards;
		int magicAwardId = 0;
		int magicItemId;
		int itemId;
		if (response.AwardsResult.MagicItemShow != null)
		{
			magicItemId = response.AwardsResult.MagicItemShow.MagicItemId;
			magicAwardId = response.AwardsResult.MagicItemShow.MagicAwardId;
			Cfg_Award_JsonData config = Cfg_Award_JsonReader.GetConfig(activityTaskAwardId);
			itemId = (magicItemId > 0) ? magicItemId : ((config != null) ? config.itemId1 : 0);
		}
		else
		{
			Cfg_Award_JsonData config2 = Cfg_Award_JsonReader.GetConfig(activityTaskAwardId);
			magicItemId = 0;
			itemId = (config2 != null) ? config2.itemId1 : 0;
		}
		Cfg_Item_JsonData config3 = Cfg_Item_JsonReader.GetConfig(itemId);
		ItemType itemType = (config3 != null) ? config3.GetItemType() : ItemType.None;
		if (config3 != null && itemType == (ItemType)22)
		{
			AwardController.ShowSingleDrawCardLayer(awardsResult, null, true, null);
		}
		else if (config3 != null && itemType == ItemType.TargetedCard)
		{
			RepeatedField<CAwardMsg> filtered = null;
			if (awards.Count >= 2)
			{
				filtered = new RepeatedField<CAwardMsg>();
				awards.ForEach(delegate(CAwardMsg award)
				{
					if (award.OriginAward.Bagitem.Itemid == magicAwardId)
					{
						filtered.Add(award);
					}
				});
			}
			Singleton<AwardController>.Ref().ShowMergeAward(magicItemId, filtered ?? awards, false, delegate
			{
				Singleton<AwardController>.Ref().ShowCommonAward(awards, true, "", true, null);
			});
		}
		else
		{
			Singleton<AwardController>.Ref().ShowCommonAward(awards, true, "", true, null);
		}
		Singleton<ActivityModel>.Ref().ParseActivityAwardState(response.ActivityId, response.TaskId);
		Singleton<RedPointController>.Ref().SetRedPointLeafNodeData("Lobby.Active");
		UITools.DispatchMessage("AtiveTaskController.RefreshActivityAward", response.ActivityId);
		return true;
	}

	public void OnReq2508(int activityId, int taskId, Action<AddField> action = null)
	{
		request2508 request = new request2508();
		request.ActivityId = activityId;
		request.TaskId = taskId;
		mPBNetMgr.SendMessage(PID2508, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
	}

	private bool OnRsp2508(AddField extMessage, Stream stream)
	{
		response2508 response = response2508.Parser.ParseFrom(stream);
		if (response.AwardsShow == null)
		{
			return true;
		}
		switch (response.AwardsShow.AwardType)
		{
		case 2:
			AwardController.ShowSelectItemLayer(response.AwardsShow.Items, delegate(int selectId)
			{
				Singleton<ActiveTaskController>.Ref().OnReq2507(response.ActivityId, response.TaskId, selectId);
			}, "", true);
			break;
		case 1:
		{
			int itemId = response.AwardsShow.Items[0].ItemId;
			int itemNum = response.AwardsShow.Items[0].ItemNum;
			ItemType itemType = ItemType.Normal;
			foreach (ItemRecord item in response.AwardsShow.Items)
			{
				Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(item.ItemId);
				if (config != null && config.GetItemType() == ItemType.TargetedCard)
				{
					itemId = item.ItemId;
					itemNum = item.ItemNum;
					itemType = ItemType.TargetedCard;
					break;
				}
			}
			if (itemType == ItemType.TargetedCard)
			{
				UISelectAwardLayer.ResItemNum = itemNum;
				RepeatedField<ItemRecord> targetedItems = Singleton<ItemModel>.Ref().GetTargetedItems(itemId, UISelectAwardLayer.ResItemNum);
				if (targetedItems != null && targetedItems.Count >= 1)
				{
					AwardController.ShowSelectAwardLayer(itemId, targetedItems, null, delegate(int selectId)
					{
						if (selectId >= 1)
						{
							Singleton<ActiveTaskController>.Ref().OnReq2507(response.ActivityId, response.TaskId, selectId);
						}
					}, "", true, true);
				}
			}
			else
			{
				Singleton<ActiveTaskController>.Ref().OnReq2507(response.ActivityId, response.TaskId, itemId);
			}
			break;
		}
		}
		return true;
	}

	public void OnReq2509(int activityId, int taskId, Action<AddField> action = null)
	{
		Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.ActivityBattle);
		request2509 request = new request2509();
		request.ActivityId = activityId;
		request.TaskId = taskId;
		mPBNetMgr.SendMessage(PID2509, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
	}

	public void OnReq2510(Action<AddField> action = null)
	{
		Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.ActivityBattle);
		mPBNetMgr.SendMessage(PID2510, new request2510(), action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
	}

	private bool OnRsp2510(AddField extMessage, Stream stream)
	{
		response2510 response = response2510.Parser.ParseFrom(stream);
		Singleton<PlayerModel>.Ref().AccountInfo.comebackAwardTime = 0;
		ShowAward(response.Awards, false);
		UITools.DispatchMessage("Rsp2510");
		Singleton<ActiveTaskController>.Ref().CloseBackRewardLayer();
		return true;
	}

	public void ShowMainUITaskUI(ActiveTaskItem taskItem)
	{
		List<ActiveTaskModel.WarOrderTask> value = null;
		if (Singleton<ActiveTaskModel>.Ref().curActiveTask == null)
		{
			return;
		}
		Singleton<ActiveTaskModel>.Ref().curActiveTask.warOrderTaskDic.TryGetValue(1, out value);
		if (value == null)
		{
			return;
		}
		foreach (ActiveTaskModel.WarOrderTask item in value)
		{
			// PORT?: the original loop only stops at the first task whose serverState == CanReceived (0) and does
			// nothing else (whatever used taskItem/the task was compiled away).
			if (item.serverState == ActiveTaskModel.AwardState.CanReceived)
			{
				break;
			}
		}
	}

	public void ShowBattlePassBuyToast()
	{
		Intent intent = new Intent(LayerType.WarOrderLayer);
		intent.SetAction(Intent.ACTION_TOUCH_BLOCK | Intent.ACTION_BG_NONE | Intent.ACTION_MASK_ALL);
		Bundle bundle = new Bundle().PutBool("CallBuyBattlePass", true);
		intent.PutExtras(bundle);
		LayerManager.ShowLayer(intent);
	}

	public void ShowActiveLayer(int tabSelect = 0, Action callback = null)
	{
		Intent intent = new Intent(LayerType.MainActiveLayer);
		intent.SetAction(Intent.ACTION_TOUCH_BLOCK | Intent.ACTION_BG_NONE | Intent.ACTION_MASK_ALL);
		Bundle bundle = new Bundle();
		bundle.PutObject("cancel", callback);
		bundle.PutInt("tabSelect", tabSelect);
		intent.PutExtras(bundle);
		LayerManager.ShowLayer(intent);
	}

	public void ShowTaskLayer()
	{
		Intent intent = new Intent(LayerType.TaskLayer);
		intent.SetAction(Intent.ACTION_TOUCH_CLOSE | Intent.ACTION_BG_GRAY | Intent.ACTION_ANIM_SCALE);
		LayerManager.ShowLayer(intent);
	}

	public void ShowBackRewardLayer(Action callback = null)
	{
		Intent intent = new Intent(LayerType.BackAwardLayer);
		intent.SetAction(Intent.ACTION_TOUCH_CLOSE | Intent.ACTION_BG_GRAY | Intent.ACTION_ANIM_SCALE);
		Bundle bundle = new Bundle();
		bundle.PutObject("callback", callback);
		intent.PutExtras(bundle);
		LayerManager.ShowLayer(intent);
	}

	public void CloseBackRewardLayer()
	{
		LayerManager.CloseLayerJustName(new Intent(LayerType.BackAwardLayer));
	}
}
