// Ported from the 2.1 arm64 build (BattleCardTipItem). All methods ported.
using Game.Manager;
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

public class BattleCardTipItem : RecycleAsset
{
	public Text txtName;

	public Image imgTitleBg;

	public Image imgIcon;

	public Text txtDesc;

	public RectTransform root;

	public int RootHeightOffset = 50;

	private const string DEFAULT_BACKGROUND_PATH = "UI_Common_CardInfoBg";

	private const string BELONG_TO_HERO_TYPE_BACKGROUND_PATH = "UI_Common_CardTypeBg";

	private float oldDescHeight;

	private float oldRootHeight;

	private float _initDescHeight;

	private float _initRootHeight;

	private int RootTypeHeight = 56;

	private float topOffset = -22f;

	private Animator _anim;

	private float _animTime = 5f;

	private void Awake()
	{
		_anim = GetComponent<Animator>();
		_initDescHeight = txtDesc.rectTransform.sizeDelta.y;
		_initRootHeight = root.sizeDelta.y;
	}

	public override void OnRecycle()
	{
		CancelInvoke("ShowAnimLoop");
		_anim.enabled = false;
	}

	public override void OnReset()
	{
		base.OnReset();
		txtName.text = string.Empty;
		txtDesc.text = string.Empty;
		oldDescHeight = _initDescHeight;
		oldRootHeight = _initRootHeight;
		base.transform.localEulerAngles = Vector3.zero;
		RefreshTitleBg(LoadConfigMgr.GetResourceCode("UI_Common_CardInfoBg"), "#ffffff");
		txtName.rectTransform.anchoredPosition = new Vector2(txtName.rectTransform.anchoredPosition.x, topOffset);
		imgIcon.rectTransform.anchoredPosition = new Vector2(imgIcon.rectTransform.anchoredPosition.x, topOffset);
	}

	private void ShowAnim()
	{
		if (Singleton<TutorialModel>.Ref().IsTutorialLevel() && base.gameObject.activeSelf && base.gameObject.activeInHierarchy)
		{
			_anim.enabled = true;
			CancelInvoke("ShowAnimLoop");
			InvokeRepeating("ShowAnimLoop", 0f, _animTime);
		}
	}

	private void ShowAnimLoop()
	{
		if (base.gameObject.activeSelf && base.gameObject.activeInHierarchy)
		{
			_anim.Play("UI_Common_Card_Tip_Item_anim", -1, 0f);
		}
		ShowAnimCancel();
	}

	private void ShowAnimCancel()
	{
		if (!base.gameObject.activeSelf || !base.gameObject.activeInHierarchy)
		{
			CancelInvoke("ShowAnimLoop");
		}
	}

	public void FillUI(string name, string icon, string desc = "")
	{
		txtName.text = name;
		txtDesc.text = desc;
		if (string.IsNullOrEmpty(icon))
		{
			imgIcon.gameObject.SetActive(false);
			return;
		}
		Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(icon);
		if (sprite != null)
		{
			imgIcon.gameObject.SetActive(true);
			imgIcon.sprite = sprite;
		}
	}

	public void RefreshTitleBg(string imgPath, string colorStr)
	{
		Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(imgPath);
		if (sprite != null)
		{
			imgTitleBg.sprite = sprite;
		}
		ColorUtility.TryParseHtmlString(colorStr, out Color color);
		imgTitleBg.color = color;
	}

	public void SetColoredTitleBg(string color)
	{
		RefreshTitleBg(LoadConfigMgr.GetResourceCode("UI_Common_CardTypeBg"), color);
	}

	public void Refresh()
	{
		bool noDesc = string.IsNullOrEmpty(txtDesc.text);
		Vector2 rootSize = root.sizeDelta;
		if (noDesc)
		{
			root.sizeDelta = new Vector2(rootSize.x, RootTypeHeight);
			txtName.rectTransform.anchoredPosition = new Vector2(txtName.rectTransform.anchoredPosition.x, topOffset + -4f);
			imgIcon.rectTransform.anchoredPosition = new Vector2(imgIcon.rectTransform.anchoredPosition.x, topOffset + -4f);
		}
		else
		{
			root.sizeDelta = new Vector2(rootSize.x, oldRootHeight + (txtDesc.preferredHeight - oldDescHeight) + RootHeightOffset);
			txtDesc.rectTransform.sizeDelta = new Vector2(txtDesc.rectTransform.sizeDelta.x, txtDesc.preferredHeight);
		}
		ShowAnim();
	}
}
