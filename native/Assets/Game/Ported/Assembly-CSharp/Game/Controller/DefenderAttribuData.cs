// Ported from the 2.1 arm64 build (Game.Controller.DefenderAttribuData incl. <>c__DisplayClass8_0, written as the
// lambda it was compiled from). All methods ported, incl. the .ctor field initializers.
// Revival: none needed.
using System.Collections.Generic;
using Game.Model.PVP;

namespace Game.Controller
{
	public class DefenderAttribuData
	{
		public Role Defeneder;

		public string installerCell = "";

		public bool IsCrit;

		public bool IsFxCell;

		public bool hasHpEvent;

		public bool hasShieldEvent;

		public bool hasRageEvent;

		public List<HpData> hpDataList = new List<HpData>();

		public int RageValue;

		public int RageShowValue;

		public HpData GetOrNewHpData(string hurtState)
		{
			HpData hpData = hpDataList.Find((HpData data) => data.hurtState == hurtState);
			if (hpData == null)
			{
				hpData = new HpData();
				hpData.hurtState = hurtState;
				hpDataList.Add(hpData);
			}
			return hpData;
		}
	}
}
