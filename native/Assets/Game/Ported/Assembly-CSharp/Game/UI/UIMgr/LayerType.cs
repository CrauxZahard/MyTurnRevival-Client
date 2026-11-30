// Ported: all (ctor, ToString, .cctor layer table). Nothing left PORT?.
using Game.Manager;

namespace Game.UI.UIMgr
{
	public class LayerType
	{
		private const string Prefix = "Assets/";

		private const string Suffix = ".prefab";

		public static readonly LayerType CommonWeakNetError;

		public static readonly LayerType CommonLoadingIcon;

		public static readonly LayerType UpgraerResLayer;

		public static readonly LayerType LoginLayer;

		public static readonly LayerType MaintainDialogLayer;

		public static readonly LayerType BaseMainLayer;

		public static readonly LayerType PrivacyPolicyDialogLayer;

		public static readonly LayerType AlertDialogLayer;

		public static readonly LayerType ConfirmDialogLayer;

		public static readonly LayerType EmptyDialogLayer;

		public static readonly LayerType ChooseCardDialogLayer;

		public static readonly LayerType InitCardDialogLayer;

		public static readonly LayerType NpcTips;

		public static readonly LayerType EquipTips;

		public static readonly LayerType ReconnectBattleDialogLayer;

		public static readonly LayerType HardBattleDialogLayer;

		public static readonly LayerType FightLogLayer;

		public static readonly LayerType UIBattleMainLayer;

		public static readonly LayerType UIBattleStatusHelpLayer;

		public static readonly LayerType UIBattleCardHistoryLayer;

		public static readonly LayerType UIBattleCardLibraryLayer;

		public static readonly LayerType UIBattleRoleInfoTips;

		public static readonly LayerType UIBattleSuperSkillDialogLayer;

		public static readonly LayerType UIBattleDirectivitySkillDialogLayer;

		public static readonly LayerType UIBattleWatcherListLayer;

		public const string UIBattleTrialModeView = "UI_Battle_TrialMode_View";

		public static readonly LayerType UIBattleTrialModeCustomItems;

		public static readonly LayerType UIBattleResultInfoLayer;

		public static readonly LayerType UIBattleResultRankLayer;

		public static readonly LayerType BattleLayer;

		public static readonly LayerType CardPlayLayer;

		public static readonly LayerType SelectCardLayer;

		public static readonly LayerType SuperSkillCardLayer;

		public static readonly LayerType PvpSuperSkillCardLayer;

		public static readonly LayerType Ux_Battle_ResultLayer_Prefab;

		public static readonly LayerType Ux_Pvp_MainLayer_Prefab;

		public static readonly LayerType Ux_PVP_Match_Prefab;

		public static readonly LayerType Ux_PVP_RankingList_Prefab;

		public static readonly LayerType Ux_PVE_MainLayer_Prefab;

		public static readonly LayerType Ux_PVE_GameLevelInfoDialog_Prefab;

		public static readonly LayerType Ux_PVE_GameLevelWinDialog_Prefab;

		public static readonly LayerType Ux_PVE_GameLevelLoseDialog_Prefab;

		public static readonly LayerType UI_Lobby_Main_Prefab;

		public static readonly LayerType UI_WatchVideo_Layer;

		public static readonly LayerType DrawCardLayer;

		public static readonly LayerType DrawCardRecordsLayer;

		public static readonly LayerType WarOrderLayer;

		public static readonly LayerType CardLayer;

		public static readonly LayerType FriendMainLayer;

		public static readonly LayerType MomentsLayer;

		public static readonly LayerType CircleLayer;

		public static readonly LayerType FriendsLayer;

		public static readonly LayerType StarReward;

		public static readonly LayerType UI_MainLobbyType_Dialog_Prefab;

		public static readonly LayerType ShopLayer;

		public static readonly LayerType RankingLayer;

		public static readonly LayerType TeamLineupChooseDialog;

		public static readonly LayerType ProfileMainLayer;

		public static readonly LayerType ScoreInMarketLayer;

		public static readonly LayerType MainActiveLayer;

		public static readonly LayerType TaskLayer;

		public static readonly LayerType BackAwardLayer;

		public const string LobbyMainBatterPassLayer = "UI_MainUI_BattlePass_Prefab";

		public const string LobbyMainStarRewardLayer = "UI_MianUI_StarReward_Prefab";

		public const string LobbyMainAchieveTaskLayer = "UI_MianUI_AchieveTask_Prefab";

		public const string ProfileRecentRecord = "UI_Profile_RecentRecordPanel_Prefab";

		public const string ProfileInfoLayer = "UI_Profile_InfoPanel_Prefab";

		public const string ProfileCardRecordLayer = "UI_Profile_CardRecordPanel_Prefab";

		public const string ProfileCareerDataLayer = "UI_Profile_DataPanel_Prefab";

		public const string ProfileBattleRecord = "UI_Profile_BattleRecordPanel_Prefab";

		public const string SignLayer = "UIActive_Sign_Prefab";

		public const string SignLayer2 = "UIActive_Sign2_Prefab";

		public const string Magiclimbec = "UIActive_MagicLimbec_Prefab";

		public const string CommonActiviy = "UIActive_Common_Prefab";

		public const string BattlePassLayer = "UI_Lobby_BattlePass_Prefab";

