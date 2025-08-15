/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	public partial class Module_ImageSelect_ForClick
	{
		[SerializeField] public UnityEngine.UI.Button Btn_normal;
		[SerializeField] public UnityEngine.UI.Button Btn_press;
		[SerializeField] public UnityEngine.UI.Toggle Tg_flash;
		[SerializeField] public UnityEngine.UI.Toggle Tg_sound;
		[SerializeField] public UnityEngine.UI.Toggle Tg_transparent;
		[SerializeField] public UnityEngine.UI.Toggle Tg_hideonstart;

		public void Clear()
		{
			Btn_normal = null;
			Btn_press = null;
			Tg_flash = null;
			Tg_sound = null;
			Tg_transparent = null;
			Tg_hideonstart = null;
		}

		public override string ComponentName
		{
			get { return "Module_ImageSelect_ForClick";}
		}
	}
}
