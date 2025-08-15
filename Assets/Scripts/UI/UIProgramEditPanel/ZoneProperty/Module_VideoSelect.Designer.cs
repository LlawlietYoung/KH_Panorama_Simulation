/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	public partial class Module_VideoSelect
	{
		[SerializeField] public UnityEngine.UI.Button Btn_select;
		[SerializeField] public UnityEngine.UI.InputField IF_vidoefile;
		[SerializeField] public RenderHeads.Media.AVProVideo.DisplayUGUI Thumbnail;
		[SerializeField] public UnityEngine.UI.Toggle Tg_FullScreen;

		public void Clear()
		{
			Btn_select = null;
			IF_vidoefile = null;
			Thumbnail = null;
			Tg_FullScreen = null;
		}

		public override string ComponentName
		{
			get { return "Module_VideoSelect";}
		}
	}
}
