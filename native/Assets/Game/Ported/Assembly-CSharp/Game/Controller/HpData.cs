// Ported from the 2.1 arm64 build (Game.Controller.HpData). Only the .ctor had code (hurtState = "").
// Revival: none needed.
namespace Game.Controller
{
	public class HpData
	{
		public string hurtState = "";

		public bool hasShieldValue;

		public int ShieldValue;

		public int ShieldShowValue;

		public bool hasHpValue;

		public int HpValue;

		public int HpShowValue;
	}
}