		public const string ArenaLayer = "UI_Lobby_Peak_Prefab";

		public const string PeakLayer = "UI_Lobby_Peak_Prefab";

		public const string AchieveLayer = "UI_Lobby_Achieve_Prefab";

		public const string UI_Lobby_VicOrDef_ViewLayer = "UI_Lobby_VicOrDef_View";

		public const string MatchLevelLayer = "MatchLevelInfo";

		public const string TimeLineupLayer = "UI_Lobby_TeamLineup";

		public static readonly LayerType UI_Lobby_Career_Prefab;

		public static readonly LayerType Ux_Main_ChooseCardLayer_Prefab;

		public static readonly LayerType Ux_Main_ResourceTipLayer_Prefab;

		public static readonly LayerType Ux_Team_HeroDetailLayer_Prefab;

		public static readonly LayerType Ux_Team_EquipDetailLayer_Prefab;

		public static readonly LayerType Ux_Team_ItemDetailLayer_Prefab;

		public static readonly LayerType Ux_Team_AtkDetailLayer_Prefab;

		public static readonly LayerType Ux_Team_AttribDetailLayer_Prefab;

		public static readonly LayerType Ux_Team_PlayerUpAlterLayer_Prefab;

		public static readonly LayerType Ux_Main_SelectHeroLayer_Prefab;

		public static readonly LayerType Ux_Main_HeroDetailLayer_Prefab;

		public static readonly LayerType Ux_Main_HeroIllustrationsLayer_Prefab;

		public static readonly LayerType Ux_Main_NoticeLayer_Prefab;

		public static readonly LayerType Ux_Main_QuestionnaireLayer_Prefab;

		public static readonly LayerType UI_ShopCardLayer;

		public static readonly LayerType Ux_MailLayer_Prefab;

		public static readonly LayerType FriendSendFightDialogLayer;

		public static readonly LayerType FriendReceiveFightDialogLayer;

		public static readonly LayerType FriendLineupDialogLayer;

		public static readonly LayerType FriendLineupWaitDialogLayer;

		public static readonly LayerType FriendGroupPostMomentLayer;

		public static readonly LayerType FriendGroupPostFightMomentLayer;

		public static readonly LayerType FriendGroupReplyMomentLayer;

		public static readonly LayerType FriendGroupCardExchangeChooseRarityLayer;

		public static readonly LayerType FriendGroupCardExchangeLayer;

		public static readonly LayerType FriendGroupCardExchangeRecordsLayer;

		public static readonly LayerType FriendInfoLayer;

		public static readonly LayerType WatchTvLayer;

		public static readonly LayerType AddCallupLayer;

		public static readonly LayerType FriendBattleRequest;

		public static readonly LayerType CallupAutoUnlockLayer;

		public static readonly LayerType FriendGroupInviteFight;

		public static readonly LayerType FriendGroupPassWord;

		public static readonly LayerType FriendGroupMatching;

		public static readonly LayerType FriendGroupPasswordWaiting;

		public const string FriendSeach = "UI_Lobby_Friend_Search_Prefab";

		public const string FriendCallup = "UI_Lobby_Friend_Call-up_Prefab";

		public static readonly LayerType UI_Lobby_Social_Layer;

		public static readonly LayerType UI_Lobby_Social_Info_Layer;

		public const string UI_Lobby_Followers_View = "UI_Lobby_Followers_Prefab";

		public const string UI_Lobby_Fans_View = "UI_Lobby_Fans_Prefab";

		public const string UI_Lobby_Challengers_View = "UI_Lobby_Challengers_Prefab";

		public const string UI_Lobby_Visitors_View = "UI_Lobby_Visitors_Prefab";

		public const string UI_Lobby_Socail_Search_Layer = "UI_Lobby_Social_Search_Prefab";

		public const string UI_Lobby_Moments_View = "UI_Lobby_FriendGroup_Moments_Prefab";

		public const string UI_Lobby_OfficialCircle_View = "UI_Lobby_FriendGroup_OfficialCircle_Prefab";

		public const string UI_Lobby_Moments_WorldChannel_View = "UI_Lobby_Moments_WorldChannel_Prefab";

		public const string UI_Lobby_Moments_Mine_View = "UI_Lobby_Moments_Mine_Prefab";

		public static readonly LayerType UI_Lobby_OfficialCircle_Profile;

		public static readonly LayerType UI_ProfileLayer_Prefab;

		public static readonly LayerType UI_Profile_RenameLayer_Prefab;

		public static readonly LayerType UI_Profile_SignLayer_Prefab;

		public static readonly LayerType UI_Profile_Avatar_Layer;

		public static readonly LayerType Ux_SystemOpenLayer_Prefab;

		public static readonly LayerType Ux_TutorialLayer_Prefab;

		public static readonly LayerType Ux_TutorialAnimLayer_Prefab;

		public static readonly LayerType UI_RankDes_Dialog_Prefab;

		public static readonly LayerType UI_Common_Notice_Dialog_Prefab;

		public static readonly LayerType Ux_QuestionLayer_Prefab;

		public static readonly LayerType UI_SettingsLayer_Prefab;

		public static readonly LayerType UI_Debug_Dialog_Prefab;

		public static readonly LayerType UI_Rule_Dialog_Prefab;

		public static readonly LayerType UI_MainLobby_CdKey_Prefab;

