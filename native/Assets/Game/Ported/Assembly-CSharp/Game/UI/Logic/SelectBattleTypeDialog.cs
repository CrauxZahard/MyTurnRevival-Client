// Ported from the 2.1 arm64 build (Game.UI.Logic.SelectBattleTypeDialog). All methods ported.
// OnLimitClicked's switch on the friend's status: jump table read from the .so (41 entries, Offline..RankChoose).
using System;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class SelectBattleTypeDialog : BaseDialogLayer
	{
		private Action<int, int, string> _action;

		private int _id;

		private string _str = string.Empty;

		private bool _pswMatch;

		private bool _isMoment;

		public Button BtnRanking2;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_action = extras.GetObject("action") as Action<int, int, string>;
				_id = extras.GetInt("id");
				_str = extras.GetString("name");
				_pswMatch = extras.GetBool("pswbattle");
				_isMoment = extras.GetBool("isMoment");
			}
			if (_isMoment)
			{
				Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.WaitBattle);
				return;
			}
			Singleton<PlayerController>.Ref().OnReq1605(_pswMatch ? Constant.EnumGameModelType.SearchMatching : Constant.EnumGameModelType.InvitaFriendMatch);
			CheckRankBattleStatus();
		}

		private void CheckRankBattleStatus()
		{
			BtnRanking2.interactable = !PeakController.IsRandomCardPool();
		}

		private void OnInvokeEvent(int index)
		{
			if (_action != null)
			{
				Singleton<FriendController>.Ref().chooseBattleType = index;
				_action?.Invoke(index, _id, _str);
			}
		}

		public void OnClickTraining()
		{
			bool limited = OnLimitClicked();
			OnClose();
			if (!limited)
			{
				OnInvokeEvent(_pswMatch ? 12 : 3);
			}
		}

		public void OnClickStandard()
		{
			bool limited = OnLimitClicked();
			OnClose();
			if (!limited)
			{
				OnInvokeEvent(_pswMatch ? 13 : 10);
			}
		}

		public void OnClickRanking()
		{
			bool limited = OnLimitClicked();
			OnClose();
			if (!limited)
			{
				OnInvokeEvent(_pswMatch ? 14 : 11);
			}
		}

		public void OnClickRanking2()
		{
			bool limited = OnLimitClicked();
			OnClose();
			if (!limited)
			{
				OnInvokeEvent(_pswMatch ? 17 : 16);
			}
		}

		public bool OnLimitClicked()
		{
			if (_isMoment || _pswMatch)
			{
				return false;
			}
			FriendModel.Friend friend = Singleton<FriendModel>.Ref().FindById(_id);
			if (friend == null)
			{
				return false;
			}
			string key;
			switch (friend.status)
			{
			case Constant.EnumGameModelType.Offline:
				key = "friend_90";
				break;
			case Constant.EnumGameModelType.StandardModeBattle:
				key = "friend_61";
				break;
			case Constant.EnumGameModelType.FriendBattle:
				key = "friend_58";
				break;
			case Constant.EnumGameModelType.WaitBattle:
				key = "friend_59";
				break;
			case Constant.EnumGameModelType.StandardModeMatch:
				key = "friend_57";
				break;
			case Constant.EnumGameModelType.ChangeLineup:
				key = "friend_67";
				break;
			case Constant.EnumGameModelType.ArenaChoose:
				key = "friend_68";
				break;
			case Constant.EnumGameModelType.ArenaBattle:
				key = "friend_69";
				break;
			case Constant.EnumGameModelType.ArenaMatch:
				key = "friend_71";
				break;
			case Constant.EnumGameModelType.Shop:
				key = "friend_73";
				break;
			case Constant.EnumGameModelType.WatchBattle:
				key = "friend_79";
				break;
			case Constant.EnumGameModelType.PostAMoment:
				key = "friend_84";
				break;
			case Constant.EnumGameModelType.ReplyAMoment:
				key = "friend_85";
				break;
			case Constant.EnumGameModelType.CardExchange:
				key = "friend_86";
				break;
			case Constant.EnumGameModelType.TvBattle:
				key = "friend_88";
				break;
			case Constant.EnumGameModelType.RankMatch:
				key = "friend_99";
				break;
			case Constant.EnumGameModelType.RankBattle:
				key = "friend_100";
				break;
			case Constant.EnumGameModelType.BattleEnd:
				key = "friend_94";
				break;
			case Constant.EnumGameModelType.DrawCards:
				key = "friend_95";
				break;
			case Constant.EnumGameModelType.BeingInvited:
				key = "friend_101";
				break;
			case Constant.EnumGameModelType.MomentFighting:
				key = "friend_102";
				break;
			case Constant.EnumGameModelType.Trial:
				key = "friend_103";
				break;
			case Constant.EnumGameModelType.SearchMatching:
				key = "friend_106";
				break;
			case Constant.EnumGameModelType.PswMatchBattle:
				key = "friend_108";
				break;
			case Constant.EnumGameModelType.InvitaFriendMatch:
				key = "friend_111";
				break;
			case Constant.EnumGameModelType.PostCardComment:
				key = "friend_112";
				break;
			case Constant.EnumGameModelType.ActivityBattle:
				key = "friend_113";
				break;
			case Constant.EnumGameModelType.RankChoose:
				key = "friend_115";
				break;
			default:
				return false;
			}
			ToastManage.MakeUIText(LanguageMgr.LanguageUI(key));
			return true;
		}

		public void OnClose()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_Lobby_Card_BattleType_Dialog_Prefab), true);
		}
	}
}
