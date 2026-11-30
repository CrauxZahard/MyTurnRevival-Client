// Ported from the 2.1 arm64 build (Game.UI.Logic.UILobbyMainMomentItem). All methods ported. Revival: none.
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UILobbyMainMomentItem : MonoBehaviour
	{
		public Text ContentTxt;

		private MomentModel.TweetModel _moment;

		public virtual MomentModel.TweetModel Moment
		{
			get
			{
				return _moment;
			}
			set
			{
				_moment = value;
				Reset();
				InitUI();
			}
		}

		private void InitUI()
		{
			if (Moment != null && ContentTxt != null)
			{
				ContentTxt.text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_MainLayer_Prefab_17"), Moment.NickName, Moment.Content);
			}
		}

		private void Reset()
		{
			if (ContentTxt != null)
			{
				ContentTxt.text = string.Empty;
			}
		}

		public void OnItemClicked()
		{
			Intent intent = new Intent(LayerType.CircleLayer);
			intent.SetAction(1034);
			Bundle bundle = new Bundle();
			bundle.PutInt("TabType", 3);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}
	}
}
