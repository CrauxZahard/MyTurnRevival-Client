// Ported from the 2.1 arm64 build (BattleCommandTemp). All methods ported, incl. the .cctor initializers.
using System.Collections.Generic;
using System.Runtime.InteropServices;

public class BattleCommandTemp
{
	[StructLayout(LayoutKind.Sequential, Size = 24)]
	public struct SkillInfo
	{
		public int ID;

		public string Set;

		public string Behavior;
	}

	public struct SlotInfo
	{
		public int SlotID;

		public string RoleID;

		public List<SkillInfo> Commands;
	}

	public static Dictionary<int, string[]> s_Commands = new Dictionary<int, string[]>();

	private static List<string> s_RoleIDs = new List<string>();

	private static Dictionary<string, List<int>> s_RoleCommands = new Dictionary<string, List<int>>();

	public static void Init(List<SlotInfo> slotInfos)
	{
		s_RoleIDs.Clear();
		s_Commands.Clear();
		s_RoleCommands.Clear();
		for (int i = 0; i < slotInfos.Count; i++)
		{
			SlotInfo slotInfo = slotInfos[i];
			string roleID = slotInfo.RoleID;
			List<SkillInfo> commands = slotInfo.Commands;
			if (s_RoleIDs.IndexOf(roleID) == -1)
			{
				s_RoleIDs.Add(roleID);
			}
			if (!s_RoleCommands.ContainsKey(roleID))
			{
				s_RoleCommands.Add(roleID, new List<int>());
			}
			for (int j = 0; j != commands.Count; j++)
			{
				if (!s_Commands.ContainsKey(commands[j].ID))
				{
					s_Commands.Add(commands[j].ID, new string[2]
					{
						commands[j].Set,
						commands[j].Behavior
					});
					s_RoleCommands[roleID].Add(commands[j].ID);
				}
			}
		}
	}

	public static string[] GetHeroIds()
	{
		return s_RoleIDs.ToArray();
	}

	public static int[] GetHeroSkills(string heroID)
	{
		return s_RoleCommands[heroID].ToArray();
	}
}
