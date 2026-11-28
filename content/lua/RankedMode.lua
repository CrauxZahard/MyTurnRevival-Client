-- revival: Ranked mode. The mode panel (UI_MainUI_LobbyType_Prefab, C# UIMainUILobbyTypeDialog) gets a fourth card and
-- scrolls sideways: Standard (casual), Ranked, Draft, and the "Not available yet. Stay tuned!" card. Ranked plays the
-- Standard lobby (lobby type 0, battleType 5, saved deck); the server (server/src/rankedmode.ts) only moves the Standard rank
-- for players who picked Ranked, and matches ranked players only with each other (AI fallback as before).
--
-- How it gets into the game without C# changes (same technique as HomeHero.lua): cdn/build.py stores this file in the slot
-- of the unused 2.1 script socket/mbox.lua (LUA_SLOTS), and our Module.lua adds 'Socket/mbox' to the managers, so
-- Game:AddManager loads it at boot and calls OnInit. A timer looks for the open mode panel and for the lobby:
--   * mode panel: the Standard card (BtnNormal) is cloned into a Ranked card (title, text, art), the panel's grid layout is
--     switched off (GridLayoutGroup has no tolua wrap; it is disabled through its LayoutGroup base), the four cards are laid
--     out in one row, and a ScrollRect on the panel root scrolls them (drags on the cards bubble up to it).
--     Tapping Standard or Ranked tells the server (request9103) and then runs the Standard card's own C# click (lobby type 0).
--   * lobby: while the Standard lobby is shown, the mode button's title (a TextMeshPro text, not wrapped for Lua) is covered
--     by our own Text saying Standard or Ranked.
--   * deck chooser (UI_Lobby_ChooseLineUp_Prefab): while Ranked is picked, its "Standard mode" title says "Ranked mode".
--   * result screen (UI_Battle_ResultInfoLayer_Prefab): after a battle the server reported as Ranked (9104), the
--     battle-name banner says "Ranked".
-- Texts follow the client language (zh, zht, en, ja; Cfg_Language's columns): it is read off LanguageMgr.Language for a
-- key whose four texts differ, so it always matches what the client shows; anything else -> en. Existing Cfg_Language
-- texts are used where they exist (Standard: UI_ModeSelect_PreGroupType, Ranked: UI_Battle_ResultInfoLayer_Prefab_5).
--
-- Messages (revival-only id range 9100-9199, schema registered here and in rankedmode.ts):
--   9103 {set 0 query / 1 set, ranked 0|1} -> {ranked}
--   push 9104 {ranked, battleId} right before a Standard battle's result (1444): whether that battle was Ranked

RankedMode = RankedMode or {}
local M = RankedMode

local LOBBY_NAMES = { 'UI_Lobby_Main_Prefab(Clone)', 'UI_Lobby_Main_Prefab' }
local PANEL_NAMES = { 'UI_MainUI_LobbyType_Prefab(Clone)', 'UI_MainUI_LobbyType_Prefab' }
local CARD_NAME = 'RevivalRankedCard'
local LABEL_NAME = 'RevivalModeTitle'
-- card art: Ranked takes the trophy picture the Draft card had, Draft gets the (unused) hall with the floating cards
local RANKED_PIC = 'Assets/HotRes/UI/UI_Lobby/UI_Lobby_Main/UI_Lobby_Main_ModeSelectImg2.png'
local DRAFT_PIC = 'Assets/HotRes/UI/UI_Lobby/UI_Lobby_Main/UI_Lobby_Main_ModeSelectImg3.png'
local PAD = 60 -- left/right margin of the card row inside the scroll content

local CHOOSER_NAMES = { 'UI_Lobby_ChooseLineUp_Prefab(Clone)', 'UI_Lobby_ChooseLineUp_Prefab' }
local RESULT_NAMES = { 'UI_Battle_ResultInfoLayer_Prefab(Clone)', 'UI_Battle_ResultInfoLayer_Prefab' }

-- Cfg_Language keys: "Ranked" (排位赛 / 排位賽 / Ranked / ランクマッチ, also the language probe), "Standard", the chooser title
local KEY_RANKED = 'UI_Battle_ResultInfoLayer_Prefab_5'
local KEY_STANDARD = 'UI_ModeSelect_PreGroupType'
local KEY_CHOOSER = 'UI_TeamLineup_PreGroup'
local PROBE = { ['排位赛'] = 'zh', ['排位賽'] = 'zht', ['ランクマッチ'] = 'ja' }

-- our own texts per language (no Cfg_Language row says these); standard/ranked are fallbacks for missing Cfg_Language rows
local TEXTS = {
	en = {
		standard = 'Standard', ranked = 'Ranked', rankedMode = 'Ranked mode',
		standardTips = 'Play your saved deck\nJust for fun:\nyour rank stays the same',
		rankedTips = 'Play your saved deck\nWins and losses\nchange your rank',
	},
	zh = {
		standard = '标准模式', ranked = '排位赛', rankedMode = '排位模式',
		standardTips = '使用你保存的卡组\n休闲娱乐：\n段位不会变化',
		rankedTips = '使用你保存的卡组\n胜负将会\n影响你的段位',
	},
	zht = {
		standard = '標準模式', ranked = '排位賽', rankedMode = '排位模式',
		standardTips = '使用你保存的卡組\n休閒娛樂：\n段位不會變化',
		rankedTips = '使用你保存的卡組\n勝負將會\n影響你的段位',
	},
	ja = {
		standard = 'レギュラー', ranked = 'ランクマッチ', rankedMode = 'ランクマッチ',
		standardTips = '保存したデッキで対戦\n気軽に楽しもう：\nランクは変動しません',
		rankedTips = '保存したデッキで対戦\n勝敗によって\nランクが変動します',
	},
}

local PROTO = [[
syntax = "proto3";
package Protocol;
message request9103 { int32 set = 1; int32 ranked = 2; }
message response9103 { int32 ranked = 1; }
message response9104 { int32 ranked = 1; string battleId = 2; }
]]

local function log(msg)
	pcall(Debugger.Log, '[RankedMode] ' .. tostring(msg))
end

-- Cfg_Language text in the client's language (nil when the key is missing)
local function cfgText(key)
	local ok, s = pcall(Game.Manager.LanguageMgr.Language, key)
	if ok and s ~= nil and s ~= '' and s ~= key then return s end
	return nil
end

-- the client's text language, as the client resolves it: zh / zht / ja from the probe key, anything else en
local function curLang()
	return PROBE[cfgText(KEY_RANKED) or ''] or 'en'
end

-- a text of ours in the client's language; Standard and Ranked come from Cfg_Language when it has them
local function T(name)
	local t = TEXTS[curLang()] or TEXTS.en
	if name == 'ranked' then return cfgText(KEY_RANKED) or t.ranked end
	if name == 'standard' then return cfgText(KEY_STANDARD) or t.standard end
	return t[name] or TEXTS.en[name]
end

local function V2(x, y) return Vector2.New(x, y) end

local function findAny(names)
	for _, n in ipairs(names) do
		local go = UnityEngine.GameObject.Find(n)
		if go ~= nil then return go end
	end
	return nil
end

-- direct child by name. The client renames Text objects at runtime ('Text' -> 'Text_AutoReSize', its text auto-fit), so a
-- child whose name is the given one plus a '_' suffix counts too.
local function child(tr, name)
	local c = tr:Find(name)
	if c ~= nil then return c end
	local prefix = name .. '_'
	for k = 0, tr.childCount - 1 do
		local x = tr:GetChild(k)
		if string.sub(x.name, 1, #prefix) == prefix then return x end
	end
	return nil
end

local function setText(tr, name, str)
	local t = child(tr, name)
	if t == nil then return end
	local txt = t:GetComponent(typeof(UnityEngine.UI.Text))
	if txt ~= nil and txt.text ~= str then txt.text = str end
end

-- LanguageTextTools (no tolua wrap) keeps writing the language text into its Text; found by name and removed
local function stripLang(tr)
	for _, path in ipairs({ 'Text', 'Tips' }) do
		local t = child(tr, path)
		if t ~= nil then
			local comps = t.gameObject:GetComponents(typeof(UnityEngine.MonoBehaviour))
			for i = 0, comps.Length - 1 do
				local c = comps[i]
				if c ~= nil and string.find(tostring(c), 'LanguageTextTools', 1, true) then UnityEngine.Object.Destroy(c) end
			end
		end
	end
end

function M:OnInit()
	self.ranked = nil -- 0/1 from the server; nil until the first reply
	self.lobby = nil
	self.panel = nil
	local ok, err = pcall(function()
		local protoc = require 'protoc'
		protoc.new():load(PROTO, 'revival_rankedmode.proto')
	end)
	if not ok then log('proto: ' .. tostring(err)) return end
	PBID2Name[9103] = 'response9103'
	PBID2Name[9104] = 'response9104'
	if g_MsgCallback['response9103'] == nil then
		Net:Register('response9103', M.OnMode)
		Net:Register('response9104', M.OnBattleMode)
	end
	self.lastBattleRanked = 0
	self.timer = Timer.New(function()
		local ok2, err2 = pcall(M.Tick, M)
		if not ok2 then log('tick: ' .. tostring(err2)) end
	end, 0.3, -1, true)
	self.timer:Start()
	log('ready')
end

function M:Reset()
	self.ranked = nil
end

function M:Send(set, ranked)
	local data = require('pb').encode('Protocol.request9103', { set = set, ranked = ranked or 0 })
	Tools.Singleton_Game_Manager_PBNetMgr.Ref():LuaSendMessage(9103, data, nil, false)
end

function M.OnMode(retCode, tb)
	if retCode ~= 0 or tb == nil then return end
	M.ranked = tb.ranked or 0
	log('ranked = ' .. M.ranked)
	pcall(M.RefreshLabel, M)
end

function M.OnBattleMode(retCode, tb)
	if retCode ~= 0 or tb == nil then return end
	M.lastBattleRanked = tb.ranked or 0
	log('battle ' .. tostring(tb.battleId) .. ' ranked = ' .. M.lastBattleRanked)
end

-- result screen banner and deck chooser title
function M:TickTitles()
	local result = findAny(RESULT_NAMES)
	if result ~= nil and self.lastBattleRanked == 1 then
		local box = result.transform:Find('Panel/Bg/Image/Image (1)')
		if box ~= nil then setText(box, 'TextBattleName', T('ranked')) end
	end
	local chooser = findAny(CHOOSER_NAMES)
	if chooser == nil then return end
	if self.chooser ~= chooser or self.chooserTitle == nil then
		-- find its title once per instance: the Text showing the Standard deck chooser title (the top bar in TopFrameRoot)
		self.chooser, self.chooserTitle = chooser, nil
		local std = cfgText(KEY_CHOOSER)
		local ok, arr = pcall(function() return chooser:GetComponentsInChildren(typeof(UnityEngine.UI.Text), true) end)
		if ok and arr ~= nil and std ~= nil then
			for i = 0, arr.Length - 1 do
				local x = arr[i]
				if x.text == std or x.text == T('rankedMode') then self.chooserTitle = x break end
			end
		end
		if self.chooserTitle == nil then
			if not self.chooserMissLogged then log('deck chooser title not found') end
			self.chooserMissLogged = true
			return
		end
		log('deck chooser title found: ' .. self.chooserTitle.name)
	end
	local t = self.chooserTitle
	if tolua.isnull(t) then self.chooserTitle = nil return end
	local want = self.ranked == 1 and T('rankedMode') or cfgText(KEY_CHOOSER)
	if want ~= nil and t.text ~= want then t.text = want end
end

function M:Tick()
	local okT, errT = pcall(M.TickTitles, M)
	if not okT then log('titles: ' .. tostring(errT)) end
	-- lobby: ask once per lobby instance (relogin, other account), keep the title in step
	if self.lobby ~= nil and tolua.isnull(self.lobby) then self.lobby, self.label = nil, nil end
	if self.lobby == nil then
		local lobby = findAny(LOBBY_NAMES)
		if lobby ~= nil then
			self.lobby = lobby
			self:Send(0, 0)
		end
	end
	if self.lobby ~= nil then self:RefreshLabel() end

	-- mode panel
	if self.panel ~= nil and tolua.isnull(self.panel) then self.panel = nil end
	local panel = findAny(PANEL_NAMES)
	if panel == nil then return end
	local grid = panel.transform:Find('Panel/Panel')
	if grid == nil then return end
	if grid:Find(CARD_NAME) == nil then
		self:Patch(panel, grid)
	end
	self:ApplyTexts(grid)
end

-- Ranked card, one scrolling row of four cards
function M:Patch(panel, grid)
	local normal = grid:Find('BtnNormal')
	local pvp = grid:Find('BtnPvp')
	if normal == nil or pvp == nil then return end
	local nrt = normal:GetComponent(typeof(UnityEngine.RectTransform))
	local prt = pvp:GetComponent(typeof(UnityEngine.RectTransform))
	-- keep the grid's cell size and spacing when it has laid the cards out already (the panel may be caught on its first
	-- frame, before the layout pass: then the prefab's values, 352x486 cells 40 apart)
	local step = prt.anchoredPosition.x - nrt.anchoredPosition.x
	local cellW, cellH = nrt.sizeDelta.x, nrt.sizeDelta.y -- the grid writes its cell size here (Rect has no tolua wrap)
	if cellW < 1 or cellH < 1 then cellW, cellH = 352, 486 end
	if step < cellW then step = cellW + 40 end

	local layout = grid:GetComponent(typeof(UnityEngine.UI.LayoutGroup))
	if layout ~= nil then layout.enabled = false end

	local card = UnityEngine.Object.Instantiate(normal.gameObject)
	card.name = CARD_NAME
	card.transform:SetParent(grid, false)
	card.transform:SetSiblingIndex(normal:GetSiblingIndex() + 1)
	stripLang(card.transform)
	stripLang(normal)
	local info = card.transform:Find('BtnInfo')
	if info ~= nil then info.gameObject:SetActive(false) end -- its rules popup belongs to the Standard card

	-- clicks: tell the server, then run the Standard card's own click (C#: lobby type 0, closes the panel)
	local normalBtn = normal:GetComponent(typeof(UnityEngine.UI.Button))
	local cardBtn = card:GetComponent(typeof(UnityEngine.UI.Button))
	cardBtn.onClick:RemoveAllListeners()
	cardBtn.onClick:AddListener(function()
		M.ranked = 1
		M:Send(1, 1)
		M.forwarding = true
		local ok, err = pcall(function() normalBtn.onClick:Invoke() end)
		M.forwarding = false
		if not ok then log('click: ' .. tostring(err)) end
	end)
	normalBtn.onClick:AddListener(function()
		if M.forwarding then return end
		M.ranked = 0
		M:Send(1, 0)
	end)

	-- one row: BtnNormal, Ranked, BtnPvp (Draft), BtnArena (stay tuned), in sibling order
	local grt = grid:GetComponent(typeof(UnityEngine.RectTransform))
	local y = -grt.sizeDelta.y / 2 -- one row, vertically centred like the grid's own layout
	local n = grid.childCount
	local i = 0
	for k = 0, n - 1 do
		local rt = grid:GetChild(k):GetComponent(typeof(UnityEngine.RectTransform))
		if rt ~= nil and rt.gameObject.activeSelf then
			rt.anchorMin = V2(0, 1)
			rt.anchorMax = V2(0, 1)
			rt.pivot = V2(0.5, 0.5)
			rt.sizeDelta = V2(cellW, cellH)
			rt.anchoredPosition = V2(PAD + cellW / 2 + i * step, y)
			i = i + 1
		end
	end
	grt.sizeDelta = V2(PAD * 2 + cellW + (i - 1) * step, grt.sizeDelta.y)

	local view = panel.transform:Find('Panel')
	local sr = panel:GetComponent(typeof(UnityEngine.UI.ScrollRect))
	if sr == nil then sr = panel:AddComponent(typeof(UnityEngine.UI.ScrollRect)) end
	sr.content = grt
	if view ~= nil then sr.viewport = view:GetComponent(typeof(UnityEngine.RectTransform)) end
	sr.horizontal = true
	sr.vertical = false
	sr.horizontalNormalizedPosition = 0
	self.panel = panel
	log('mode panel: ' .. i .. ' cards, step ' .. step .. ', cell ' .. cellW .. 'x' .. cellH)
end

local sprites = {}
local function setPic(tr, path, spritePath)
	local t = tr:Find(path)
	if t == nil then return end
	local spr = sprites[spritePath]
	if spr == nil or tolua.isnull(spr) then
		local ok, s = pcall(function() return Game.Manager.AssetBundleManager.Instance:LuaLoadSprite(spritePath) end)
		if not ok or s == nil or tolua.isnull(s) then return end
		spr = s
		sprites[spritePath] = s
	end
	local img = t:GetComponent(typeof(UnityEngine.UI.Image))
	if img ~= nil and img.sprite ~= spr then img.sprite = spr end
end

-- texts and art are (re)set every tick, so a late language or panel refresh cannot bring the originals back
function M:ApplyTexts(grid)
	local card = grid:Find(CARD_NAME)
	if card ~= nil then
		setText(card, 'Text', T('ranked'))
		setText(card, 'Tips', T('rankedTips'))
		setPic(card, 'Pic', RANKED_PIC)
	end
	local pvp = grid:Find('BtnPvp')
	if pvp ~= nil then setPic(pvp, 'unLockObj/Pic', DRAFT_PIC) end
	local normal = grid:Find('BtnNormal')
	if normal ~= nil then
		setText(normal, 'Text', T('standard'))
		setText(normal, 'Tips', T('standardTips'))
	end
end

-- lobby mode button: our title over the TextMeshPro one while the Standard lobby is shown
function M:RefreshLabel()
	local lobby = self.lobby
	if lobby == nil or tolua.isnull(lobby) then return end
	local btn = lobby.transform:Find('UICanvas/Right/BtnSelectType')
	-- the Standard lobby is shown when its rank view is active (Normal/Pvp/Arena stay active; their views are toggled)
	local normal = lobby.transform:Find('UICanvas/Right/LobbyType/Normal/UI_MainUI_Standard')
	if btn == nil or normal == nil then return end
	local title = child(btn, 'Title')
	local label = btn:Find(LABEL_NAME)
	local show = self.ranked ~= nil and normal.gameObject.activeInHierarchy
	local state = tostring(show) .. '/' .. tostring(self.ranked)
	if state ~= self.labelState then
		self.labelState = state
		log('mode title: shown ' .. state)
	end
	if not show then
		if label ~= nil then label.gameObject:SetActive(false) end
		return
	end
	if label == nil then label = self:MakeLabel(btn, title) end
	if label == nil then return end
	label.gameObject:SetActive(true)
	local str = self.ranked == 1 and T('ranked') or T('standard')
	for _, name in ipairs({ 'Shadow', 'Text' }) do setText(label, name, str) end
end

function M:MakeLabel(btn, title)
	local font
	local ok, t = pcall(function() return self.lobby:GetComponentInChildren(typeof(UnityEngine.UI.Text), true) end)
	if ok and t ~= nil then font = t.font end
	local go = UnityEngine.GameObject.New(LABEL_NAME)
	go.layer = btn.gameObject.layer
	local rt = go:AddComponent(typeof(UnityEngine.RectTransform))
	rt:SetParent(btn, false)
	rt.localScale = Vector3.one
	local trt = title and title:GetComponent(typeof(UnityEngine.RectTransform))
	rt.anchorMin = trt and trt.anchorMin or V2(0.5, 0)
	rt.anchorMax = trt and trt.anchorMax or V2(0.5, 0)
	rt.pivot = trt and trt.pivot or V2(0.5, 0)
	rt.anchoredPosition = V2(trt and trt.anchoredPosition.x or -16, 8)
	rt.sizeDelta = V2(200, 60) -- tall enough for the font's line height (a short box truncates the line to nothing)
	for _, spec in ipairs({ { 'Shadow', 2, -2, Color.New(0.2, 0.1, 0.05, 0.9) }, { 'Text', 0, 0, Color.New(1, 0.96, 0.86, 1) } }) do
		local c = UnityEngine.GameObject.New(spec[1])
		c.layer = go.layer
		local crt = c:AddComponent(typeof(UnityEngine.RectTransform))
		crt:SetParent(rt, false)
		crt.localScale = Vector3.one
		crt.anchorMin = V2(0, 0)
		crt.anchorMax = V2(1, 1)
		crt.offsetMin = V2(spec[2], spec[3])
		crt.offsetMax = V2(spec[2], spec[3])
		local txt = c:AddComponent(typeof(UnityEngine.UI.Text))
		if font ~= nil then txt.font = font end
		txt.fontSize = 24
		txt.alignment = UnityEngine.TextAnchor.MiddleCenter
		txt.color = spec[4]
		txt.raycastTarget = false
	end
	return rt
end

mbox = RankedMode -- Game:AddManager looks the manager up by the file name of its require path ('Socket/mbox')
return RankedMode
