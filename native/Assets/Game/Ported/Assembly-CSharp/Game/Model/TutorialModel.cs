// Ported from the 2.1 arm64 build (Game.Model.TutorialModel incl. all nested classes and <>c__DisplayClass24_0).
// All methods ported.
using System;
using System.Collections.Generic;
using Game.Manager;
using Google.Protobuf.Collections;
using Protocol;
using UnityEngine;

namespace Game.Model
{
	public class TutorialModel : BaseModel
	{
		[Serializable]
		public class Tutorial
		{
			public int id;

			public bool isPass;

			public int curTryNum;

			public int curSameLayerTryNum;
		}

		public class TutorialTextField
		{
			public string Content;

			public string VocalPath;

			public Vector2 Position;

			public Vector4 Anchors;

			public Vector2 Pivot;

			public TutorialTextField(string content, string vocalPath, Vector2 position, Vector4 anchors, Vector2 pivot)
			{
				Content = content;
				VocalPath = vocalPath;
				Position = position;
				Anchors = anchors;
				Pivot = pivot;
			}
		}

		public class TutorialColoredTextField
		{
			public TutorialTextField TextField;

			public Color? BackgroundColor;

			public Color? FontColor;

			public TutorialColoredTextField(TutorialTextField textField, Color backgroundColor, Color fontColor)
			{
				TextField = textField;
				BackgroundColor = backgroundColor;
				FontColor = fontColor;
			}
		}

		public class TutorialArrowedTextField
		{
			public TutorialTextField TextField;

			public int ArrowAlignment;

			public int ArrowDirection;

			public TutorialArrowedTextField(TutorialTextField textField, int arrowAlignment, int arrowDirection)
			{
				TextField = textField;
				ArrowAlignment = arrowAlignment;
				ArrowDirection = arrowDirection;
			}
		}

		public class TutorialEmotionField
		{
			public TutorialTextField TextField;

			public string EmotionIconPath;

			public int EmotionAlignment;

			public int MoveDirection;

			public TutorialEmotionField(TutorialTextField textField, string emotionIconPath, int emotionAlignment, int moveDirection)
			{
				TextField = textField;
				EmotionIconPath = emotionIconPath;
				EmotionAlignment = emotionAlignment;
				MoveDirection = moveDirection;
			}
		}

		public class Tutorial2DDecoratedField
		{
			public string Path;

			public Vector2 Position;

			public Vector4 Anchors;

			public Vector2 Pivot;

			public Tutorial2DDecoratedField(string path, Vector2 position, Vector4 anchors, Vector2 pivot)
			{
				Path = path;
				Position = position;
				Anchors = anchors;
				Pivot = pivot;
			}
		}

		public class Tutorial2DDecoratedTextField
		{
			public TutorialColoredTextField ColoredTextField;

			public Tutorial2DDecoratedField Decorated2DField;

			public Tutorial2DDecoratedTextField(TutorialColoredTextField coloredTextField, Tutorial2DDecoratedField decorated2DField)
			{
				ColoredTextField = coloredTextField;
				Decorated2DField = decorated2DField;
			}
		}

		public class Tutorial2DDecoratedEmotionCompositeField
		{
			public TutorialEmotionField EmotionField;

			public Tutorial2DDecoratedField Decorated2DField;

			public Tutorial2DDecoratedEmotionCompositeField(TutorialEmotionField emotionField, Tutorial2DDecoratedField decorated2DField)
			{
				EmotionField = emotionField;
				Decorated2DField = decorated2DField;
			}
		}

		public class Tutorial3DDecoratedEmotionCompositeField
		{
			public TutorialEmotionField EmotionField;

			public string EffectPath;

			public Transform EffectParent;

			public bool AsFirstSibling;

			public Tutorial3DDecoratedEmotionCompositeField(TutorialEmotionField emotionField, string effectPath, Transform effectParent, bool asFirstSibling)
			{
				EmotionField = emotionField;
				EffectPath = effectPath;
				EffectParent = effectParent;
				AsFirstSibling = asFirstSibling;
			}
		}

		public class Tutorial2DDecoratedEmotionArrowTextCompositeField
		{
			public Tutorial2DDecoratedEmotionCompositeField Decorated2DEmotionCompositeField;

			public TutorialArrowedTextField ArrowedTextField;

			public int ArrowType;

			public Tutorial2DDecoratedEmotionArrowTextCompositeField(Tutorial2DDecoratedEmotionCompositeField decorated2DEmotionCompositeField, TutorialArrowedTextField arrowedTextField, int arrowType)
			{
				Decorated2DEmotionCompositeField = decorated2DEmotionCompositeField;
				ArrowedTextField = arrowedTextField;
				ArrowType = arrowType;
			}
		}

