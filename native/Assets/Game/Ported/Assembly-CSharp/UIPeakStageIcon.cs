// Ported from the 2.1 arm64 build (UIPeakStageIcon). All methods ported, incl. the .ctor's color initializers
// (float literals read from the .so: 0.275/0.133/0.039, 0.98/0.753, 0.329/0.161/0.047).
using UnityEngine;
using UnityEngine.UI;

public class UIPeakStageIcon : MonoBehaviour
{
	public Text TextNO;

	public Text TextName;

	public Image ImageOn;

	private Color _TextNOColorOn = new Color(1f, 1f, 1f);

	private Color _TextNOColorOff = new Color(0.275f, 0.133f, 0.039f);

	private Color _TextNameColorOn = new Color(1f, 0.98f, 0.753f);

	private Color _TextNameColorOff = new Color(0.329f, 0.161f, 0.047f);

	private void Start()
	{
	}

	public void Init(int stage, string name)
	{
		TextNO.text = stage.ToString();
		TextName.text = name.ToString();
	}

	public void Active()
	{
		ImageOn.gameObject.SetActive(true);
		TextNO.color = _TextNOColorOn;
		TextName.color = _TextNameColorOn;
	}

	public void UnActive()
	{
		ImageOn.gameObject.SetActive(false);
		TextNO.color = _TextNOColorOff;
		TextName.color = _TextNameColorOff;
	}
}
