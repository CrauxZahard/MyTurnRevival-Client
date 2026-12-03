// Ported from the 2.1 arm64 build (Game.Model.MultiParameterList incl. <>c as lambdas). All methods ported. Revival: none needed.
using System.Linq;

namespace Game.Model
{
	public class MultiParameterList : IValue
	{
		private IValue[] m_Values;

		public IValue[] Parameters
		{
			get
			{
				return m_Values;
			}
		}

		public float Value
		{
			get
			{
				return m_Values.Select((IValue v) => v.Value).FirstOrDefault();
			}
		}

		public MultiParameterList(params IValue[] aValues)
		{
			m_Values = aValues;
		}

		public override string ToString()
		{
			return string.Join(", ", m_Values.Select((IValue v) => v.ToString()).ToArray());
		}
	}
}
