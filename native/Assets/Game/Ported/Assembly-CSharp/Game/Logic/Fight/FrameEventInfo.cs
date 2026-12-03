// Ported from the 2.1 arm64 build (Game.Logic.Fight.FrameEventInfo). All methods ported (Play is empty in the original),
// incl. the .ctor field initializers.
// Revival: none needed.
using Game.Model.PVP;

namespace Game.Logic.Fight
{
	public class FrameEventInfo
	{
		public Role defender;

		public FrameEvent attribEvent;

		public int DefendTeamIndex = int.MaxValue;

		public int Skillid;

		public string SkillUid = "";

		public virtual void Play()
		{
		}
	}
}
