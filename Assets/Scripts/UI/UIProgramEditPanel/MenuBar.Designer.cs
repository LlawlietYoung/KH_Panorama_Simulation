/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	public partial class MenuBar
	{
		[SerializeField] public UnityEngine.UI.Button Btn_close;
		[SerializeField] public UnityEngine.UI.Button Btn_minwin;
		[SerializeField] public UnityEngine.UI.Button Btn_help;
		[SerializeField] public UnityEngine.UI.Button Btn_NewProgram;
		[SerializeField] public UnityEngine.UI.Button Btn_LoadPrrogram;
		[SerializeField] public UnityEngine.UI.Button Btn_SavePrrogrram;
		[SerializeField] public UnityEngine.UI.Text Tt_programname;

		public void Clear()
		{
			Btn_close = null;
			Btn_minwin = null;
			Btn_help = null;
			Btn_NewProgram = null;
			Btn_LoadPrrogram = null;
			Btn_SavePrrogrram = null;
			Tt_programname = null;
		}

		public override string ComponentName
		{
			get { return "MenuBar";}
		}
	}
}
