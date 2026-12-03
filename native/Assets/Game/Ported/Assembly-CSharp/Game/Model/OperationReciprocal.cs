// Ported from the 2.1 arm64 build (Game.Model.OperationReciprocal). All methods ported. Revival: none needed.
namespace Game.Model
{
	public class OperationReciprocal : IValue
	{
		private IValue m_Value;

		public float Value
		{
			get
			{
				return 1f / m_Value.Value;
			}
		}

		public OperationReciprocal(IValue aValue)
		{
			m_Value = aValue;
		}

		public override string ToString()
		{
			return "( 1/" + m_Value + " )";
		}
	}
}
