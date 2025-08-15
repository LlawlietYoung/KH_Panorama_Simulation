/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	public partial class Zone_Load
	{
		[SerializeField] public UnityEngine.UI.Button Btn_video;
		[SerializeField] public UnityEngine.UI.Button Btn_picture;
		[SerializeField] public UnityEngine.UI.Button Btn_text;
		[SerializeField] public UnityEngine.UI.Button Btn_audio;
		[SerializeField] public UnityEngine.UI.Button Btn_file;
		[SerializeField] public UnityEngine.UI.Button Btn_url;

		public void Clear()
		{
			Btn_video = null;
			Btn_picture = null;
			Btn_text = null;
			Btn_audio = null;
			Btn_file = null;
			Btn_url = null;
		}

		public override string ComponentName
		{
			get { return "Zone_Load";}
		}
	}
}
