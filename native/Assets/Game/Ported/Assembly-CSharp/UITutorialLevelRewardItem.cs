// Ported from the 2.1 arm64 build (UITutorialLevelRewardItem). All methods ported, incl. the .ctor
// (PrefabCardCellPath, _initEulerAngles = (0, 0, -18)) and <PlayRewardAnim>b__12_0. Revival: none needed.
using DG.Tweening;
using Game.Manager;
using Game.Model;
using Game.UI.Logic;
using Tools;
using UnityEngine;

public class UITutorialLevelRewardItem : MonoBehaviour
{
	private readonly string PrefabCardCellPath = "UI_Common_CardCell_Prefab";

	public Transform CardDetailTrans;

	public CanvasGroup CanvasGrp;

	public GameObject EffectObj;

	private const float ALPHA_FADE_TIME = 0.3f;

	private const float ROTATE_TIME = 0.3f;

	private Vector3 _initEulerAngles = new Vector3(0f, 0f, -18f);

	private CardModel.CardDetail _cardDetail;

	private GameObject _cardDetailCellObj;

	public void Init(CardModel.CardDetail cardDetail)
	{
		_cardDetail = cardDetail;
		_cardDetailCellObj = CreateCardItem(cardDetail);
		CanvasGrp.alpha = 0f;
		base.transform.localEulerAngles = _initEulerAngles;
		EffectObj.SetActive(false);
	}

	private void OnDestroy()
	{
		if (_cardDetailCellObj != null)
		{
			GameObjectExpand.Destroy(_cardDetailCellObj, 0f);
		}
	}

	private GameObject CreateCardItem(CardModel.CardDetail cardDetail)
	{
		RecycleAsset recycleAsset = AssetBundleManager.Instance.LoadPrefab<RecycleAsset>(LoadConfigMgr.GetResourceCode(PrefabCardCellPath));
		if (recycleAsset != null)
		{
			UITools.AddChildToParent(CardDetailTrans, recycleAsset.transform);
			recycleAsset.GetComponent<UICardDetailCell>().Init(cardDetail, true, false);
		}
		return recycleAsset.gameObject;
	}

	public void PlayRewardAnim()
	{
		base.transform.DOLocalRotate(Vector3.zero, 0.3f).OnComplete(delegate
		{
			EffectObj.SetActive(true);
		});
		CanvasGrp.DOFade(1f, 0.3f);
	}
}
