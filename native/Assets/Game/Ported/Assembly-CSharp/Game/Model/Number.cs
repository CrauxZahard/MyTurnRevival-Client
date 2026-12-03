// Ported from the 2.1 arm64 build (Game.Model.Number). All methods ported. Revival: none needed.
namespace Game.Model
{
	public class Number : IValue
	{
		private float m_Value;

		public float Value
		{
			get
			{
				return m_Value;
			}
			set
			{
				m_Value = value;
			}
		}

		public Number(float aValue)
		{
			m_Value = aValue;
		}

		public override string ToString()
		{
			return "" + m_Value;
		}
	}
}
