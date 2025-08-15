/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	public partial class Zone_Category
	{
		[SerializeField] public DoubleClicker Tg_interactionitem_click;
		[SerializeField] public DoubleClicker Tg_interactionitem_drag;
		[SerializeField] public DoubleClicker Tg_interactionitem_password;

		public void Clear()
		{
			Tg_interactionitem_click = null;
			Tg_interactionitem_drag = null;
			Tg_interactionitem_password = null;
		}

		public override string ComponentName
		{
			get { return "Zone_Category";}
		}
	}
}
