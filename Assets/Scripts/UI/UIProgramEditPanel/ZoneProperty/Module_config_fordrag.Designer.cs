/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	public partial class Module_config_fordrag
	{
		[SerializeField] public UnityEngine.UI.RawImage Btn_normal;
		[SerializeField] public UnityEngine.UI.Toggle Tg_hideonstart;

		public void Clear()
		{
			Btn_normal = null;
			Tg_hideonstart = null;
		}

		public override string ComponentName
		{
			get { return "Module_config_fordrag";}
		}
	}
}
