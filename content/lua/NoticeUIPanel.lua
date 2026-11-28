local NoticeUIPanel = class(Window).new()
--NoticeUIPanel.abName = 'assets/hotres/ui/ui_common.bundle'
NoticeUIPanel.assetName = 'UI_Common_NewNotice_Dialog_Prefab'
NoticeUIPanel.fullAssetName = 'Assets/HotRes/UI/UI_Active/UI_Common_NewNotice_Dialog_Prefab.prefab'
NoticeUIPanel.deps = nil

function NoticeUIPanel:OnInitPanel()
	self.m_NoticelistData = {}    --保存公告Notice信息
	self.m_ActivelistData = {}
	self.m_ActiveContenlistPanel = {}
	self.m_ItemTranList = {}      --记录LoopViewItem组件信息
	self.m_RecordOldClickActivityType = 0   --记录上一个显示的活动界面
	self.m_CurrSelectType = _emActiveType.Notice
	self.m_TOGGLE_TAB_SELECT_ICON = 'UI_Lobby_Notice_Tab1'
	self.m_TOGGLE_TAB_NORMAL_ICON = 'UI_Lobby_Notice_Tab2'
end

function NoticeUIPanel:OnGetComponet()
	self.m_LeftScrollView = self:Find('Panel/Bg/PanelLeft/Scroll View', 'LoopListView')
	self.m_TextContent = self:Find('Panel/Bg/PanelRight/Scroll View/Viewport/Content/Panel/TxtMsg', 'HyperlinkText')
	self.m_ContextBgImgBg =  self:Find('Panel/Bg/PanelRight/Scroll View/Viewport/Content/Panel/ImageBg', 'Button')
	self.m_ContextBgImg =  self:Find('Panel/Bg/PanelRight/Scroll View/Viewport/Content/Panel/ImageBg/Image', 'Image')
	self.m_Context =  self:Find('Panel/Bg/PanelRight/Scroll View/Viewport/Content/Panel', 'RectTransform')
	self.m_Tab1Btn = self:Find('Panel/Bg/ToggleGroup/tab1Btn', 'ToggleButton')
	self.m_Tab2Btn = self:Find('Panel/Bg/ToggleGroup/tab2Btn', 'ToggleButton')
	self.m_Tab1BtnSelectObj = self:Find('Panel/Bg/ToggleGroup/tab1Btn/SelectObj')
	self.m_Tab1BtnNormalObj = self:Find('Panel/Bg/ToggleGroup/tab1Btn/NormalObj')
	self.m_Tab2BtnSelectObj = self:Find('Panel/Bg/ToggleGroup/tab2Btn/SelectObj')
	self.m_Tab2BtnNormalObj = self:Find('Panel/Bg/ToggleGroup/tab2Btn/NormalObj')
	--self.m_Tab1BtnIcon = self:Find('Panel/Bg/ToggleGroup/tab1Btn', 'Image')
	--self.m_Tab1BtnSelect = self:Find('Panel/Bg/ToggleGroup/tab1Btn/LightBg', 'Image')
	--self.m_Tab1BtnSign = self:Find('Panel/Bg/ToggleGroup/tab1Btn/Sign', 'Image')
	--self.m_Tab2BtnIcon = self:Find('Panel/Bg/ToggleGroup/tab2Btn', 'Image')
	--self.m_Tab2BtnSelect = self:Find('Panel/Bg/ToggleGroup/tab1Btn/LightBg', 'Image')
	--self.m_Tab2BtnSign = self:Find('Panel/Bg/ToggleGroup/tab1Btn/Sign', 'Image')
	--self.m_Tab1BtnTxt = self:Find('Panel/Bg/ToggleGroup/tab1Btn/Text', 'Text')
	--self.m_Tab2BtnTxt = self:Find('Panel/Bg/ToggleGroup/tab2Btn/Text', 'Text')

	self.m_PanelParentTrans = self:Find('Panel/Bg/PanelRight/Content')
	--self.m_Tab2Btn.transform.gameObject:SetActive(NoticeUIMgr.m_IsLogined)
