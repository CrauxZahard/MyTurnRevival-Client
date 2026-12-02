// Ported from the 2.1 arm64 build (Game.UI.Logic.UICommonCardFlowEffect). All methods ported.
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UICommonCardFlowEffect : MonoBehaviour
	{
		private float val;

		public bool isEnalbe;

		public float speed = 0.08f;

		private float feqTime = 0.6f;

		public float lastTime;

		private Material mat;

		private Image image;

		private void Awake()
		{
			image = GetComponent<Image>();
			mat = Object.Instantiate(image.material);
		}

		public void Play()
		{
			lastTime = 0f;
			val = 0f;
			isEnalbe = true;
			image.material = mat;
		}

		public void Stop()
		{
			val = 0f;
			isEnalbe = false;
		}

		private void Update()
		{
			if (!isEnalbe)
			{
				return;
			}
			lastTime += Time.deltaTime;
			if (val > 2f && lastTime > feqTime)
			{
				val = 0f;
				lastTime = 0f;
			}
			val += speed;
			mat.SetFloat("_Ints", val);
		}
	}
}