		public static readonly LayerType Ux_Share_TextDescLayer_Prefab;

		public static readonly LayerType Ux_Share_HeroPanel_Prefab;

		public static readonly LayerType Ux_Share_HeroIcon_Prefab;

		public static readonly LayerType UICustomHeroCardItems;

		public static readonly LayerType UI_Common_Hero_Talent_Layer;

		public static readonly LayerType Ux_Common_RoleItem_Prefab;

		public static readonly LayerType UI_Common_Scroll_Dialog_Prefab;

		public static readonly LayerType UI_Common_Story_Prefab;

		public static readonly LayerType UI_CommonActivity_Scroll_Dialog_Prefab;

		public static readonly LayerType UIAlertDialogLayer;

		public static readonly LayerType UI_ItemMerge_Prefab;

		public static readonly LayerType UI_ItemList_Prefab;

		public static readonly LayerType UI_SelectItemLayer_Prefab;

		public static readonly LayerType UI_SelectAwardLayer_Prefab;

		public static readonly LayerType UI_Common_Reward_Overview_Prefab;

		public static readonly LayerType UI_DrawCards_Prefab;

		public static readonly LayerType UI_Hero_Activating_Prefab;

		public static readonly LayerType UI_Skin_Activating_Prefab;

		public static readonly LayerType UI_Item_Activating_Prefab;

		public static readonly LayerType UI_Equip_Activating_Prefab;

		public static readonly LayerType UI_AwardConvert_Overview_Prefab;

		public static readonly LayerType UI_Lobby_TeamLineup_Prefab;

		public static readonly LayerType UI_Lobby_TeamLineupCreateDialog_Prefab;

		public static readonly LayerType UI_Lobby_TeamLineupAlert_Prefab;

		public static readonly LayerType UI_Lobby_TeamLineupReName_Prefab;

		public static readonly LayerType UI_Lobby_CardDetail_Prefab;

		public static readonly LayerType UI_Lobby_CardUpgrade_Prefab;

		public static readonly LayerType UI_Lobby_CardUpgrade_Award_Layer;

		public static readonly LayerType UI_Lobby_HeroSkin_Prefab;

		public static readonly LayerType UI_Lobby_Card_BattleType_Dialog_Prefab;

		public static readonly LayerType UI_Lobby_NewArena_StarRewardLayer_Prefab;

		public static readonly LayerType UI_Lobby_NewArena_NormalRank_Prefab;

		public static readonly LayerType UI_Battle_Star_Prefab;

		public static readonly LayerType UI_Lobby_Peak_NormalRank_Prefab;

		public static readonly LayerType UI_Lobby_Peak_MainLayer_Prefab;

		public static readonly LayerType UI_Lobby_Peak_Buy2_Dialog_Prefab;

		public static readonly LayerType UI_Lobby_Peak_CardPool_Prefab;

		public static readonly LayerType UI_BattleLoadingLayer_Prefab;

		public static readonly LayerType UI_CommonLoadingLayer_Prefab;

		public static readonly LayerType UI_CommonRootLayer;

		public static readonly LayerType UI_Tutorial_Prefab;

		public static readonly LayerType UI_Tutorial_Victory_Prefab;

		public static readonly LayerType UI_TutorialLevel_FirstCard_Prefab;

		public static readonly LayerType UI_TutorialLevel_Prelude_Task_Prefab;

		public static readonly LayerType UI_TutorialLevel_Reward_Prefab;

		public static readonly LayerType UI_TutorialLevel_Video;

		public static readonly LayerType UI_TutorialLevel_Playing_Instrution;

		public static readonly LayerType UI_TutorialLevel_Hero_Profile;

		public static readonly LayerType UI_TutorialLevel_Hero_Profile_1;

		public static readonly LayerType UI_TutorialLevel_Hero_Profile_2;

		public static readonly LayerType UI_TutorialLevel_Equip_Profile;

		public static readonly LayerType UI_TutorialLevel_Item_Profile;

		public static readonly LayerType UI_Tutorial_ChangeName;

		public const string TutorialTextFieldItem = "UI_Tutorial_ColoredTextField_Item";

		public const string TutorialArrowStyle1TextFieldItem = "UI_Tutorial_ArrowStyle1TextField_Item";

		public const string TutorialArrowStyle2TextFieldItem = "UI_Tutorial_ArrowStyle2TextField_Item";

		public const string TutorialEmotionFieldItem = "UI_Tutorial_EmotionField_Item";

		public const string TutorialMultiTextCompositeFieldItem = "UI_Tutorial_MultiTextCompositeField_Item";

		public const string Tutorial2DDecoratedTextCompositeFieldItem = "UI_Tutorial_2DDecoratedTextCompositeField_Item";

		public const string Tutorial2DDecoratedEmotionCompositeFieldItem = "UI_Tutorial_2DDecoratedEmotionCompositeField_Item";

		public const string Tutorial3DDecoratedEmotionCompositeFieldItem = "UI_Tutorial_3DDecoratedEmotionCompositeField_Item";

		public const string Tutorial2DDecoratedEmotionArrowTextCompositeField = "UI_Tutorial_2DDecoratedEmotionArrowTextCompositeField_Item";