end

function NoticeUIPanel:OnOpen()
	self:OnGetComponet()
	self:OnInitPanel()
	self:FullUI()

	self:OnInitLeftScrollView(0)
	self:OnValueChanged_tab1Btn()
end

function NoticeUIPanel:FullUI()
	--self.m_Tab1BtnTxt.text = Game.Manager.LanguageMgr.LanguageUI('UI_Login_LoginLayer_Prefab_6')
	--self.m_Tab2BtnTxt.text = Game.Manager.LanguageMgr.LanguageUI('UI_Active_Title')
end

function NoticeUIPanel:OnInitLeftScrollView(count)
	self.m_LeftScrollView:ClearSnapData()
	self.m_LeftScrollView:InitListView(count, function(leftScrollView, index)
		local item = leftScrollView:NewListViewItem("Item")
		NoticeUIPanel:OnInitItem(item, index+1)
		return item
	end)
end

function NoticeUIPanel:OnGetItemComponent(obj, index)
	self.m_ItemTranList[index] = {}
	self.m_ItemTranList[index].offBtn = obj.transform:Find('OffBtn'):GetComponent('Button')
	self.m_ItemTranList[index].onBtn = obj.transform:Find('OnBtn')
	self.m_ItemTranList[index].titleTxtOn = obj.transform:Find('OnBtn/Text_AutoReSize'):GetComponent('Text')
	self.m_ItemTranList[index].titleTxtOff = obj.transform:Find('OffBtn/Text_AutoReSize'):GetComponent('Text')
	self.m_ItemTranList[index].red = obj.transform:Find('OffBtn/Red')

	self.m_ItemTranList[index].offBtn.onClick:RemoveAllListeners()
	self.m_ItemTranList[index].offBtn.onClick:AddListener(
	function()
		Game.Manager.AudioMgr.PlayEffect(_emCommonSoundType.Btn003)
		self:OnClickNotice(index)
	end		)
end

function NoticeUIPanel:OnInitItem(obj, index)
	self:OnGetItemComponent(obj, index)
	self:RefreshButtonStatus(index)
	self:ShowContentUI(index)
end

function NoticeUIPanel:OnClickNotice(index)
	if self.m_CurrSelectType == _emActiveType.Active then
		if self.m_ActivelistData[index] == nil then return end
		if self.m_ActivelistData[index].isOn == true then return end

		for i = 1, #self.m_ActivelistData do
			if i == index then
				self.m_ActivelistData[i].isOn = true
			else
				self.m_ActivelistData[i].isOn = false
			end
		end
	else
		if self.m_NoticelistData[index] == nil then return end
		if self.m_NoticelistData[index].status:ToInt() == _emNoticeStatus.On then return end

		Tools.Singleton_Game_Controller_NoticeController.Ref():RefreshNoticesStatus(self.m_NoticelistData[index].id)
	end
	
	self.m_LeftScrollView:RefreshAllShownItem()
	--self:ShowContentUI(index)
end

function NoticeUIPanel:RefreshButtonStatus(index)
	local tempData = {isOn = false, title = '', read}
	if self.m_CurrSelectType == _emActiveType.Active then
		if self.m_ActivelistData[index] == nil then return end

		tempData.isOn = self.m_ActivelistData[index].isOn
		tempData.title = self.m_ActivelistData[index].title
		tempData.read = self.m_ActivelistData[index].read
	else
		if self.m_NoticelistData[index] == nil then return end
		tempData.isOn = self.m_NoticelistData[index].status:ToInt() == _emNoticeStatus.On
		tempData.title = self.m_NoticelistData[index].title
		tempData.read = self.m_NoticelistData[index].read
	end
	
	self.m_ItemTranList[index].onBtn.transform.gameObject:SetActive(tempData.isOn)
	self.m_ItemTranList[index].offBtn.transform.gameObject:SetActive(not tempData.isOn)
	self.m_ItemTranList[index].titleTxtOn.text = tempData.title
	self.m_ItemTranList[index].titleTxtOff.text = tempData.title
	-- revival: CN 1.6 notice item prefab has no OffBtn/Red (unread dot)
	if self.m_ItemTranList[index].red then
		self.m_ItemTranList[index].red.transform.gameObject:SetActive(tempData.read == 0)
	end

