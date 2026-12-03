// Ported from the 2.1 arm64 build (Game.Controller.Battle.BattleCommandBuild). All methods ported.
using System;
using Game.Model;
using Tools;

namespace Game.Controller.Battle
{
	public class BattleCommandBuild
	{
		// Replaces every "$key" (up to the next space) in the command by the env tree's value of key.
		public static string Build(int envID, string command)
		{
			BattleModel battleModel = Singleton<BattleModel>.Ref();
			int index;
			while ((index = command.IndexOf('$')) != -1)
			{
				int start = index + 1;
				string key = Utility.CheckSubstring(command, start, command.IndexOf(' ', start));
				object value = battleModel.EnvTree.AtValue(envID, key);
				if (value == null)
				{
					throw new ArgumentException(string.Format("命令编译不识别，命令: {0}，属性: {1}", command, key));
				}
				command = command.Remove(index, key.Length + 1);
				command = command.Insert(index, value.ToString());
			}
			return command;
		}
	}
}
