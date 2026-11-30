// Ported: all. Nothing left PORT?.
namespace Game.UI.UIMgr
{
	public class Intent
	{
		public const int ACTION_TOUCH_NONE = 1;

		public const int ACTION_TOUCH_BLOCK = 2;

		public const int ACTION_TOUCH_CLOSE = 4;

		public const int ACTION_BG_NONE = 8;

		public const int ACTION_BG_GRAY = 16;

		public const int ACTION_BG_BLUR = 32;

		public const int ACTION_ANIM_NONE = 64;

		public const int ACTION_ANIM_SCALE = 128;

		public const int ACTION_FLAG_NONE = 256;

		public const int ACTION_FLAG_NEW = 512;

		public const int ACTION_MASK_ALL = 1024;

		public const int ACTION_ROOT_LAYER = 2048;

		public const int ACTION_NOT_AUTO_CLOSE_LAYER = 4096;

		public const int ACTION_DONOT_STORE = 8192;

		public const int ACTION_USE_ACTIVE = 16384;

		public const int ACTION_RESTORE_DATA = 32768;

		public const int lAYER_ORDER_INDEX_TOP1 = 10000;

		public int RequestCode = -1;

		public int ResultCode = -1;

		private Bundle _mBundle;

		private Bundle _mBundleOutState;

		private int _mAction;

		private int _mOrderIndex;

		private int _mBaseOrderIndex;

		public LayerType LayerType { get; private set; }

		public Intent ParentIntent { get; set; }

		public Intent ResultData { get; set; }

		public Intent()
		{
		}

		public Intent(LayerType type)
		{
			LayerType = type;
		}

		public void SetAction(int actionName)
		{
			_mAction |= actionName;
		}

		public int RemoveAction(int actionName)
		{
			_mAction &= ~actionName;
			return _mAction;
		}

		public void RemoveAllAction()
		{
			_mAction = 0;
		}

		public bool CheckAction(int actionName)
		{
			return (_mAction | actionName) == _mAction;
		}

		public void SetLayerType(LayerType type)
		{
			LayerType = type;
		}

		public void SetBaseOrderIndex(int baseOrderIndex)
		{
			_mBaseOrderIndex = baseOrderIndex;
		}

		public int GetBaseOrderIndex()
		{
			return _mBaseOrderIndex;
		}

		public void SetOrderIndex(int index)
		{
			_mOrderIndex = index + _mBaseOrderIndex + 10;
		}

		public int GetOrderIndex()
		{
			return _mOrderIndex;
		}

		public Intent PutExtras(Bundle bundle)
		{
			_mBundle = bundle;
			return this;
		}

		public Bundle GetExtras()
		{
			return _mBundle;
		}

		public Intent CheckOutState()
		{
			if (_mBundleOutState != null && !_mBundleOutState.HaveData())
			{
				_mBundleOutState = null;
			}
			return this;
		}

		public Bundle GetOutState()
		{
			return _mBundleOutState;
		}

		public Bundle NewOutState()
		{
			if (_mBundleOutState == null)
			{
				_mBundleOutState = new Bundle();
			}
			return _mBundleOutState;
		}

		internal void LoadAssets()
		{
		}

		internal void UnLoadAssets()
		{
		}
	}
}