		public const string Tutorial3DDecoratedEmotionArrowTextCompositeField = "UI_Tutorial_3DDecoratedEmotionArrowTextCompositeField_Item";

		public const string TutorialMixedDecoratedEmotionTextCompositeFieldItem = "UI_Tutorial_MixedDecoratedEmotionTextCompositeField_Item";

		public static readonly LayerType UI_Lobby_Tips_Prefab;

		public static readonly LayerType UI_Lobby_AwardTips_Prefab;

		public static readonly LayerType UI_Lobby_CommonToast_Prefab;

		public static readonly LayerType UI_Common_Item_Tips_Prefab;

		public static readonly LayerType UI_Lobby_Emotion_Prefab;

		public static readonly LayerType UI_Lobby_Hero_DetailInfo;

		public const string UI_Lobby_Hero_Info_View = "UI_Lobby_Hero_Info_View";

		public const string UI_Lobby_Hero_Story_View = "UI_Lobby_Hero_Story_View";

		public const string UI_Lobby_Hero_Voice_View = "UI_Lobby_Hero_Voice_View";

		public const string UI_Lobby_Rank_View = "UI_Lobby_Rank_View";

		public const string UI_Lobby_Card_Comments_View = "UI_Lobby_Card_Comments_View";

		public static readonly LayerType UI_Lobby_FlashCard_Layer;

		public static readonly LayerType UI_Lobby_Skin_Layer;

		public static readonly LayerType UI_Lobby_Post_Card_Comment;

		public static readonly LayerType UI_Lobby_Item_DetailInfo;

		public const string UI_Lobby_Item_Info_View = "UI_Lobby_Item_Info_View";

		public static readonly LayerType UI_Lobby_Equip_DetailInfo;

		public const string UI_Lobby_Equip_Info_View = "UI_Lobby_Equip_Info_View";

		public static readonly LayerType UI_Common_VsLayer_Prefab;

		public const string UI_Lobby_DrawCard_View = "UI_Lobby_DrawCard_x10_ItemVFX";

		public const string UI_Lobby_DrawCard_Single_View = "UI_Lobby_DrawCard_x1_ItemVFX";

		public static readonly LayerType UI_BuyCoins_Prefab;

		public static readonly LayerType UI_Recharge_Prefab;

		public static readonly LayerType UI_BuyOptions_Layer;

		public static readonly LayerType UI_BuyConfirm_Layer;

		public static readonly LayerType UI_BuySomethingConfirm_Layer;

		public static readonly LayerType UI_MultiItems_BuyConfirm_Layer;

		public static readonly LayerType UI_Card_BuyConfirm_Layer;

		public static readonly LayerType UI_DrawCard_BuyConfirm_Layer;

		public static readonly LayerType UI_MyCollecting_Layer;

		public static readonly LayerType UI_BuyWarOrder_Prefab;

		public static readonly LayerType UI_Sdk_AccountDialog_Prefab;

		public static readonly LayerType UI_Sdk_RuleDialog_Prefab;

		public static readonly LayerType UI_Sdk_AlertDialog_Prefab;

		public static readonly LayerType UI_Sdk_GetMigrationCodeDialog_Prefab;

		public static readonly LayerType UI_Sdk_ConfirmMigrationCodeDialog_Prefab;

		public static readonly LayerType UI_Sdk_AccountLink_Setting_Prefab;

		public static readonly LayerType UI_Sdk_AccountLink_Tips_Prefab;

		public string Path { get; private set; }

		public string Name { get; private set; }

		public LayerType(string name)
		{
			Path = LoadConfigMgr.GetResourceCode(name);
			Name = name;
		}

		public override string ToString()
		{
			return string.Format("path : {0} name : {1}", Path, Name);
		}

