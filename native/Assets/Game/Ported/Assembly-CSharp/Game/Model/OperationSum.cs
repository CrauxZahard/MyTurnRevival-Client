// Ported from the 2.1 arm64 build (Game.Model.OperationSum incl. <>c as lambdas). All methods ported. Revival: none needed.
using System.Collections.Generic;
using System.Linq;

namespace Game.Model
{
	public class OperationSum : IValue
	{
		private IValue[] m_Values;

		public float Value
		{
			get
			{
				return m_Values.Select((IValue v) => v.Value).Sum();
			}
		}

		public OperationSum(params IValue[] aValues)
		{
			// Nested sums are flattened into this one.
			List<IValue> list = new List<IValue>(aValues.Length);
			foreach (IValue value in aValues)
			{
				OperationSum operationSum = value as OperationSum;
				if (operationSum == null)
				{
					list.Add(value);
				}
				else
				{
					list.AddRange(operationSum.m_Values);
				}
			}
			m_Values = list.ToArray();
		}

		public override string ToString()
		{
			return "( " + string.Join(" + ", m_Values.Select((IValue v) => v.ToString()).ToArray()) + " )";
		}
	}
}
