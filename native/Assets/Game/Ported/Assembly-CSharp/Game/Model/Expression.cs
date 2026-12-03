// Ported from the 2.1 arm64 build (Game.Model.Expression incl. ParameterException, <>c__DisplayClass10_0/11_0 as lambdas).
// All methods ported. Revival: none needed.
using System;
using System.Collections.Generic;

namespace Game.Model
{
	public class Expression : IValue
	{
		public class ParameterException : Exception
		{
			public ParameterException(string aMessage)
				: base(aMessage)
			{
			}
		}

		public Dictionary<string, Parameter> Parameters = new Dictionary<string, Parameter>();

		public IValue ExpressionTree { get; set; }

		public float Value
		{
			get
			{
				return ExpressionTree.Value;
			}
		}

		public float[] MultiValue
		{
			get
			{
				MultiParameterList multiParameterList = ExpressionTree as MultiParameterList;
				if (multiParameterList != null)
				{
					float[] array = new float[multiParameterList.Parameters.Length];
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = multiParameterList.Parameters[i].Value;
					}
					return array;
				}
				return null;
			}
		}

		public override string ToString()
		{
			return ExpressionTree.ToString();
		}

		public ExpressionDelegate ToDelegate(params string[] aParamOrder)
		{
			List<Parameter> list = new List<Parameter>(aParamOrder.Length);
			for (int i = 0; i < aParamOrder.Length; i++)
			{
				if (Parameters.ContainsKey(aParamOrder[i]))
				{
					list.Add(Parameters[aParamOrder[i]]);
				}
				else
				{
					list.Add(null);
				}
			}
			Parameter[] parameters2 = list.ToArray();
			return (float[] p) => Invoke(p, parameters2);
		}

		public MultiResultDelegate ToMultiResultDelegate(params string[] aParamOrder)
		{
			List<Parameter> list = new List<Parameter>(aParamOrder.Length);
			for (int i = 0; i < aParamOrder.Length; i++)
			{
				if (Parameters.ContainsKey(aParamOrder[i]))
				{
					list.Add(Parameters[aParamOrder[i]]);
				}
				else
				{
					list.Add(null);
				}
			}
			Parameter[] parameters2 = list.ToArray();
			return (float[] p) => InvokeMultiResult(p, parameters2);
		}

		private float Invoke(float[] aParams, Parameter[] aParamList)
		{
			int num = Math.Min(aParamList.Length, aParams.Length);
			for (int i = 0; i < num; i++)
			{
				if (aParamList[i] != null)
				{
					aParamList[i].Value = aParams[i];
				}
			}
			return Value;
		}

		private float[] InvokeMultiResult(float[] aParams, Parameter[] aParamList)
		{
			int num = Math.Min(aParamList.Length, aParams.Length);
			for (int i = 0; i < num; i++)
			{
				if (aParamList[i] != null)
				{
					aParamList[i].Value = aParams[i];
				}
			}
			return MultiValue;
		}

		public static Expression Parse(string aExpression)
		{
			return new ExpressionParser().EvaluateExpression(aExpression);
		}
	}
}
