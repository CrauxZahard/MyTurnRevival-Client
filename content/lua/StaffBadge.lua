-- revival: staff badges next to player names (developer, moderator, tester, official), without a client (APK) change.
--
-- The server decides by account id who wears a badge (server/src/names.ts) and appends an invisible mark to that player's
-- name in everything it sends: U+2063 (invisible separator) + one zero-width role character. Players cannot type it (the server
-- removes these characters from chosen names), so the mark only ever comes from the server.
-- This module finds Texts that carry the mark, removes it, and on the game's name label (UI_Common_PlayerName_Prefab: NickName
-- Text + BattlePassIcon + FriendAttentionIcon + OfficialIcon in a HorizontalLayoutGroup) switches on the OfficialIcon, tinted
-- per role. In other texts (a "Name: message" line) the mark is only removed.
--
-- When: from LateUpdate (LateUpdateBeat), i.e. after the game's own Update/LateUpdate work and before the frame is drawn, so a
-- label is fixed before it is ever shown: on every frame in which the UI root's child count changed (a layer opened or closed),
-- otherwise every SCAN_EVERY frames (names filled in later, list items reused while scrolling). Labels already handled are
-- checked on the same schedule: if the game sets a new name, the label is handled again or put back.
--
-- How it gets into the game: cdn/build.py stores this file in the slot of the unused LuaSocket script socket/smtp.lua
-- (LUA_SLOTS), our Module.lua adds 'Socket/smtp' to the managers, so Game:AddManager loads it at boot and calls OnInit.

StaffBadge = StaffBadge or {}
local M = StaffBadge

local MARK = '\226\129\163' -- U+2063
local ROLE_OF = {
	['\226\128\139'] = 'developer', -- U+200B
	['\226\128\140'] = 'moderator', -- U+200C
	['\226\128\141'] = 'tester', -- U+200D
	['\226\129\160'] = 'official', -- U+2060
}
-- tint of the gold Official icon per role (multiplies the sprite's colours, so gold can only turn greener or darker: moderator
-- comes out green, tester bronze; own icons per role need new sprites)
local TINT = {
	developer = { 1, 1, 1, 1 },
	official = { 1, 1, 1, 1 },
	moderator = { 0.55, 0.85, 1, 1 },
	tester = { 0.9, 0.62, 0.48, 1 }, -- bronze
}
local SCAN_EVERY = 6

local function log(msg)
	pcall(Debugger.Log, '[StaffBadge] ' .. tostring(msg))
end

-- text without marks, and the role of a mark at its very end (nil when there is none there)
local function parse(s)
	local role
	local clean = string.gsub(s, MARK .. '(...)', function(ch)
		return ''
	end)
	local tail = string.sub(s, -6)
	if string.sub(tail, 1, 3) == MARK then role = ROLE_OF[string.sub(tail, 4, 6)] end
	return clean, role
end

function M:OnInit()
	self.frame = 0
	self.rootCount = -1
	self.done = {} -- Text -> { shown = text we set, icon = OfficialIcon transform or nil, prevActive, prevColor }
	self.handle = LateUpdateBeat:CreateListener(M.Late, M)
	LateUpdateBeat:AddListener(self.handle)
	log('ready')
end

function M:Root()
	if self.root ~= nil and not tolua.isnull(self.root) then return self.root end
	local ok, r = pcall(function() return Game.UI.UIMgr.LayerManager.GetInstance():GetRootCanvas() end)
	self.root = ok and r or nil
	return self.root
end

function M:Late()
	self.frame = self.frame + 1
	local root = self:Root()
	local n = (root ~= nil and not tolua.isnull(root)) and root.childCount or -1
	if n == self.rootCount and self.frame % SCAN_EVERY ~= 0 then return end
	self.rootCount = n
	local t0 = os.clock()
	local ok, err = pcall(M.Scan, M)
	self.scans = (self.scans or 0) + 1
	self.scanTime = (self.scanTime or 0) + (os.clock() - t0)
	if self.scans == 200 then log(string.format('200 scans, %.2f ms each on average', self.scanTime * 5)) end
	if not ok and not self.errLogged then
		self.errLogged = true
		log('scan: ' .. tostring(err))
	end
end

function M:Scan()
	-- labels handled before: still ours, changed by the game, or gone
	for t, e in pairs(self.done) do
		if tolua.isnull(t) then
			self.done[t] = nil
		else
			local s = t.text
			if s ~= e.shown then
				self:Undo(t, e)
				self.done[t] = nil
			else
				if e.icon ~= nil and not tolua.isnull(e.icon) and not e.icon.gameObject.activeSelf then
					e.icon.gameObject:SetActive(true) -- the game refreshed the label's icons without a new name
				end
				-- the row's text was set again (its padding is the game's again): pad it once more. Only while the label still sits
				-- in that row: list rows are recycled (e.g. after a delete), and a label that moved on kept re-padding its old
				-- row, which the row's own label padded too (the reply grew every scan)
				if e.content ~= nil and not tolua.isnull(e.content) and e.content.text ~= e.padded then
					if t.transform:IsChildOf(e.content.transform) then self:Pad(e) else e.content = nil end
				end
			end
		end
	end
	local arr = UnityEngine.Object.FindObjectsOfType(typeof(UnityEngine.UI.Text))
	for i = 0, arr.Length - 1 do
		local t = arr[i]
		local s = t.text
		if s ~= nil and string.find(s, MARK, 1, true) then self:Apply(t, s) end
	end