		// .cctor: the table of every layer (name = prefab asset name; Path = LoadConfigMgr.GetResourceCode(name)).
		static LayerType()
		{
			CommonWeakNetError = new LayerType("UI_Common_WeakNetError_Prefab");
			CommonLoadingIcon = new LayerType("UI_Common_LoadingIcon_Prefab");
			UpgraerResLayer = new LayerType("UI_Common_UpgradeResLayer_Prefab");
			LoginLayer = new LayerType("UI_Login_LoginLayer_Prefab");
			MaintainDialogLayer = new LayerType("UI_Common_Maintain_Dialog_Prefab");
			BaseMainLayer = new LayerType("UI_Common_BaseMainLayer_Prefab");
			PrivacyPolicyDialogLayer = new LayerType("UI_Common_PrivacyPolicy_Dialog_Prefab");
			AlertDialogLayer = new LayerType("UI_Common_Alert_Dialog_Prefab");
			ConfirmDialogLayer = new LayerType("UI_Confirm_Dialog_Prefab");
			EmptyDialogLayer = new LayerType("UI_Common_Empty_Dialog_Prefab");
			ChooseCardDialogLayer = new LayerType("UI_Battle_ChooseCard_Dialog_Prefab");
			InitCardDialogLayer = new LayerType("UI_Battle_InitCard_Dialog_Prefab");
			NpcTips = new LayerType("Ux_Npc_Tips_Prefab");
			EquipTips = new LayerType("Ux_Equip_Tips_Prefab");
			ReconnectBattleDialogLayer = new LayerType("Ux_ReconnectBattle_Dialog_Prefab");
			HardBattleDialogLayer = new LayerType("UI_Battle_HardBattle_Dialog_Prefab");
			FightLogLayer = new LayerType("UI_FightLogLayer_Prefab");
			UIBattleMainLayer = new LayerType("UI_Battle_MainLayer_Prefab");
			UIBattleStatusHelpLayer = new LayerType("UI_Battle_StatusHelp_Dialog_Prefab");
			UIBattleCardHistoryLayer = new LayerType("UI_Battle_CardHistory_Dialog_Prefab");
			UIBattleCardLibraryLayer = new LayerType("UI_Battle_CardLibrary_Layer_Prefab");
			UIBattleRoleInfoTips = new LayerType("UI_Battle_RoleInfo_Tips_Prefab");
			UIBattleSuperSkillDialogLayer = new LayerType("UI_Battle_SuperSkill_Dialog_Prefab");
			UIBattleDirectivitySkillDialogLayer = new LayerType("UI_Battle_DirectivitySkill_Dialog_Prefab");
			UIBattleWatcherListLayer = new LayerType("UI_Battle_WatcherList_Prefab");
			UIBattleTrialModeCustomItems = new LayerType("UI_Battle_Trial_Mode_Custom_Items_Prefab");
			UIBattleResultInfoLayer = new LayerType("UI_Battle_ResultInfoLayer_Prefab");
			UIBattleResultRankLayer = new LayerType("UI_Battle_Result_Rank_Prefab");
			BattleLayer = new LayerType("Ux_Battle_BattleLayer_Prefab");
			CardPlayLayer = new LayerType("Ux_Battle_Card_CardPlayLayer_Prefab");
			SelectCardLayer = new LayerType("Ux_Battle_Card_SelectCardLayer_Prefab");
			SuperSkillCardLayer = new LayerType("Ux_Battle_Card_SuperSkillCardLayer_Prefab");
			PvpSuperSkillCardLayer = new LayerType("Ux_Battle_Card_PvpSuperSkillCardLayer_Prefab");
			Ux_Battle_ResultLayer_Prefab = new LayerType("UI_Battle_ResultLayer_Prefab");
			Ux_Pvp_MainLayer_Prefab = new LayerType("Ux_Pvp_MainLayer_Prefab");
			Ux_PVP_Match_Prefab = new LayerType("UI_Lobby_Match_Prefab");
			Ux_PVP_RankingList_Prefab = new LayerType("Ux_PVP_RankingList_Prefab");
			Ux_PVE_MainLayer_Prefab = new LayerType("Ux_PVE_MainLayer_Prefab");
			Ux_PVE_GameLevelInfoDialog_Prefab = new LayerType("Ux_PVE_GameLevelInfoDialog_Prefab");
			Ux_PVE_GameLevelWinDialog_Prefab = new LayerType("Ux_PVE_GameLevelWinDialog_Prefab");
			Ux_PVE_GameLevelLoseDialog_Prefab = new LayerType("Ux_PVE_GameLevelLoseDialog_Prefab");
			UI_Lobby_Main_Prefab = new LayerType("UI_Lobby_Main_Prefab");
			UI_WatchVideo_Layer = new LayerType("UI_MainUI_WatchVideo_Prefab");
			DrawCardLayer = new LayerType("UI_Lobby_DrawCardLayer_Prefab");
			DrawCardRecordsLayer = new LayerType("UI_Lobby_DrawCard_Records_Prefab");
			WarOrderLayer = new LayerType("UI_Lobby_WarOrder_Prefab");
			CardLayer = new LayerType("UI_Lobby_CardMainLayer_Prefab");
			FriendMainLayer = new LayerType("UI_Lobby_FriendMainLayer_Prefab");
			MomentsLayer = new LayerType("UI_Lobby_FriendGroup_Moments_Prefab");
			CircleLayer = new LayerType("UI_Lobby_Circle_Prefab");
			FriendsLayer = new LayerType("UI_Lobby_Friends_Prefab");
			StarReward = new LayerType("UI_Lobby_PVPNew_StarRewardLayer_Prefab");
			UI_MainLobbyType_Dialog_Prefab = new LayerType("UI_MainUI_LobbyType_Prefab");
			ShopLayer = new LayerType("UI_Lobby_Shop_Prefab");
			RankingLayer = new LayerType("UI_Lobby_PVP_Merge_NormalRank_Prefab");
			TeamLineupChooseDialog = new LayerType("UI_Lobby_ChooseLineUp_Prefab");
			ProfileMainLayer = new LayerType("UI_Lobby_MainProfileLayer_Prefab");
			ScoreInMarketLayer = new LayerType("UI_Lobby_Main_Score_Dialog_Prefab");
			MainActiveLayer = new LayerType("UI_Lobby_Active_Prefab");
			TaskLayer = new LayerType("UI_Lobby_BattlePassTask_Prefab");
			BackAwardLayer = new LayerType("UI_BackAward_Dialog_Prefab");
			UI_Lobby_Career_Prefab = new LayerType("UI_Lobby_Career_Prefab");
			Ux_Main_ChooseCardLayer_Prefab = new LayerType("Ux_Main_ChooseCardLayer_Prefab");
			Ux_Main_ResourceTipLayer_Prefab = new LayerType("Ux_Main_ResourceTipLayer_Prefab");
			Ux_Team_HeroDetailLayer_Prefab = new LayerType("Ux_Team_HeroDetailLayer_Prefab");
			Ux_Team_EquipDetailLayer_Prefab = new LayerType("Ux_Team_EquipDetailLayer_Prefab");
			Ux_Team_ItemDetailLayer_Prefab = new LayerType("Ux_Team_ItemDetailLayer_Prefab");
			Ux_Team_AtkDetailLayer_Prefab = new LayerType("Ux_Team_AtkDetailLayer_Prefab");
			Ux_Team_AttribDetailLayer_Prefab = new LayerType("Ux_Team_AttribDetailLayer_Prefab");
			Ux_Team_PlayerUpAlterLayer_Prefab = new LayerType("Ux_Team_PlayerUpAlterLayer_Prefab");
			Ux_Main_SelectHeroLayer_Prefab = new LayerType("Ux_Main_SelectHeroLayer_Prefab");
			Ux_Main_HeroDetailLayer_Prefab = new LayerType("Ux_Main_HeroDetailLayer_Prefab");
			Ux_Main_HeroIllustrationsLayer_Prefab = new LayerType("Ux_Main_HeroIllustrationsLayer_Prefab");
			Ux_Main_NoticeLayer_Prefab = new LayerType("Ux_Main_NoticeLayer_Prefab");
			Ux_Main_QuestionnaireLayer_Prefab = new LayerType("Ux_Main_QuestionnaireLayer_Prefab");
			UI_ShopCardLayer = new LayerType("UI_Shop_CardLayer_Prefab");
			Ux_MailLayer_Prefab = new LayerType("UI_MailLayer_Prefab");
			FriendSendFightDialogLayer = new LayerType("UI_Lobby_TheFriendSendFight_Dialog_Prefab");
			FriendReceiveFightDialogLayer = new LayerType("UI_Lobby_TheFriendReceiveFight_Dialog_Prefab");
			FriendLineupDialogLayer = new LayerType("UI_Lobby_TheFriendLineup_Dialog_Prefab");
			FriendLineupWaitDialogLayer = new LayerType("UI_Lobby_TheFriendLineupWait_Dialog_Prefab");
			FriendGroupPostMomentLayer = new LayerType("UI_Lobby_FriendGroup_Post_Moment_Prefab");
			FriendGroupPostFightMomentLayer = new LayerType("UI_Common_Share_FightMoment_Prefab");
			FriendGroupReplyMomentLayer = new LayerType("UI_Lobby_FriendGroup_Reply_Moment_Prefab");
			FriendGroupCardExchangeChooseRarityLayer = new LayerType("UI_Lobby_FriendGroup_CardExchange_Choose_Rarity_Prefab");
			FriendGroupCardExchangeLayer = new LayerType("UI_Lobby_FriendGroup_CardExchange_Prefab");
			FriendGroupCardExchangeRecordsLayer = new LayerType("UI_Lobby_FriendGroup_CardExchange_Records_Prefab");
			FriendInfoLayer = new LayerType("UI_Lobby_Friend_Info_Prefab");
			WatchTvLayer = new LayerType("UI_Lobby_Friend_WatchTv_Prefab");
			AddCallupLayer = new LayerType("UI_Lobby_Friend_Call-up_Add_Prefab");
			FriendBattleRequest = new LayerType("UI_Lobby_Friend_BattleResuest_Prefab");
			CallupAutoUnlockLayer = new LayerType("UI_Lobby_Friend_Call-up_AutoUnlock_Prefab");
			FriendGroupInviteFight = new LayerType("UI_Lobby_FriendGroup_Invite_Fight_Prefab");
			FriendGroupPassWord = new LayerType("UI_Lobby_FriendGroup_Password_Prefab");
			FriendGroupMatching = new LayerType("UI_Lobby_FriendGroup_Match_Prefab");
			FriendGroupPasswordWaiting = new LayerType("UI_Lobby_FriendGroup_SendPassword_Waiting_Dialog_Prefab");
			UI_Lobby_Social_Layer = new LayerType("UI_Lobby_Social_Prefab");
			UI_Lobby_Social_Info_Layer = new LayerType("UI_Lobby_Social_Info_Prefab");
			UI_Lobby_OfficialCircle_Profile = new LayerType("UI_Lobby_OfficialCircle_Profile_Prefab");
			UI_ProfileLayer_Prefab = new LayerType("UI_NewProfileLayer_Prefab");
			UI_Profile_RenameLayer_Prefab = new LayerType("UI_Profile_RenameLayer_Prefab");
			UI_Profile_SignLayer_Prefab = new LayerType("UI_Profile_SignLayer_Prefab");
			UI_Profile_Avatar_Layer = new LayerType("UI_Lobby_Profile_Avatar");
			Ux_SystemOpenLayer_Prefab = new LayerType("Ux_SystemOpenLayer_Prefab");
			Ux_TutorialLayer_Prefab = new LayerType("Ux_TutorialLayer_Prefab");
			Ux_TutorialAnimLayer_Prefab = new LayerType("Ux_TutorialAnimLayer_Prefab");
			UI_RankDes_Dialog_Prefab = new LayerType("UI_RankDesTips_Prefab");
			UI_Common_Notice_Dialog_Prefab = new LayerType("UI_Common_Notice_Dialog_Prefab");
			Ux_QuestionLayer_Prefab = new LayerType("Ux_Question_Dialog_Prefab");
			UI_SettingsLayer_Prefab = new LayerType("UI_Common_Setting_Prefab");
			UI_Debug_Dialog_Prefab = new LayerType("UI_Common_Debug_Dialog_Prefab");
			UI_Rule_Dialog_Prefab = new LayerType("UI_Rule_Dialog_Prefab");
			UI_MainLobby_CdKey_Prefab = new LayerType("UI_MainLobby_CdKey_Prefab");
			Ux_Share_TextDescLayer_Prefab = new LayerType("Ux_Share_TextDescLayer_Prefab");
			Ux_Share_HeroPanel_Prefab = new LayerType("Ux_Share_HeroPanel_Prefab");
			Ux_Share_HeroIcon_Prefab = new LayerType("Ux_Share_HeroIcon_Prefab");
			UICustomHeroCardItems = new LayerType("UI_Lobby_Basic_Custom_HeroCard_Items_Prefab");
			UI_Common_Hero_Talent_Layer = new LayerType("UI_Common_Hero_Talent_Prefab");
			Ux_Common_RoleItem_Prefab = new LayerType("Ux_Common_RoleItem_Prefab");
			UI_Common_Scroll_Dialog_Prefab = new LayerType("UI_Common_Scroll_Dialog_Prefab");
			UI_Common_Story_Prefab = new LayerType("UI_Common_Story_Prefab");
			UI_CommonActivity_Scroll_Dialog_Prefab = new LayerType("UI_CommonActivity_Scroll_Dialog_Prefab");
			UIAlertDialogLayer = new LayerType("UI_Common_Alert_Prefab");
			UI_ItemMerge_Prefab = new LayerType("UI_Lobby_Basic_ItemMerge_Prefab");
			UI_ItemList_Prefab = new LayerType("UI_Lobby_Basic_ItemList_Prefab");
			UI_SelectItemLayer_Prefab = new LayerType("UI_Lobby_Basic_SelectItemLayer_Prefab");
			UI_SelectAwardLayer_Prefab = new LayerType("UI_Lobby_Basic_MutilSelectAwardLayer_Prefab");
			UI_Common_Reward_Overview_Prefab = new LayerType("UI_Common_Reward_Overview_Prefab");
			UI_DrawCards_Prefab = new LayerType("UI_Lobby_Basic_DrawCards_Prefab");
			UI_Hero_Activating_Prefab = new LayerType("UI_Hero_Activating_Prefab");
			UI_Skin_Activating_Prefab = new LayerType("UI_Skin_Activating_Prefab");
			UI_Item_Activating_Prefab = new LayerType("UI_Item_Activating_Prefab");
			UI_Equip_Activating_Prefab = new LayerType("UI_Equip_Activating_Prefab");
			UI_AwardConvert_Overview_Prefab = new LayerType("UI_Lobby_Basic_AwardConvert_Overview_Prefab");
			UI_Lobby_TeamLineup_Prefab = new LayerType("UI_Lobby_LineUpMainLayer_Prefab");
			UI_Lobby_TeamLineupCreateDialog_Prefab = new LayerType("UI_Lobby_CreateTeamLineupDialog_Prefab");
			UI_Lobby_TeamLineupAlert_Prefab = new LayerType("UI_Lobby_TeamLineupALert_Prefab");
			UI_Lobby_TeamLineupReName_Prefab = new LayerType("UI_Lobby_TeamLineup_RenameLayer_Prefab");
			UI_Lobby_CardDetail_Prefab = new LayerType("UI_Lobby_CardDetail_Prefab");
			UI_Lobby_CardUpgrade_Prefab = new LayerType("UI_Lobby_CardUpgrade_Prefab");
			UI_Lobby_CardUpgrade_Award_Layer = new LayerType("UI_Lobby_CardUpgrade_Award_Prefab");
			UI_Lobby_HeroSkin_Prefab = new LayerType("UI_Lobby_HeroSkin_Prefab");
			UI_Lobby_Card_BattleType_Dialog_Prefab = new LayerType("UI_Lobby_Card_BattleType_Dialog_Prefab");
			UI_Lobby_NewArena_StarRewardLayer_Prefab = new LayerType("UI_Lobby_PVPNew_StarRewardLayer_Prefab");
			UI_Lobby_NewArena_NormalRank_Prefab = new LayerType("UI_Lobby_PVPNew_NormalRank_Prefab");
			UI_Battle_Star_Prefab = new LayerType("UI_Battle_Star_Prefab");
			UI_Lobby_Peak_NormalRank_Prefab = new LayerType("UI_Lobby_Peak_NormalRank_Prefab");
			UI_Lobby_Peak_MainLayer_Prefab = new LayerType("UI_Lobby_PeakMainLayer_Prefab");
			UI_Lobby_Peak_Buy2_Dialog_Prefab = new LayerType("UI_Lobby_Peak_Buy2_Dialog_Prefab");
			UI_Lobby_Peak_CardPool_Prefab = new LayerType("UI_Lobby_Peak_CardPool_Prefab");
			UI_BattleLoadingLayer_Prefab = new LayerType("UI_BattleLoading_Prefab");
			UI_CommonLoadingLayer_Prefab = new LayerType("UI_ConnonLoading_Prefab");
			UI_CommonRootLayer = new LayerType("UI_Common_RootLayer_Prefab");
			UI_Tutorial_Prefab = new LayerType("UI_Tutorial_Prefab");
			UI_Tutorial_Victory_Prefab = new LayerType("UI_Tutorial_Victory_Prefab");
			UI_TutorialLevel_FirstCard_Prefab = new LayerType("UI_TutorialLevel_FirstCard_Prefab");
			UI_TutorialLevel_Prelude_Task_Prefab = new LayerType("UI_TutorialLevel_Prelude_Task_Prefab");
			UI_TutorialLevel_Reward_Prefab = new LayerType("UI_TutorialLevel_Reward_Prefab");
			UI_TutorialLevel_Video = new LayerType("UI_TutorialLevel_Video_Prefab");
			UI_TutorialLevel_Playing_Instrution = new LayerType("UI_TutorialLevel_Playing_Instrution_Prefab");
			UI_TutorialLevel_Hero_Profile = new LayerType("UI_TutorialLevel_Hero_Profile_Prefab");
			UI_TutorialLevel_Hero_Profile_1 = new LayerType("UI_TutorialLevel_Hero_Profile_01_Prefab");
			UI_TutorialLevel_Hero_Profile_2 = new LayerType("UI_TutorialLevel_Hero_Profile_02_Prefab");
			UI_TutorialLevel_Equip_Profile = new LayerType("UI_TutorialLevel_Equip_Profile_Prefab");
			UI_TutorialLevel_Item_Profile = new LayerType("UI_TutorialLevel_Item_Profile_Prefab");
			UI_Tutorial_ChangeName = new LayerType("UI_Tutorial_ChangeName_Prefab");
			UI_Lobby_Tips_Prefab = new LayerType("UI_Lobby_Tips_Prefab");
			UI_Lobby_AwardTips_Prefab = new LayerType("UI_Common_AwardTips_Prefab");
			UI_Lobby_CommonToast_Prefab = new LayerType("UI_Common_Toast_Prefab");
			UI_Common_Item_Tips_Prefab = new LayerType("UI_Common_Item_Tips_Prefab");
			UI_Lobby_Emotion_Prefab = new LayerType("UI_Lobby_Emotion_Prefab");
			UI_Lobby_Hero_DetailInfo = new LayerType("UI_Lobby_Hero_DetailInfo_Prefab");
			UI_Lobby_FlashCard_Layer = new LayerType("UI_Lobby_FlashCard_Prefab");
			UI_Lobby_Skin_Layer = new LayerType("UI_Lobby_Skin_Prefab");
			UI_Lobby_Post_Card_Comment = new LayerType("UI_Lobby_Card_Post_Comment_Prefab");
			UI_Lobby_Item_DetailInfo = new LayerType("UI_Lobby_Item_DetailInfo_Prefab");
			UI_Lobby_Equip_DetailInfo = new LayerType("UI_Lobby_Equip_DetailInfo_Prefab");
			UI_Common_VsLayer_Prefab = new LayerType("UI_Common_VsLayer_Prefab");
			UI_BuyCoins_Prefab = new LayerType("UI_Lobby_Basic_BuyCoins_Prefab");
			UI_Recharge_Prefab = new LayerType("UI_Lobby_Basic_Recharge_Prefab");
			UI_BuyOptions_Layer = new LayerType("UI_Lobby_Basic_Buy_Options_Prefab");
			UI_BuyConfirm_Layer = new LayerType("UI_Lobby_Shop_Buy_Confirm_Prefab");
			UI_BuySomethingConfirm_Layer = new LayerType("UI_Lobby_Shop_Something_Buy_Confirm_Prefab");
			UI_MultiItems_BuyConfirm_Layer = new LayerType("UI_Lobby_Shop_MultiItems_Buy_Confirm_Prefab");
			UI_Card_BuyConfirm_Layer = new LayerType("UI_Lobby_Shop_Card_Buy_Confirm_Prefab");
			UI_DrawCard_BuyConfirm_Layer = new LayerType("UI_Lobby_DrawCard_Buy_Confirm_Prefab");
			UI_MyCollecting_Layer = new LayerType("UI_Lobby_MyCollecting_Prefab");
			UI_BuyWarOrder_Prefab = new LayerType("UI_BuyWarOrder_Toast_Prefab");
			UI_Sdk_AccountDialog_Prefab = new LayerType("UI_Sdk_AccountDialog_Prefab");
			UI_Sdk_RuleDialog_Prefab = new LayerType("UI_Sdk_RuleDialog_Prefab");
			UI_Sdk_AlertDialog_Prefab = new LayerType("UI_Sdk_AlertDialog_Prefab");
			UI_Sdk_GetMigrationCodeDialog_Prefab = new LayerType("UI_Sdk_GetMigrationCodeDialog_Prefab");
			UI_Sdk_ConfirmMigrationCodeDialog_Prefab = new LayerType("UI_Sdk_ConfirmMigrationCodeDialog_Prefab");
			UI_Sdk_AccountLink_Setting_Prefab = new LayerType("UI_Sdk_AccountLink_Setting_Prefab");
			UI_Sdk_AccountLink_Tips_Prefab = new LayerType("UI_Sdk_AccountLink_Tips_Prefab");
		}
	}
}
