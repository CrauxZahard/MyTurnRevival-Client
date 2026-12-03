// Ported from the 2.1 arm64 build (Game.Model.StoryModel incl. StoryPortraitNode, StoryDialogNode, StoryOptionNode,
// StoryOptionsNode, StoryNode and <>c__DisplayClass13_0 as a lambda). All methods ported. Revival: none needed.
using System.Collections.Generic;
using Game.Config;
using Game.Manager;
using Tools;
using UnityEngine;

namespace Game.Model
{
	public class StoryModel : BaseModel
	{
		public class StoryPortraitNode
		{
			public string portraitPath;

			public StoryPortraitState portraitState;

			public bool flipH;

			public string emojiPath;

			public Vector2 emojiPos;

			private const string PORTRAIT_ASSET_PATH_PREFIX = "SglPic_CharL_Multiple_Prefix";

			private const string EMOJI_ASSET_PATH_PREFIX = "SglPic_Expression_Prefix";

			private const string ASSET_SUFFIX = ".png";

			public StoryPortraitNode(string portrait, int flipH, int light, string emoji, List<float> emojiPos)
			{
				portraitPath = string.Empty;
				if (!string.IsNullOrEmpty(portrait))
				{
					// ".png" goes before the last '|' (the original: before the last character when there is none).
					int num = portrait.LastIndexOf('|');
					if (num == -1)
					{
						num = portrait.Length - 1;
					}
					portrait = portrait.Insert(num, ".png");
					portraitPath = LoadConfigMgr.GetResourceCode("SglPic_CharL_Multiple_Prefix") + portrait;
				}
				this.flipH = flipH == 1;
				portraitState = (StoryPortraitState)light;
				emojiPath = (string.IsNullOrEmpty(emoji) ? string.Empty : (LoadConfigMgr.GetResourceCode("SglPic_Expression_Prefix") + emoji + ".png"));
				if (emojiPos != null && emojiPos.Count > 1)
				{
					this.emojiPos = new Vector2(emojiPos[0], emojiPos[1]);
				}
				else
				{
					this.emojiPos = Vector2.zero;
				}
			}
		}

		public class StoryDialogNode
		{
			private string name_language;

			private string content_language;

			private string vocal_vlanguage;

			public string name
			{
				get
				{
					return LanguageMgr.Language(name_language);
				}
			}

			public string content
			{
				get
				{
					return LanguageMgr.Language(content_language);
				}
			}

			public string vocalPath
			{
				get
				{
					return LanguageMgr.LanguageVoice(vocal_vlanguage);
				}
			}

			public StoryDialogNode(string name_language, string content_language, string vocal_vlanguage)
			{
				this.name_language = name_language;
				this.content_language = content_language;
				this.vocal_vlanguage = vocal_vlanguage;
			}
		}

		public class StoryOptionNode
		{
			public int nextID;

			public string funcName;

			public string[] parameters;

			private string content_language;

			public string content
			{
				get
				{
					return LanguageMgr.Language(content_language);
				}
			}

			public StoryOptionNode(string content_language, int nextID, string funcParam)
			{
				this.content_language = content_language;
				this.nextID = nextID;
				ParseParamFunc(funcParam, out funcName, out parameters);
			}
		}

		public class StoryOptionsNode
		{
			private StoryOptionNode[] nodes;

			public StoryOptionsNode(StoryOptionNode node1, StoryOptionNode node2, StoryOptionNode node3)
			{
				nodes = new StoryOptionNode[3] { node1, node2, node3 };
			}

			public StoryOptionNode IndexOf(int index)
			{
				if (index >= 0 && index < nodes.Length)
				{
					return nodes[index];
				}
				return null;
			}
		}

		public class StoryNode
		{
			public int id;

			public StoryNodeType type;

			public StoryPortraitNode left;

			public StoryPortraitNode middle;

			public StoryPortraitNode right;

			public object node;

			public int nextID;

			public string bgMusic;

			public string cgPath;

			public string funcName;

			public string[] parameters;

