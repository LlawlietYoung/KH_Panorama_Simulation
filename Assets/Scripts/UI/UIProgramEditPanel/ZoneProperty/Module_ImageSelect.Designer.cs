/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	public partial class Module_ImageSelect
	{
		[SerializeField] public UnityEngine.UI.Button Btn_normal;
		[SerializeField] public UnityEngine.UI.Toggle Tg_Hide;
		[SerializeField] public UnityEngine.UI.Toggle Tg_StayOnEnd;
		[SerializeField] public UnityEngine.UI.Toggle Tg_FullScreen;
		[SerializeField] public UnityEngine.UI.Image EndConfig;
		[SerializeField] public UnityEngine.UI.Toggle Tg_click_end;
		[SerializeField] public UnityEngine.UI.Toggle Tg_delay_end;
		[SerializeField] public UnityEngine.UI.InputField If_delaytime;

		public void Clear()
		{
			Btn_normal = null;
			Tg_Hide = null;
			Tg_StayOnEnd = null;
			Tg_FullScreen = null;
			EndConfig = null;
			Tg_click_end = null;
			Tg_delay_end = null;
			If_delaytime = null;
		}

		public override string ComponentName
		{
			get { return "Module_ImageSelect";}
		}
	}
}
