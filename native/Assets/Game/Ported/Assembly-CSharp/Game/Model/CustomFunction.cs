// Ported from the 2.1 arm64 build (Game.Model.CustomFunction incl. <>c as lambdas). All methods ported. Revival: none needed.
using System;
using System.Linq;

namespace Game.Model
{
	public class CustomFunction : IValue
	{
		private IValue[] m_Params;

		private Func<float[], float> m_Delegate;

		private string m_Name;

		public float Value
		{
			get
			{
				if (m_Params != null)
				{
					return m_Delegate(m_Params.Select((IValue p) => p.Value).ToArray());
				}
				return m_Delegate(null);
			}
		}

		public CustomFunction(string aName, Func<float[], float> aDelegate, params IValue[] aValues)
		{
			m_Delegate = aDelegate;
			m_Params = aValues;
			m_Name = aName;
		}

		public override string ToString()
		{
			if (m_Params != null)
			{
				return m_Name + "( " + string.Join(", ", m_Params.Select((IValue v) => v.ToString()).ToArray()) + " )";
			}
			return m_Name;
		}
	}
}
