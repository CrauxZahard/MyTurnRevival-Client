// Ported from the 2.1 arm64 build (Game.Model.OperationProduct incl. <>c as lambdas). All methods ported. Revival: none needed.
using System.Linq;

namespace Game.Model
{
	public class OperationProduct : IValue
	{
		private IValue[] m_Values;

		public float Value
		{
			get
			{
				return m_Values.Select((IValue v) => v.Value).Aggregate((float v1, float v2) => v1 * v2);
			}
		}

		public OperationProduct(params IValue[] aValues)
		{
			m_Values = aValues;
		}

		public override string ToString()
		{
			return "( " + string.Join(" * ", m_Values.Select((IValue v) => v.ToString()).ToArray()) + " )";
		}
	}
}
