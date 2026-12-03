// Ported from the 2.1 arm64 build (Game.Model.OperationPower). All methods ported. Revival: none needed.
using UnityEngine;

namespace Game.Model
{
	public class OperationPower : IValue
	{
		private IValue m_Value;

		private IValue m_Power;

		public float Value
		{
			get
			{
				return Mathf.Pow(m_Value.Value, m_Power.Value);
			}
		}

		public OperationPower(IValue aValue, IValue aPower)
		{
			m_Value = aValue;
			m_Power = aPower;
		}

		public override string ToString()
		{
			return "( " + m_Value + "^" + m_Power + " )";
		}
	}
}
