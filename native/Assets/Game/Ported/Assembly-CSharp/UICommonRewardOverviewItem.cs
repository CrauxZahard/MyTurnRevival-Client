// Ported from the 2.1 arm64 build (UICommonRewardOverviewItem). All methods ported.
using DG.Tweening;
using Game.Config;
using Game.Manager;
using Game.UI.Logic;
using Tools;
using UnityEngine;

public class UICommonRewardOverviewItem : MonoBehaviour
{
	public Transform RewardTrans;

	public CanvasGroup CanvasGrp;

	private const float INIT_ALPHA_VALUE = 0.7f;

	private const float Y_OFFSET = 40f;

	private float _animTime;

	private float _moveToY;

	private GameObject _awardObj;

	public void Init(int itemId, int num, Vector3 pos, float animTime, float delayTime = -1f)
	{
		_animTime = animTime;
		InitRewardItem(itemId, num, pos, RewardTrans);
		if (animTime > 0f)
		{
			CanvasGrp.alpha = INIT_ALPHA_VALUE;
			base.transform.localPosition = new Vector3(pos.x, pos.y - Y_OFFSET, pos.z);
			_moveToY = pos.y;
			if (delayTime >= 0f)
			{
				base.gameObject.SetActive(false);
				Invoke("PlayRewardAnim", delayTime);
			}
		}
		else
		{
			CanvasGrp.alpha = 1f;
			base.transform.localPosition = pos;
			_moveToY = 0f;
		}
	}

	private void OnDestroy()
	{
		CancelInvoke("PlayRewardAnim");
		if (_awardObj != null)
		{
			RecycleAsset component = _awardObj.GetComponent<RecycleAsset>();
			if (component != null)
			{
				component.DoRecycle();
			}
		}
	}

	private void DoRecycle()
	{
		if (_awardObj != null)
		{
			RecycleAsset component = _awardObj.GetComponent<RecycleAsset>();
			if (component != null)
			{
				component.DoRecycle();
			}
		}
	}

	private void InitRewardItem(int itemId, int num, Vector3 pos, Transform parent)
	{
		Cfg_Item_JsonData value = null;
		if (_awardObj != null)
		{
			(Singleton<CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader).DataInFile.TryGetValue(itemId, out value);
			if (value != null)
			{
				if (value.GetItemType() == ItemType.Coin)
				{
					CommonAwardItem commonAwardItem = _awardObj.GetComponent<CommonAwardItem>();
					if (commonAwardItem != null)
					{
						commonAwardItem.Init(itemId, num);
						return;
					}
				}
				else
				{
					CommonCardItem commonCardItem = _awardObj.GetComponent<CommonCardItem>();
					if (commonCardItem != null)
					{
						commonCardItem.Init(itemId, -1, -1, -1, -1);
						commonCardItem.ShowProgress(true);
						commonCardItem.SetShowAwardNum(true, num);
						return;
					}
				}
			}
			DoRecycle();
		}
		GameObject gameObject = UxShareManager.CreateAward(itemId, num, parent, false, false, false);
		if (gameObject != null)
		{
			gameObject.transform.localPosition = pos;
			gameObject.transform.localScale = Vector3.one;
		}
		_awardObj = gameObject;
	}

	public void PlayRewardAnim()
	{
		base.gameObject.SetActive(true);
		base.transform.DOLocalMoveY(_moveToY, _animTime);
		CanvasGrp.DOFade(1f, _animTime);
	}
}
