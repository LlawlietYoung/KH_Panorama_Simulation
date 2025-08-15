/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	public partial class ZoneLogic
	{
		[SerializeField] public UnityEngine.UI.Button Btn_magnify;
		[SerializeField] public UnityEngine.UI.Button Btn_shrink;
		[SerializeField] public UnityEngine.UI.Button Btn_up;
		[SerializeField] public UnityEngine.UI.Button Btn_down;
		[SerializeField] public UnityEngine.UI.Button Btn_left;
		[SerializeField] public UnityEngine.UI.Button Btn_right;
		[SerializeField] public AreaTimeline AreaTimeline;

		public void Clear()
		{
			Btn_magnify = null;
			Btn_shrink = null;
			Btn_up = null;
			Btn_down = null;
			Btn_left = null;
			Btn_right = null;
			AreaTimeline = null;
		}

		public override string ComponentName
		{
			get { return "ZoneLogic";}
		}
	}
}
