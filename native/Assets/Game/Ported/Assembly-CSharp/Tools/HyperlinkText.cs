// Ported from the 2.1 arm64 build (Tools.HyperlinkText). All methods ported, incl. .cctor and field initializers.
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Tools
{
	public class HyperlinkText : Text, IPointerClickHandler, IEventSystemHandler
	{
		private class HyperlinkInfo
		{
			public int startIndex;

			public int endIndex;

			public string name;

			public readonly List<Rect> boxes = new List<Rect>();
		}

		[Serializable]
		public class HrefClickEvent : UnityEvent<string>
		{
		}

		private string m_OutputText;

		private readonly List<HyperlinkInfo> m_HrefInfos = new List<HyperlinkInfo>();

		protected static readonly StringBuilder s_TextBuilder = new StringBuilder();

		public Color LinkColor = Color.blue;

		public string LinkColorStr = "#4fa5e1";

		[SerializeField]
		private HrefClickEvent m_OnHrefClick = new HrefClickEvent();

		private static readonly Regex s_HrefRegex = new Regex(@"<a href=([^>\n\s]+)>(.*?)(</a>)", RegexOptions.Singleline);

		private HyperlinkText mHyperlinkText;

		public int testsss { get; set; }

		public HrefClickEvent onHrefClick
		{
			get
			{
				return m_OnHrefClick;
			}
			set
			{
				m_OnHrefClick = value;
			}
		}

		protected override void Awake()
		{
			base.Awake();
			mHyperlinkText = GetComponent<HyperlinkText>();
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			mHyperlinkText.onHrefClick.AddListener(OnHyperlinkTextInfo);
		}

		protected override void OnDisable()
		{
			base.OnDisable();
			mHyperlinkText.onHrefClick.RemoveListener(OnHyperlinkTextInfo);
		}

		public override void SetVerticesDirty()
		{
			base.SetVerticesDirty();
			m_OutputText = GetOutputText(text);
		}

		protected override void OnPopulateMesh(VertexHelper toFill)
		{
			string orignText = m_Text;
			m_Text = m_OutputText;
			base.OnPopulateMesh(toFill);
			m_Text = orignText;
			UIVertex vert = default(UIVertex);
			foreach (HyperlinkInfo hrefInfo in m_HrefInfos)
			{
				hrefInfo.boxes.Clear();
				if (hrefInfo.startIndex >= toFill.currentVertCount)
				{
					continue;
				}
				toFill.PopulateUIVertex(ref vert, hrefInfo.startIndex);
				Vector3 pos = vert.position;
				Bounds bounds = new Bounds(pos, Vector3.zero);
				int i = hrefInfo.startIndex;
				for (int m = hrefInfo.endIndex; i < m && i < toFill.currentVertCount; i++)
				{
					toFill.PopulateUIVertex(ref vert, i);
					pos = vert.position;
					if (pos.x < bounds.min.x)
					{
						hrefInfo.boxes.Add(new Rect(bounds.min, bounds.size));
						bounds = new Bounds(pos, Vector3.zero);
					}
					else
					{
						bounds.Encapsulate(pos);
					}
				}
				hrefInfo.boxes.Add(new Rect(bounds.min, bounds.size));
			}
		}

		protected virtual string GetOutputText(string outputText)
		{
			s_TextBuilder.Length = 0;
			m_HrefInfos.Clear();
			int indexText = 0;
			foreach (Match match in s_HrefRegex.Matches(outputText))
			{
				s_TextBuilder.Append(outputText.Substring(indexText, match.Index - indexText));
				s_TextBuilder.Append(string.Format("<color={0}>", LinkColorStr));
				Group group = match.Groups[1];
				HyperlinkInfo hrefInfo = new HyperlinkInfo
				{
					startIndex = s_TextBuilder.Length * 4,
					endIndex = (s_TextBuilder.Length + match.Groups[2].Length) * 4 - 1,
					name = group.Value
				};
				m_HrefInfos.Add(hrefInfo);
				s_TextBuilder.Append(match.Groups[2].Value);
				s_TextBuilder.Append("</color>");
				indexText = match.Index + match.Length;
			}
			s_TextBuilder.Append(outputText.Substring(indexText, outputText.Length - indexText));
			return NonBreakingSpaceTextComponent.Trim(s_TextBuilder.ToString());
		}

		public static string Parse(string outputText)
		{
			if (string.IsNullOrEmpty(outputText))
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			int indexText = 0;
			foreach (Match match in s_HrefRegex.Matches(outputText))
			{
				stringBuilder.Append(outputText.Substring(indexText, match.Index - indexText));
				stringBuilder.Append(string.Format("<color={0}>", "#4fa5e1"));
				Group group = match.Groups[1];
				// The original builds the info and drops it (Parse has no list to keep it in).
				new HyperlinkInfo
				{
					startIndex = stringBuilder.Length * 4,
					endIndex = (stringBuilder.Length + match.Groups[2].Length) * 4 - 1,
					name = group.Value
				};
				stringBuilder.Append(match.Groups[2].Value);
				stringBuilder.Append("</color>");
				indexText = match.Index + match.Length;
			}
			stringBuilder.Append(outputText.Substring(indexText, outputText.Length - indexText));
			return NonBreakingSpaceTextComponent.Trim(stringBuilder.ToString());
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			Vector2 lp = Vector2.zero;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, eventData.position, eventData.pressEventCamera, out lp);
			foreach (HyperlinkInfo hrefInfo in m_HrefInfos)
			{
				List<Rect> boxes = hrefInfo.boxes;
				for (int i = 0; i < boxes.Count; i++)
				{
					if (boxes[i].Contains(lp))
					{
						m_OnHrefClick.Invoke(hrefInfo.name);
						return;
					}
				}
			}
		}

		private void OnHyperlinkTextInfo(string info)
		{
			Debug.Log("超链接信息：" + info);
			Application.OpenURL(info);
		}

		public void SetLinkColor(string color)
		{
			LinkColorStr = color;
		}
	}
}
