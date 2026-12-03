// Ported from the 2.1 arm64 build (Game.UI.Logic.GameSystemInfo). All methods ported, incl. the ctor's initializers
// (PingFrequency = BatteryFrequency = 5, _ip = ""). Thresholds read from the .so: battery 0.2 / 0.1, ping ms factor 1000.
using Game.Controller;
using Game.Manager;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class GameSystemInfo : MonoBehaviour
	{
		public RectTransform BatteryBody;

		public Image ImgBattery;

		public Image ImgWifi;

		public Text TextTime;

		private Vector2 _batterySize;

		public int PingFrequency = 5;

		public int BatteryFrequency = 5;

		public string _ip = string.Empty;

		private int _delayTime;

		private Sprite[] _wifiSprites;

		private Sprite[] _batterySprites;

		private float _BatteryCheckStartTime;

		private void Start()
		{
			if (TextTime != null)
			{
				TextTime.gameObject.SetActive(false);
			}
			_batterySize = BatteryBody.sizeDelta;
			_ip = Singleton<LoginController>.Ref().GetServerIP();
			_BatteryCheckStartTime = 0f;
			LoadWifiSprite();
		}

		private void Update()
		{
			UpdateBatteryBar();
			UpdateWifi();
		}

		private void LoadWifiSprite()
		{
			_wifiSprites = new Sprite[3]
			{
				UITools.LoadObject<Sprite>(LoadConfigMgr.GetResourceCode(Constant.IMG_WIFI_0)),
				UITools.LoadObject<Sprite>(LoadConfigMgr.GetResourceCode(Constant.IMG_WIFI_1)),
				UITools.LoadObject<Sprite>(LoadConfigMgr.GetResourceCode(Constant.IMG_WIFI_2))
			};
			_batterySprites = new Sprite[3]
			{
				UITools.LoadObject<Sprite>(LoadConfigMgr.GetResourceCode(Constant.IMG_Battery_0)),
				UITools.LoadObject<Sprite>(LoadConfigMgr.GetResourceCode(Constant.IMG_Battery_1)),
				UITools.LoadObject<Sprite>(LoadConfigMgr.GetResourceCode(Constant.IMG_Battery_2))
			};
		}

		private void UpdateBatteryBar()
		{
			if (Time.time - _BatteryCheckStartTime < (float)BatteryFrequency)
			{
				return;
			}
			_BatteryCheckStartTime = Time.time;
			float num = 1f;
			if (SystemInfo.batteryStatus != BatteryStatus.Unknown)
			{
				num = SystemInfo.batteryLevel;
				if (!(num >= 0f))
				{
					return;
				}
			}
			SetBatteryColor(num);
			BatteryBody.sizeDelta = new Vector2(num * _batterySize.x, _batterySize.y);
		}

		private void SetBatteryColor(float value)
		{
			if (value > 0.2f)
			{
				ImgBattery.sprite = _batterySprites[0];
			}
			else if (value > 0.1f)
			{
				ImgBattery.sprite = _batterySprites[1];
			}
			else
			{
				ImgBattery.sprite = _batterySprites[2];
			}
		}

		private void UpdateWifi()
		{
			if (Application.internetReachability == NetworkReachability.NotReachable || UpdateHeartbeat.PingTime < 0f)
			{
				SetWifiColor(999);
				return;
			}
			_delayTime = (int)(UpdateHeartbeat.PingTime * 1000f);
			SetWifiColor(_delayTime);
		}

		private void SetWifiColor(int pingValue)
		{
			if (pingValue > 350)
			{
				ImgWifi.sprite = _wifiSprites[0];
			}
			else if (pingValue > 150)
			{
				ImgWifi.sprite = _wifiSprites[1];
			}
			else
			{
				ImgWifi.sprite = _wifiSprites[2];
			}
		}
	}
}