end

function M:Apply(t, s)
	local clean, role = parse(s)
	local e = { shown = clean }
	t.text = clean
	if role ~= nil then
		local parent = t.transform.parent
		local icon = parent ~= nil and parent:Find('OfficialIcon') or nil
		if icon ~= nil and string.sub(t.name, 1, 8) == 'NickName' then
			local img = icon:GetComponent(typeof(UnityEngine.UI.Image))
			e.icon = icon
			e.prevActive = icon.gameObject.activeSelf
			if img ~= nil then
				e.img = img
				e.prevColor = img.color
				local c = TINT[role] or TINT.official
				img.color = Color.New(c[1], c[2], c[3], c[4])
			end
			icon.gameObject:SetActive(true)
			local ok, err = pcall(M.FindContent, M, t, e)
			if not ok then log('pad: ' .. tostring(err)) end
		end
	end
	self.done[t] = e
end

-- Circle replies (UIFriendGroupMomentReplyItem) lay the name label over the reply text and keep room for it with an invisible
-- copy of the name: '<color=#421B0A00>Bob448      </color>：Nice!' (alpha 00; the spaces stand for the label's icons, counted
-- when the row was built, GetNameEmptySpace). The badge icon comes on later, so it covered '：Nice!'. Find the row's text with a
-- transparent block holding this label's name and add spaces inside it as wide as the icon. "@name" replies have a second
-- block for the other name; the one that matches is padded.
local function findBlock(s, name)
	local from = 1
	while true do
		local i, j, inner = string.find(s, '<color=#%x%x%x%x%x%x00>(.-)</color>', from)
		if i == nil then return nil end
		local clean = parse(inner)
		if string.gsub(clean, '%s+$', '') == name then return j - #'</color>' end -- insert before '</color>'
		from = j + 1
	end
end

function M:FindContent(t, e)
	local name = e.shown
	local tr = t.transform
	for _ = 1, 4 do
		tr = tr.parent
		if tr == nil then return end
		local texts = tr:GetComponentsInChildren(typeof(UnityEngine.UI.Text), true)
		for i = 0, texts.Length - 1 do
			local c = texts[i]
			-- only the reply row this label belongs to (its name labels sit under the row's text object): the post's own author
			-- label is near the same rows, and two labels padding one text re-padded it forever (a staff member replying under
			-- their own post: the reply grew by the icon's spaces every scan)
			if c ~= t and c.text ~= nil and t.transform:IsChildOf(c.transform) and findBlock(parse(c.text), name) ~= nil then
				local icon = e.icon:GetComponent(typeof(UnityEngine.RectTransform))
				local scale = c.transform.lossyScale.x
				local width = (icon.sizeDelta.x + 4) * icon.lossyScale.x / (scale ~= 0 and scale or 1)
				local base = c.text
				c.text = 'a' .. string.rep(' ', 20) .. 'a'
				local w20 = c.preferredWidth
				c.text = 'aa'
				local per = (w20 - c.preferredWidth) / 20
				c.text = base
				if per <= 0 then return end
				e.content = c
				e.name = name
				e.extra = string.rep(' ', math.ceil(width / per))
				self:Pad(e)
				return
			end
		end
	end
end

function M:Pad(e)
	-- a safety net: the game sets a row's text a few times at most; more means something else keeps changing it
	e.pads = (e.pads or 0) + 1
	if e.pads > 20 then e.content = nil return end
	local s = parse(e.content.text) -- marks out first, so the scan does not rewrite (and re-pad) this text
	local at = findBlock(s, e.name)
	if at == nil then e.padded = s return end
	e.unpadded = s
	e.padded = string.sub(s, 1, at) .. e.extra .. string.sub(s, at + 1)
	e.content.text = e.padded
end

function M:Undo(t, e)
	if e.icon ~= nil and not tolua.isnull(e.icon) then
		e.icon.gameObject:SetActive(e.prevActive == true)
		if e.img ~= nil and not tolua.isnull(e.img) and e.prevColor ~= nil then e.img.color = e.prevColor end
	end
	if e.content ~= nil and not tolua.isnull(e.content) and e.content.text == e.padded and e.unpadded ~= nil then
		e.content.text = e.unpadded
	end
	-- a new text with a mark is handled by the scan right after this
end

smtp = StaffBadge -- Game:AddManager looks the manager up by the file name of its require path ('Socket/smtp')
return StaffBadge