end

function NoticeUIPanel:ShowContentUI(index)
	if self.m_CurrSelectType == _emActiveType.Active then
		if self.m_ActivelistData[index] == nil then return end
		if self.m_ActivelistData[index].isOn == false then return end

		self.m_TextContent.text = ''
		local activityType = NoticeUIMgr:GetActivityType(self.m_ActivelistData[index].activityData)
		if self.m_ActiveContenlistPanel[activityType] == nil then
			local activePanel = NoticeUIMgr:GetActivePanelFromActivityType(activityType)
			self.m_ActiveContenlistPanel[activityType] = NoticeUIMgr:GetChildPanel(activePanel, self.m_PanelParentTrans.transform)
		end

		if self.m_ActiveContenlistPanel[activityType] ~= nil then
			self.m_ActiveContenlistPanel[activityType].gameObject:SetActive(self.m_ActivelistData[index].isOn)
			self.m_ActiveContenlistPanel[activityType]:Enter(self.m_ActivelistData[index].activityData)
		end

		if self.m_RecordOldClickActivityType > 0 and self.m_RecordOldClickActivityType ~= activityType then
			self.m_ActiveContenlistPanel[self.m_RecordOldClickActivityType].gameObject:SetActive(false)
		end

		self.m_RecordOldClickActivityType = activityType
	else
		if self.m_NoticelistData[index] == nil or self.m_NoticelistData[index].status:ToInt() == _emNoticeStatus.Off then
 			return
		end

		
		
		self:ShowTextUI(index)
		self:GetImageByUrl(index)
		


	end

	self:RefreshButtonStatus(index)
end

function NoticeUIPanel:ShowTextUI(index)
	if self.m_NoticelistData[index] == nil then return end

	self.m_TextContent.text = self.m_NoticelistData[index].content
end

function NoticeUIPanel:GetImageByUrl(index)
	if self.m_NoticelistData[index] == nil then return end

	local imgBgRectTransform = self.m_ContextBgImgBg:GetComponent("RectTransform")
	imgBgRectTransform.sizeDelta = Vector2(imgBgRectTransform.sizeDelta.x,0)
	self.m_ContextBgImg.rectTransform.sizeDelta = Vector2(self.m_ContextBgImg.rectTransform.sizeDelta.x,0)

	local imageInfo = self.m_NoticelistData[index].image

	if imageInfo == '' then 
		self.m_ContextBgImgBg.gameObject:SetActive(false)
		local textContentRectTransform = self.m_TextContent:GetComponent("RectTransform")
		textContentRectTransform.sizeDelta = Vector2(textContentRectTransform.sizeDelta.x, self.m_TextContent.preferredHeight)
		self.m_Context.sizeDelta = Vector2(self.m_Context.sizeDelta.x, self.m_TextContent.preferredHeight)

	else
		self.m_ContextBgImgBg.gameObject:SetActive(true)

		local imageInfos = string.split(imageInfo, '|')
		local count = table.getn(imageInfos);
		Game.Manager.AssetBundleManager.Instance:DownFromURLSprite(imageInfos[1], self.m_ContextBgImg)
		self.m_ContextBgImgBg.onClick:RemoveAllListeners()
		if count > 1 then
			self.m_ContextBgImgBg.onClick:AddListener(function() 
				Tools.Utility.OpenURL(imageInfos[2])
			end)
		end
	end
end




