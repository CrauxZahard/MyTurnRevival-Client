// Ported from the 2.1 arm64 build (Game.Model.TalentDescExpression incl. <>c, <>c__DisplayClass2_0 as lambdas).
// All methods ported. Same shape as SkillDescExpression, but: 3 desc parameters, no "toCeil" function, and no
// playerStdAtk/equipStdAtk bindings. Revival: none needed.
using System;
using System.Collections.Generic;
using Game.Config;
using Game.Manager;
using UnityEngine;

namespace Game.Model
{
	public class TalentDescExpression
	{
		static TalentDescExpression()
		{
		}

		public static string RunParameterExpr(TalentExpressionParam exprParam)
		{
			string desc = exprParam.CfgSkillDefine.desc;
			string value = LoadConfigMgr.GetGlobalConfig("atkNowRatio").value;
			exprParam.CurAtk = Mathf.FloorToInt(float.Parse(value) * (float)exprParam.CurAtk);
			string text = RunParameterExpr(exprParam.CfgSkillDefine.descPara1, exprParam);
			string text2 = RunParameterExpr(exprParam.CfgSkillDefine.descPara2, exprParam);
			string text3 = RunParameterExpr(exprParam.CfgSkillDefine.descPara3, exprParam);
			return string.Format(desc, text, text2, text3);
		}

		public static bool RunParameterExpNum(string aExpression, TalentExpressionParam exprParam, ref int showVal, ref int expVal)
		{
			if (string.IsNullOrEmpty(aExpression))
			{
				return false;
			}
			try
			{
				ExpressionParser expressionParser = new ExpressionParser();
				// Defaults: the "expected" value is computed with these, the shown value with the real ones below.
				expressionParser.AddConst("Damage", () => 1f);
				expressionParser.AddConst("Energy", () => 1f);
				expressionParser.AddConst("Heal", () => 1f);
				expressionParser.AddConst("Shield", () => 1f);
				expressionParser.AddConst("cardsNowNum", () => 0f);
				expressionParser.AddConst("deadAtkCellsNum", () => 0f);
				expressionParser.AddConst("deadAllCellsNum", () => 0f);
				expressionParser.AddFunc("cardStateStack", (float[] p) => 0f);
				expressionParser.AddFunc("cellStateStack", (float[] p) => 0f);
				expressionParser.AddFunc("toInt", (float[] p) => Mathf.FloorToInt(p[0]));
				// The original clamps p[0] to [1, p[0]] (both bounds read p[0]); kept as is.
				expressionParser.AddFunc("toClamp", (float[] p) => Mathf.Clamp(p[0], 1f, p[0]));
				if (exprParam.FuncCardStateStack != null)
				{
					expressionParser.AddFunc("cardStateStack", (float[] p) => exprParam.FuncCardStateStack((int)p[0]));
				}
				if (exprParam.FuncCellStateStack != null)
				{
					expressionParser.AddFunc("cellStateStack", (float[] p) => exprParam.FuncCellStateStack((int)p[0]));
				}
				Expression expression = expressionParser.EvaluateExpression(aExpression);
				BindingParameters(expression, exprParam);
				expVal = RoundingRule(expression, expressionParser, exprParam);
				if (exprParam.Damage != null)
				{
					expressionParser.AddConst("Damage", exprParam.Damage);
				}
				if (exprParam.Energy != null)
				{
					expressionParser.AddConst("Energy", exprParam.Energy);
				}
				if (exprParam.Heal != null)
				{
					expressionParser.AddConst("Heal", exprParam.Heal);
				}
				if (exprParam.Shield != null)
				{
					expressionParser.AddConst("Shield", exprParam.Shield);
				}
				if (exprParam.CardsNowNum != null)
				{
					expressionParser.AddConst("cardsNowNum", exprParam.CardsNowNum);
				}
				if (exprParam.DeadAtkCellsNum != null)
				{
					expressionParser.AddConst("deadAtkCellsNum", exprParam.DeadAtkCellsNum);
				}
				if (exprParam.DeadAllCellsNum != null)
				{
					expressionParser.AddConst("deadAllCellsNum", exprParam.DeadAllCellsNum);
				}
				Expression expression2 = expressionParser.EvaluateExpression(aExpression);
				BindingParameters(expression2, exprParam);
				showVal = RoundingRule(expression2, expressionParser, exprParam);
				return true;
			}
			catch (Exception ex)
			{
				// PORT?: second arg is the exception's vtable slot 7 (klass+0x198), read as get_StackTrace.
				Debug.LogWarningFormat("解析出错:{0},{1}", aExpression, ex.StackTrace);
				return false;
			}
		}

		public static string RunParameterExpr(string exprStr, TalentExpressionParam exprParam)
		{
			int showVal = 0;
			int expVal = 0;
			if (string.IsNullOrEmpty(exprStr))
			{
				return "";
			}
			showVal = 0;
			expVal = 0;
			if (!RunParameterExpNum(exprStr, exprParam, ref showVal, ref expVal))
			{
				return "";
			}
			if (showVal > expVal)
			{
				return string.Format("<color={0}>{1}</color>", Constant.COLOR_GREEN_16, showVal);
			}
			if (showVal < expVal)
			{
				return string.Format("<color={0}>{1}</color>", Constant.COLOR_RED_16, showVal);
			}
			return expVal.ToString();
		}

		private static int RoundingRule(Expression expression, ExpressionParser parser, TalentExpressionParam exprParam)
		{
			float num = 1f;
			Func<float> func = null;
			if (parser.ContainsConst("Damage") && exprParam.Damage != null)
			{
				func = exprParam.Damage;
			}
			else if (parser.ContainsConst("Energy") && exprParam.Energy != null)
			{
				func = exprParam.Energy;
			}
			else if (parser.ContainsConst("Heal") && exprParam.Heal != null)
			{
				func = exprParam.Heal;
			}
			else if (parser.ContainsConst("Shield") && exprParam.Shield != null)
			{
				func = exprParam.Shield;
			}
			if (func != null)
			{
				num = func();
			}
			float value = expression.Value;
			if (num >= 1f)
			{
				return Mathf.CeilToInt(value);
			}
			return Mathf.FloorToInt(value);
		}

		private static void BindingParameters(Expression expr, TalentExpressionParam expParam)
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			dictionary.Add("attacker.curAtk", expParam.CurAtk);
			dictionary.Add("curHp", expParam.CurHp);
			dictionary.Add("maxHp", expParam.MaxHp);
			dictionary.Add("myTeam.avgInitAtk", expParam.MyAvgInitAtk);
			dictionary.Add("otherTeam.avgInitAtk", expParam.OtherAvgInitAtk);
			dictionary.Add("playerLv", expParam.PlayerLv);
			dictionary.Add("curMp", expParam.CurMp);
			dictionary.Add("maxMp", expParam.MaxMp);
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
			dictionary2.Add("A", expParam.CfgSkillDefine.A);
			dictionary2.Add("B", expParam.CfgSkillDefine.B);
			dictionary2.Add("C", expParam.CfgSkillDefine.C);
			dictionary2.Add("D", expParam.CfgSkillDefine.D);
			foreach (KeyValuePair<string, int> item in dictionary)
			{
				if (expr.Parameters.ContainsKey(item.Key))
				{
					expr.Parameters[item.Key].Value = item.Value;
				}
			}
			foreach (KeyValuePair<string, string> item2 in dictionary2)
			{
				if (expr.Parameters.ContainsKey(item2.Key))
				{
					float result = 1f;
					float.TryParse(item2.Value, out result);
					expr.Parameters[item2.Key].Value = result;
				}
			}
		}
	}
}
