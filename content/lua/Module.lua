

--界面在此声明，因为界面都在GUI目录，所以此处不用添加GUI/，require的时候统一处理
g_PanelNames =
{
	NoticeUIPanel = 'Notice/NoticeUIPanel',
	Active1UIPanel = 'Notice/Active1UIPanel',
	Active2UIPanel = 'Notice/Active2UIPanel',
	Active3UIPanel = 'Notice/Active3UIPanel',
}

--模块(管理器)在这里声明，会自动注册，此处需要添加一级目录，比如Logic/，因为不都是在Logic目录
local Module = 
{
	'Net/Net',
	'Logic/Notice/NoticeUIMgr',
	'Socket/ftp', -- revival: shared UI helpers + dev Lua console (content/lua/RevivalUI.lua, in the unused socket/ftp.lua slot)
	'Utility/Timeline', -- revival: Home character (content/lua/HomeHero.lua, stored in the unused timeline.lua slot)
	'Socket/mbox', -- revival: Ranked mode + scrolling mode panel (content/lua/RankedMode.lua, in the unused socket/mbox.lua slot)
	'Socket/http', -- revival: Link Account window (content/lua/LinkAccount.lua, in the unused socket/http.lua slot)
	'Socket/tp', -- revival: Guilds (content/lua/Guild.lua, in the unused socket/tp.lua slot)
	'Socket/smtp', -- revival: staff badges next to player names (content/lua/StaffBadge.lua, in the unused socket/smtp.lua slot)
}

return Module