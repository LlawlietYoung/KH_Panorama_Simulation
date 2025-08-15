/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	public partial class Zone_Question
	{
		[SerializeField] public UnityEngine.UI.Button Btn_select;
		[SerializeField] public UnityEngine.UI.Button Btn_blank;
		[SerializeField] public UnityEngine.UI.Button Btn_pazzle;
		[SerializeField] public UnityEngine.UI.Button Btn_connect;
		[SerializeField] public UnityEngine.UI.Button Btn_slider;
		[SerializeField] public UnityEngine.UI.Button Btn_drag;
		[SerializeField] public UnityEngine.UI.Button Btn_errorrecovery;

		public void Clear()
		{
			Btn_select = null;
			Btn_blank = null;
			Btn_pazzle = null;
			Btn_connect = null;
			Btn_slider = null;
			Btn_drag = null;
			Btn_errorrecovery = null;
		}

		public override string ComponentName
		{
			get { return "Zone_Question";}
		}
	}
}