		public class Tutorial3DDecoratedEmotionArrowTextCompositeField
		{
			public Tutorial3DDecoratedEmotionCompositeField Decorated3DEmotionCompositeField;

			public TutorialArrowedTextField ArrowedTextField;

			public int ArrowType;

			public Tutorial3DDecoratedEmotionArrowTextCompositeField(Tutorial3DDecoratedEmotionCompositeField decorated3DEmotionCompositeField, TutorialArrowedTextField arrowedTextField, int arrowType)
			{
				Decorated3DEmotionCompositeField = decorated3DEmotionCompositeField;
				ArrowedTextField = arrowedTextField;
				ArrowType = arrowType;
			}
		}

		public class TutorialMixedDecoratedEmotionTextCompositeField
		{
			public Tutorial3DDecoratedEmotionCompositeField Decorated3DEmotionCompositeField;

			public Tutorial2DDecoratedTextField Decorated2DTextField;

			public TutorialMixedDecoratedEmotionTextCompositeField(Tutorial3DDecoratedEmotionCompositeField decorated3DEmotionCompositeField, Tutorial2DDecoratedTextField decorated2DTextField)
			{
				Decorated3DEmotionCompositeField = decorated3DEmotionCompositeField;
				Decorated2DTextField = decorated2DTextField;
			}
		}

		public class TutorialLevelHeroProfileItem
		{
			private string name_language;

			private string title_language;

			private string skill_language;

			public string imgPath;

			public Vector2 position;

			public string name
			{
				get
				{
					return LanguageMgr.Language(name_language);
				}
			}

			public string title
			{
				get
				{
					return LanguageMgr.Language(title_language);
				}
			}

			public string skill
			{
				get
				{
					return LanguageMgr.Language(skill_language);
				}
			}

			public TutorialLevelHeroProfileItem(string name_language, string title_language, string skill_language, string imgPath, Vector2 position)
			{
				this.name_language = name_language;
				this.title_language = title_language;
				this.skill_language = skill_language;
				this.imgPath = imgPath;
				this.position = position;
			}
		}

		[Serializable]
		public enum EnmuStyle
		{
			Common = 1,
			Anim = 2
		}

		[Serializable]
		public enum TutorialLevel
		{
			Level1 = 1,
			Level2 = 2,
			Level3 = 3,
			Level4 = 4,
			Count = 5
		}

		public const int SkipSegment = 99999;

		public RepeatedField<CAwardMsg> Awards = new RepeatedField<CAwardMsg>();

		private List<Tutorial> _tutorials = new List<Tutorial>();

		public Tutorial curTutorial;

		public SystemOpenModel.EnumTriggerLayer curTutorialLayer;

		public void ClearAwards()
		{
			Awards.Clear();
		}

		public void ClearCurTutorial()
		{
			curTutorial = null;
		}

		public void Clear()
		{
			curTutorial = null;
			_tutorials.Clear();
		}

		public Tutorial Get(int id)
		{
			return _tutorials.Find((Tutorial t) => t.id == id);
		}

		public List<Tutorial> Get()
		{
			return _tutorials;
		}

		public Tutorial Update(Tutorial newTutorial)
		{
			Tutorial tutorial = Get(newTutorial.id);
			if (tutorial != null)
			{
				tutorial.curSameLayerTryNum++;
				tutorial.curTryNum = newTutorial.curTryNum;
			}
			else
			{
				Add(newTutorial);
			}
			return tutorial ?? newTutorial;
		}

		public void Add(Tutorial tutorial)
		{
			_tutorials.Add(tutorial);
		}

		public TutorialLevel CurTutorialLevel()
		{
			for (int num = 5; num >= 1; num--)
			{
				Tutorial tutorial = Get(num);
				if (tutorial != null)
				{
					return (TutorialLevel)tutorial.id;
				}
			}
			return TutorialLevel.Level1;
		}

		public bool IsTutorialLevel()
		{
			return Get(5) == null;
		}

		public void InitTutorial(RepeatedField<Protocol.Tutorial> tutorials)
		{
			Clear();
			if (tutorials == null)
			{
				return;
			}
			foreach (Protocol.Tutorial tutorial in tutorials)
			{
				Update(ParseTutorial(tutorial));
			}
		}

		public Tutorial ParseTutorial(Protocol.Tutorial tutorial)
		{
			if (tutorial == null)
			{
				return null;
			}
			Tutorial tutorial2 = new Tutorial();
			tutorial2.id = tutorial.TutorialID;
			tutorial2.curTryNum = tutorial.Num;
			return tutorial2;
		}
	}
}