function NoticeUIPanel:ToggleChange()
	self.m_Tab1BtnSelectObj.gameObject:SetActive(self.m_Tab1Btn.isOn)
	self.m_Tab1BtnNormalObj.gameObject:SetActive(not self.m_Tab1Btn.isOn)
	self.m_Tab2BtnSelectObj.gameObject:SetActive(self.m_Tab2Btn.isOn)
	self.m_Tab2BtnNormalObj.gameObject:SetActive(not self.m_Tab2Btn.isOn)
	--[[if self.m_Tab1Btn.isOn then
		self.m_Tab1BtnIcon.sprite = Game.Manager.AssetBundleManager.Instance:LuaLoadSprite(self.m_TOGGLE_TAB_SELECT_ICON)

	else
		self.m_Tab1BtnIcon.sprite = Game.Manager.AssetBundleManager.Instance:LuaLoadSprite(self.m_TOGGLE_TAB_NORMAL_ICON)

	end
	
	if self.m_Tab2Btn.isOn then
		self.m_Tab2BtnIcon.sprite = Game.Manager.AssetBundleManager.Instance:LuaLoadSprite(self.m_TOGGLE_TAB_SELECT_ICON)
	else
		self.m_Tab2BtnIcon.sprite = Game.Manager.AssetBundleManager.Instance:LuaLoadSprite(self.m_TOGGLE_TAB_NORMAL_ICON)
	end]]--
end

function NoticeUIPanel:RefreshListView(count)
	self.m_LeftScrollView:SetListItemCount(count, true);
    self.m_LeftScrollView:RefreshAllShownItem();
end

function NoticeUIPanel:OnClick_CloseBtn()
	Game.Manager.AudioMgr.PlayEffect(_emCommonSoundType.Btn003)
	NoticeUIMgr:OnCloseNoticePanel()
end

function NoticeUIPanel:OnClick_ExitPanelBtn()
	NoticeUIMgr:OnCloseNoticePanel()
end

function NoticeUIPanel:OnValueChanged_tab1Btn()
	if self.m_PanelParentTrans ~= nil then
		self.m_PanelParentTrans.gameObject:SetActive(false)
	end

	self.m_CurrSelectType = _emActiveType.Notice
	Game.Manager.AudioMgr.PlayEffect(_emCommonSoundType.Btn003)
	NoticeUIMgr:CallCSharpReqNotice(self.transform.gameObject)
	NoticeUIPanel:ToggleChange()
end

function NoticeUIPanel:OnValueChanged_tab2Btn()
	Tools.ToastManage.MakeUIText(Game.Manager.LanguageMgr.LanguageUI("ui_common_tip_1"))

	--[[self.m_NoticelistData = nil
	if self.m_PanelParentTrans ~= nil then
		self.m_PanelParentTrans.gameObject:SetActive(true)
	end

	self.m_CurrSelectType = _emActiveType.Active
	Game.Manager.AudioMgr.PlayEffect(_emCommonSoundType.Btn003)
	--NoticeUIMgr:GetActivityData()
	NoticeUIMgr:Reqrequest2501()
	NoticeUIPanel:ToggleChange()]]--
end



function NoticeUIPanel:OnEvent_UpdateLeftScrollView(param)
	if param == nil then
		return print('error NoticeUIPanel OnEvent_UpdateLeftScrollView!')
	end

	if self.m_CurrSelectType == _emActiveType.Active then
		self.m_ActivelistData = param
	else
		self.m_NoticelistData = param
	end

	self:RefreshListView(#param)
	Tools.Singleton_Game_Controller_NoticeController.Ref():RefreshNoticesStatus(self.m_NoticelistData[1].id)
end

function NoticeUIPanel:OnEvent_UpdateLeftScrollViewItem(param)
	if param == nil then
		return print('error NoticeUIPanel OnEvent_UpdateLeftScrollViewItem!')
	end
	
	NoticeUIPanel:OnInitItem(param.trans, param.index)
end

return NoticeUIPanel