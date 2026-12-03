// Ported from the 2.1 arm64 build (Game.Model.Parameter). All methods ported. Revival: none needed.
namespace Game.Model
{
	public class Parameter : Number
	{
		public string Name { get; private set; }

		public override string ToString()
		{
			return Name + "[" + base.ToString() + "]";
		}

		public Parameter(string aName)
			: base(0f)
		{
			Name = aName;
		}
	}
}