			public StoryNode(Cfg_Dialog_JsonData jsonData)
			{
				if (jsonData == null)
				{
					return;
				}
				id = jsonData.id;
				type = (StoryNodeType)jsonData.type;
				nextID = jsonData.nextID;
				left = new StoryPortraitNode(jsonData.leftPortrait, jsonData.flipH_l, jsonData.light_l, jsonData.emoji_l, jsonData.emojiPos_l);
				middle = new StoryPortraitNode(jsonData.middlePortrait, jsonData.flipH_m, jsonData.light_m, jsonData.emoji_m, jsonData.emojiPos_m);
				right = new StoryPortraitNode(jsonData.rightPortrait, jsonData.flipH_r, jsonData.light_r, jsonData.emoji_r, jsonData.emojiPos_r);
				bgMusic = jsonData.bgMusic;
				cgPath = jsonData.cg;
				switch (type)
				{
				case StoryNodeType.Dialog:
					node = new StoryDialogNode(jsonData.name_language, jsonData.content_language, jsonData.vocal_vlanguage);
					break;
				case StoryNodeType.Options:
				{
					StoryOptionNode node1 = (string.IsNullOrEmpty(jsonData.optionContent1_language) ? null : new StoryOptionNode(jsonData.optionContent1_language, jsonData.option1, jsonData.optionEvent1));
					StoryOptionNode node2 = (string.IsNullOrEmpty(jsonData.optionContent2_language) ? null : new StoryOptionNode(jsonData.optionContent2_language, jsonData.option2, jsonData.optionEvent2));
					StoryOptionNode node3 = (string.IsNullOrEmpty(jsonData.optionContent3_language) ? null : new StoryOptionNode(jsonData.optionContent3_language, jsonData.option3, jsonData.optionEvent3));
					node = new StoryOptionsNode(node1, node2, node3);
					break;
				}
				}
				ParseParamFunc(jsonData.triggerEvent, out funcName, out parameters);
			}

			public bool CanJump()
			{
				if (type == StoryNodeType.Options)
				{
					return false;
				}
				return string.IsNullOrEmpty(funcName);
			}
		}

		private List<StoryNode> _storyNodeList = new List<StoryNode>();

		public bool Init(int triggerId)
		{
			_storyNodeList.Clear();
			Cfg_Dialog_JsonReader cfg_Dialog_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Dialog_Json.json") as Cfg_Dialog_JsonReader;
			if (cfg_Dialog_JsonReader != null && cfg_Dialog_JsonReader.DataInFile != null)
			{
				// The table is sorted by triggerID: stop at the first later one.
				foreach (Cfg_Dialog_JsonData value in cfg_Dialog_JsonReader.DataInFile.Values)
				{
					if (value.triggerID > triggerId)
					{
						break;
					}
					if (value.triggerID == triggerId)
					{
						_storyNodeList.Add(new StoryNode(value));
					}
				}
			}
			return _storyNodeList.Count > 0;
		}

		public bool CanJump(StoryNode node)
		{
			if (node == null)
			{
				return false;
			}
			return node.CanJump();
		}

		public bool Jump(StoryNode node, out StoryNode nextNode)
		{
			nextNode = null;
			if (!CanJump(node))
			{
				return false;
			}
			for (int i = 0; i < _storyNodeList.Count; i++)
			{
				StoryNode storyNode = _storyNodeList[i];
				if (storyNode.id > node.id && !storyNode.CanJump())
				{
					nextNode = storyNode;
					return true;
				}
			}
			return true;
		}

		public StoryNode First()
		{
			if (_storyNodeList.Count > 0)
			{
				return _storyNodeList[0];
			}
			return null;
		}

		public StoryNode Next(StoryNode node)
		{
			if (node != null && node.nextID > 0)
			{
				return Find(node.nextID);
			}
			return null;
		}

		public StoryNode Next(StoryOptionNode node)
		{
			if (node != null && node.nextID > 0)
			{
				return Find(node.nextID);
			}
			return null;
		}

		public StoryNode Find(int id)
		{
			if (_storyNodeList.Count > 0)
			{
				return _storyNodeList.Find((StoryNode n) => n.id == id);
			}
			return null;
		}

		private static void ParseParamFunc(string paramFunc, out string funcName, out string[] parameters)
		{
			funcName = string.Empty;
			parameters = null;
			if (string.IsNullOrEmpty(paramFunc))
			{
				return;
			}
			string[] array = paramFunc.Split(';');
			if (array != null && array.Length != 0)
			{
				funcName = array[0];
				// The original splits the second part by ';' again (both separators are 0x3b in the code).
				parameters = ((array.Length >= 2) ? array[1].Split(';') : null);
			}
		}
	}
}
