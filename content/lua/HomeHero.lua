-- revival: Home character. Our own feature (no original build has it): the lobby shows a hero painting next to the tavern
-- UI, and the player picks the hero and an owned skin. Stored on the server (server/src/homehero.ts, messages 9101/9102).
--
-- How it gets into the game without C# changes: cdn/build.py stores this file in the slot of the unused 2.1 script
-- utility/timeline.lua (LUA_SLOTS), and our Module.lua adds 'Utility/Timeline' to the managers, so Game:AddManager loads
-- it at boot and calls OnInit (which registers the two response handlers). A timer looks for the lobby layer
-- (UI_Lobby_Main_Prefab) and adds the painting to each new lobby instance. All Unity access goes through the tolua wraps
-- the 2.1 client ships (GameObject, RectTransform, RawImage, Image, Button, Text, ScrollRect, Mask, AssetBundleManager.LuaLoadTexture/Sprite).
--
-- Messages (ids 9100-9199 are revival-only; the C# dispatcher passes every frame to Net:ProcessMsg): the schema is
-- registered here with protoc, and PBID2Name gets the two response ids.

HomeHero = HomeHero or {}
local M = HomeHero

local LOBBY_NAMES = { 'UI_Lobby_Main_Prefab(Clone)', 'UI_Lobby_Main_Prefab' }
local VIEW_NAME = 'RevivalHomeHero'
local PICKER_NAME = 'RevivalHomeHeroPicker'
-- lobby layout (canvas units; the lobby is 720 high): the painting stands on the floor between the left buttons and the
-- right panel. The texture is the whole 1024x1024 CharL painting (feet at the bottom edge).
local HERO_SIZE = 680
local HERO_X = -110
local HERO_Y = -8
local HERO_X_PICKING = -330 -- moved left while the picker covers the right side
-- idle "squish" like the heroes on the battle board: a slow breathing scale, anchored at the feet (pivot bottom centre)
local SQUISH_PERIOD = 2.6  -- seconds per breath
local SQUISH_Y = 0.015     -- up to 1.5 % taller ...
local SQUISH_X = 0.010     -- ... and 1 % narrower at the top of the breath
-- The game has its own home character: the favourite hero (Profile > set favourite) in the lobby's Portrait image. Our painting
-- and picker are switched off (kept for now); the squish goes onto that native Portrait instead.
local CUSTOM_VIEW = false
local NATIVE_PORTRAIT = 'UICanvas/Middle/Mode/Normal/Portrait'
local TEXTS = {
	title = 'Home Character',
	button = 'Character',
	ok = 'OK',
	heroes = 'Heroes',
	skins = 'Skins',
}

local PROTO = [[
syntax = "proto3";
package Protocol;
message HomeHeroSkin { int32 skinId = 1; string nameKey = 2; string tex = 3; }
message HomeHeroOwned { int32 heroId = 1; string nameKey = 2; repeated HomeHeroSkin skins = 3; }
message request9101 { int32 reserved = 1; }
message response9101 { int32 heroId = 1; int32 skinId = 2; repeated HomeHeroOwned heroes = 3; }
message request9102 { int32 heroId = 1; int32 skinId = 2; }
message response9102 { int32 heroId = 1; int32 skinId = 2; int32 ok = 3; }
]]

local function log(msg)
	pcall(Debugger.Log, '[HomeHero] ' .. tostring(msg))
end

local function V2(x, y) return Vector2.New(x, y) end

local function lang(key, fallback)
	if key == nil or key == '' then return fallback or '' end
	local ok, s = pcall(Game.Manager.LanguageMgr.Language, key)
	if ok and s ~= nil and s ~= '' and s ~= key then return s end
	return fallback or key
end

local function loadTexture(path)
	if path == nil or path == '' then return nil end
	local ok, tex = pcall(function() return Game.Manager.AssetBundleManager.Instance:LuaLoadTexture(path) end)
	if ok and tex ~= nil and not tolua.isnull(tex) then return tex end
	log('no texture ' .. tostring(path) .. ' ' .. tostring(tex))
	return nil
end

local function loadSprite(path)
	local ok, spr = pcall(function() return Game.Manager.AssetBundleManager.Instance:LuaLoadSprite(path) end)
	if ok and spr ~= nil and not tolua.isnull(spr) then return spr end
	return nil
end

-- CharM bust (256x256) of the same skin, for the picker thumbnails
local function iconPath(tex)
	return (string.gsub(tex or '', 'SglPic_CharL/SglPic_CharL_Multiple', 'SglPic_CharM/SglPic_CharM_Multiple'))
end

-- UI building helpers -------------------------------------------------------------------------------------------------

local function newRect(name, parent, layer)
	local go = UnityEngine.GameObject.New(name)
	go.layer = layer
	local rt = go:AddComponent(typeof(UnityEngine.RectTransform))
	rt:SetParent(parent, false)
	rt.localScale = Vector3.one
	return go, rt
end

local function place(rt, ax, ay, px, py, x, y, w, h)
	rt.anchorMin = V2(ax, ay)
	rt.anchorMax = V2(ax, ay)
	rt.pivot = V2(px, py)
	rt.anchoredPosition = V2(x, y)
	rt.sizeDelta = V2(w, h)
end

local function stretch(rt)
	rt.anchorMin = V2(0, 0)
	rt.anchorMax = V2(1, 1)
	rt.pivot = V2(0.5, 0.5)
	rt.offsetMin = V2(0, 0)
	rt.offsetMax = V2(0, 0)
end

local function addImage(go, sprite, color)
	local img = go:AddComponent(typeof(UnityEngine.UI.Image))
	if sprite ~= nil then img.sprite = sprite end
	if color ~= nil then img.color = color end
	return img
end

local function addButton(go, graphic, fn)
	local btn = go:AddComponent(typeof(UnityEngine.UI.Button))
	btn.targetGraphic = graphic
	btn.onClick:AddListener(function()
		pcall(Game.Manager.AudioMgr.PlayEffect, _emCommonSoundType and _emCommonSoundType.Btn003 or 3)
		local ok, err = pcall(fn)
		if not ok then log('click: ' .. tostring(err)) end
	end)
	return btn
end

function M:AddText(parent, layer, str, size, color, ax, ay, x, y, w, h, anchor)
	local go, rt = newRect('Text', parent, layer)
	place(rt, ax, ay, 0.5, 0.5, x, y, w, h)
	local t = go:AddComponent(typeof(UnityEngine.UI.Text))
	if self.font ~= nil then t.font = self.font end
	t.fontSize = size
	t.color = color or Color.New(1, 1, 1, 1)
	t.alignment = anchor or UnityEngine.TextAnchor.MiddleCenter
	t.raycastTarget = false
	t.text = str
	return t
end

-- Manager -------------------------------------------------------------------------------------------------------------

function M:OnInit()
	self.lobby = nil
	self.view = nil
	self.data = nil      -- response9101: current choice + owned heroes
	self.saved = nil     -- {heroId, skinId} as stored on the server
	self.shown = nil     -- {heroId, skinId} on screen (differs from saved while picking)
	self.picker = nil
	local ok, err = pcall(function()
		local protoc = require 'protoc'
		protoc.new():load(PROTO, 'revival_homehero.proto')
	end)
	if not ok then log('proto: ' .. tostring(err)) return end
	PBID2Name[9101] = 'response9101'
	PBID2Name[9102] = 'response9102'
	if g_MsgCallback['response9101'] == nil then
		Net:Register('response9101', M.OnGet)
		Net:Register('response9102', M.OnSet)
	end
	self.timer = Timer.New(function()
		local ok2, err2 = pcall(M.Tick, M)
		if not ok2 then log('tick: ' .. tostring(err2)) end
	end, 0.5, -1, true)
	self.timer:Start()
	-- ~50 times a second: the idle squish (one scale write on one RectTransform). Same Timer as above (UpdateBeat, unscaled),
	-- guarded and logged: an error inside a beat listener would otherwise silently stop it.
	local t0 = Time.realtimeSinceStartup
	self.squish = Timer.New(function()
		local ok3, err3 = pcall(function()
			local rt = M.viewRT
			if rt == nil or tolua.isnull(rt) then return end
			local s = math.sin((Time.realtimeSinceStartup - t0) * (2 * math.pi / SQUISH_PERIOD))
			local b = M.viewBase or Vector3.one
			rt.localScale = Vector3.New(b.x * (1 - SQUISH_X * s), b.y * (1 + SQUISH_Y * s), b.z)
			if not M.squishLogged then M.squishLogged = true log('squish running') end
		end)
		if not ok3 and not M.squishErr then M.squishErr = true log('squish: ' .. tostring(err3)) end
	end, 0.02, -1, true)
	self.squish:Start()
	log('ready')
end

function M:Reset()
	self.data = nil
	self.saved = nil
end

function M:Send(name, tb)
	local data = require('pb').encode('Protocol.' .. name, tb or {})
	local id = tonumber(string.sub(name, #'request' + 1))
	-- no loading overlay: the lobby must not flicker for this
	Tools.Singleton_Game_Manager_PBNetMgr.Ref():LuaSendMessage(id, data, nil, false)
end

local function findLobby()
	for _, n in ipairs(LOBBY_NAMES) do
		local go = UnityEngine.GameObject.Find(n)
		if go ~= nil then return go end
	end
	return nil
end

function M:Tick()
	if self.lobby ~= nil and tolua.isnull(self.lobby) then
		self.lobby, self.view, self.picker = nil, nil, nil
	end
	if self.lobby == nil then
		local lobby = findLobby()
		if lobby == nil then return end
		self.lobby = lobby
		log('lobby found: ' .. lobby.name)
		if CUSTOM_VIEW then self:Send('request9101', {}) end -- every new lobby instance asks again (relogin, other account)
	end
	if not CUSTOM_VIEW then
		if self.viewRT == nil or tolua.isnull(self.viewRT) then self:AttachNative() end
		return
	end
	if self.view == nil or tolua.isnull(self.view) then
		self:BuildView()
	end
end

-- the lobby's own favourite-hero Portrait gets the squish: pivot moved to the bottom centre (the feet) without moving the picture
function M:AttachNative()
	local t = self.lobby.transform:Find(NATIVE_PORTRAIT)
	if t == nil then return end
	local rt = t:GetComponent(typeof(UnityEngine.RectTransform))
	if rt == nil then return end
	-- tolua's Rect has width/height but no size; sizeDelta as a fallback (equal to the size for unstretched anchors)
	local ok, size = pcall(function() local r = rt.rect return V2(r.width, r.height) end)
	if not ok or size == nil then size = rt.sizeDelta end
	local old = rt.pivot
	local np = V2(0.5, 0)
	local d = V2((np.x - old.x) * size.x * rt.localScale.x, (np.y - old.y) * size.y * rt.localScale.y)
	rt.pivot = np
	rt.anchoredPosition = V2(rt.anchoredPosition.x + d.x, rt.anchoredPosition.y + d.y)
	self.viewBase = rt.localScale
	self.viewRT = rt
	log('squish on the lobby Portrait')
end

function M:BuildView()
	local lobby = self.lobby
	local layer = lobby.layer
	local tr = lobby.transform
	local old = tr:Find(VIEW_NAME)
	if old ~= nil then UnityEngine.Object.Destroy(old.gameObject) end
	-- font: borrow the one the lobby's own texts use
	if self.font == nil then
		local ok, t = pcall(function() return lobby:GetComponentInChildren(typeof(UnityEngine.UI.Text), true) end)
		if ok and t ~= nil then self.font = t.font end
	end

	local go, rt = newRect(VIEW_NAME, tr, layer)
	rt:SetSiblingIndex(1) -- right above Background, below the effects and the UI canvas
	place(rt, 0.5, 0, 0.5, 0, HERO_X, HERO_Y, HERO_SIZE, HERO_SIZE)
	local raw = go:AddComponent(typeof(UnityEngine.UI.RawImage))
	raw.raycastTarget = false
	raw.color = Color.New(1, 1, 1, 0) -- invisible until the texture is set
	self.view, self.viewRT, self.raw = go, rt, raw

	local ui = tr:Find('UICanvas')
	if ui ~= nil then
		for _, n in ipairs({ VIEW_NAME .. 'Btn', VIEW_NAME .. 'Hit' }) do
			local o = ui:Find(n)
			if o ~= nil then UnityEngine.Object.Destroy(o.gameObject) end
		end
		-- tapping the hero's body opens the picker. Only UICanvas takes taps (the lobby root has no raycaster), so the
		-- transparent tap area lives there, right after Content/Middle (full-screen, they would cover it) and below the
		-- Left/Right/Top buttons.
		local hit, hrt = newRect(VIEW_NAME .. 'Hit', ui, layer)
		local middle = ui:Find('Middle')
		if middle ~= nil then hrt:SetSiblingIndex(middle:GetSiblingIndex() + 1) else hrt:SetAsFirstSibling() end
		place(hrt, 0.5, 0, 0.5, 0, HERO_X, HERO_Y + 20, 260, 500)
		addButton(hit, addImage(hit, nil, Color.New(1, 1, 1, 0)), function() M:OpenPicker() end)
		self.hit = hit

		-- explicit button, on the floor between the task button and the battle buttons
		local b, brt = newRect(VIEW_NAME .. 'Btn', ui, layer)
		place(brt, 0.5, 0, 0.5, 0, -40, 14, 156, 56)
		local img = addImage(b, loadSprite('Assets/HotRes/UI/UI_Common/UI_Common_Window/UI_Common_NewBTN1.png'),
			nil)
		addButton(b, img, function() M:OpenPicker() end)
		self:AddText(brt, layer, TEXTS.button, 22, Color.New(1, 0.95, 0.85, 1), 0.5, 0.5, 0, 2, 150, 50)
		self.button = b
	end
	self:Show(self.shown)
end

-- shows {heroId, skinId}; nil = hide
function M:Show(sel)
	self.shown = sel
	if self.raw == nil or tolua.isnull(self.raw) then return end
	local skin = sel and self:FindSkin(sel.heroId, sel.skinId)
	local tex = skin and loadTexture(skin.tex)
	if tex == nil then
		self.raw.color = Color.New(1, 1, 1, 0)
		return
	end
	self.raw.texture = tex
	self.raw.color = Color.New(1, 1, 1, 1)
end

function M:FindHero(heroId)
	if self.data == nil then return nil end
	for _, h in ipairs(self.data.heroes or {}) do
		if h.heroId == heroId then return h end
	end
	return nil
end

function M:FindSkin(heroId, skinId)
	local h = self:FindHero(heroId)
	if h == nil then return nil end
	for _, s in ipairs(h.skins or {}) do
		if s.skinId == skinId then return s end
	end
	return nil
end

function M.OnGet(retCode, tb)
	if retCode ~= 0 or tb == nil then return end
	M.data = tb
	M.saved = { heroId = tb.heroId or 0, skinId = tb.skinId or 0 }
	log('home hero ' .. M.saved.heroId .. '/' .. M.saved.skinId .. ', ' .. #(tb.heroes or {}) .. ' heroes')
	if M.picker == nil then M:Show(M.saved) end
end

function M.OnSet(retCode, tb)
	if retCode ~= 0 or tb == nil then return end
	-- the reply always carries what the server has stored (the old choice when it refused the new one)
	if (tb.ok or 0) ~= 1 then log('choice refused') end
	M.saved = { heroId = tb.heroId or 0, skinId = tb.skinId or 0 }
	if M.picker == nil then M:Show(M.saved) end
end

-- Picker ----------------------------------------------------------------------------------------------------------------

function M:ClosePicker(save)
	if self.picker ~= nil and not tolua.isnull(self.picker) then
		UnityEngine.Object.Destroy(self.picker)
	end
	self.picker = nil
	if self.viewRT ~= nil and not tolua.isnull(self.viewRT) then
		self.viewRT.anchoredPosition = V2(HERO_X, HERO_Y)
	end
	if save and self.shown ~= nil and (self.saved == nil or self.shown.heroId ~= self.saved.heroId
			or self.shown.skinId ~= self.saved.skinId) then
		self:Send('request9102', { heroId = self.shown.heroId, skinId = self.shown.skinId })
		self.saved = { heroId = self.shown.heroId, skinId = self.shown.skinId } -- the reply corrects it if refused
	else
		self:Show(self.saved)
	end
end

-- horizontal scrolling strip of thumbnails; returns the content transform
function M:Strip(parent, layer, y)
	local vp, vrt = newRect('Strip', parent, layer)
	place(vrt, 0.5, 1, 0.5, 1, 0, y, 680, 112)
	local mimg = addImage(vp, nil, Color.New(0.35, 0.2, 0.1, 0.25))
	local mask = vp:AddComponent(typeof(UnityEngine.UI.Mask))
	mask.showMaskGraphic = true
	local content, crt = newRect('Content', vrt, layer)
	crt.anchorMin = V2(0, 0)
	crt.anchorMax = V2(0, 1)
	crt.pivot = V2(0, 0.5)
	crt.anchoredPosition = V2(0, 0)
	crt.sizeDelta = V2(680, 0)
	local sr = vp:AddComponent(typeof(UnityEngine.UI.ScrollRect))
	sr.content = crt
	sr.viewport = vrt
	sr.horizontal = true
	sr.vertical = false
	return crt, sr, mimg
end

function M:Thumb(content, layer, index, tex, selected, fn)
	local x = 6 + index * 106
	local frame, frt = newRect('Item' .. index, content, layer)
	place(frt, 0, 0.5, 0, 0.5, x, 0, 100, 100)
	local fimg = addImage(frame, nil, selected and Color.New(1, 0.78, 0.2, 1) or Color.New(0.45, 0.28, 0.15, 1))
	addButton(frame, fimg, fn)
	local pic, prt = newRect('Pic', frt, layer)
	place(prt, 0.5, 0.5, 0.5, 0.5, 0, 0, 92, 92)
	local raw = pic:AddComponent(typeof(UnityEngine.UI.RawImage))
	raw.raycastTarget = false
	if tex ~= nil then raw.texture = tex else raw.color = Color.New(0, 0, 0, 0.3) end
	content.sizeDelta = V2(math.max(680, x + 106), 0)
end

function M:OpenPicker()
	if self.data == nil then
		self:Send('request9101', {})
		return
	end
	if self.picker ~= nil and not tolua.isnull(self.picker) then return end
	local ui = self.lobby and self.lobby.transform:Find('UICanvas')
	if ui == nil then return end
	local layer = self.lobby.layer
	local sel = self.shown or self.saved or { heroId = 0, skinId = 0 }
	if self:FindSkin(sel.heroId, sel.skinId) == nil then
		local h = (self.data.heroes or {})[1]
		if h == nil then return end
		sel = { heroId = h.heroId, skinId = h.skins[1].skinId }
	end

	local root, rrt = newRect(PICKER_NAME, ui, layer)
	stretch(rrt)
	rrt:SetAsLastSibling()
	self.picker = root
	-- dim background: a tap outside the panel cancels
	local dim = addImage(root, nil, Color.New(0, 0, 0, 0.45))
	addButton(root, dim, function() M:ClosePicker(false) end)

	local panel, prt = newRect('Panel', rrt, layer)
	place(prt, 1, 0.5, 1, 0.5, -24, -10, 748, 448)
	addImage(panel, loadSprite('Assets/HotRes/UI/UI_Common/UI_Common_Popup01.png'), nil)
	-- the panel itself swallows taps (its Image is a raycast target), so they don't reach the dim layer

	local brown = Color.New(0.42, 0.24, 0.12, 1)
	self:AddText(prt, layer, TEXTS.title, 30, brown, 0.5, 1, 0, -40, 600, 64)
	self.pickName = self:AddText(prt, layer, '', 24, brown, 0.5, 1, 0, -340, 680, 52)

	local close, crt = newRect('Close', prt, layer)
	place(crt, 1, 1, 0.5, 0.5, -16, -16, 74, 63)
	addButton(close, addImage(close, loadSprite('Assets/HotRes/UI/UI_Common/UI_Common_Window/UI_Common_NewCloseBTN.png'), nil),
		function() M:ClosePicker(false) end)

	local ok, ort = newRect('OK', prt, layer)
	place(ort, 0.5, 0, 0.5, 0, 0, 18, 213, 70)
	addButton(ok, addImage(ok, loadSprite('Assets/HotRes/UI/UI_Common/UI_Common_Window/UI_Common_YellowBTN.png'), nil),
		function() M:ClosePicker(true) end)
	self:AddText(ort, layer, TEXTS.ok, 28, Color.New(0.45, 0.2, 0.05, 1), 0.5, 0.5, 0, 3, 200, 60)

	self.heroStrip = self:Strip(prt, layer, -72)
	self.skinStrip = self:Strip(prt, layer, -200)
	self.pickLayer = layer
	self.viewRT.anchoredPosition = V2(HERO_X_PICKING, HERO_Y)
	self:Pick(sel.heroId, sel.skinId)
end

local function clear(content)
	for i = content.childCount - 1, 0, -1 do
		UnityEngine.Object.Destroy(content:GetChild(i).gameObject)
	end
end

-- selects hero + skin in the picker and previews it on the lobby
function M:Pick(heroId, skinId)
	local hero = self:FindHero(heroId)
	if hero == nil then return end
	if self:FindSkin(heroId, skinId) == nil then skinId = hero.skins[1].skinId end
	self:Show({ heroId = heroId, skinId = skinId })
	local layer = self.pickLayer
	clear(self.heroStrip)
	for i, h in ipairs(self.data.heroes or {}) do
		local first = h.skins[1]
		-- a hero's thumbnail shows the skin it would wear: the current one for the selected hero, else its first skin
		local s = (h.heroId == heroId) and self:FindSkin(heroId, skinId) or first
		self:Thumb(self.heroStrip, layer, i - 1, loadTexture(iconPath(s.tex)), h.heroId == heroId, function()
			if h.heroId ~= heroId then M:Pick(h.heroId, first.skinId) end
		end)
	end
	clear(self.skinStrip)
	for i, s in ipairs(hero.skins or {}) do
		self:Thumb(self.skinStrip, layer, i - 1, loadTexture(iconPath(s.tex)), s.skinId == skinId, function()
			M:Pick(heroId, s.skinId)
		end)
	end
	local skin = self:FindSkin(heroId, skinId)
	local name = lang(hero.nameKey, '')
	local sname = skin and lang(skin.nameKey, '') or ''
	if sname ~= '' and sname ~= name then name = name .. '  -  ' .. sname end
	self.pickName.text = name
end

Timeline = HomeHero -- Game:AddManager looks the manager up by the file name of its require path ('Utility/Timeline')
return HomeHero
