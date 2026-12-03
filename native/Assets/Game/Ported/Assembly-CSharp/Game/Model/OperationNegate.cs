// Ported from the 2.1 arm64 build (Game.Model.OperationNegate). All methods ported. Revival: none needed.
namespace Game.Model
{
	public class OperationNegate : IValue
	{
		private IValue m_Value;

		public float Value
		{
			get
			{
				return -m_Value.Value;
			}
		}

		public OperationNegate(IValue aValue)
		{
			m_Value = aValue;
		}

		public override string ToString()
		{
			return "( -" + m_Value + " )";
		}
	}
}
