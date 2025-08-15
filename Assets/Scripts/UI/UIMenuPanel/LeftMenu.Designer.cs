/****************************************************************************
 * 2025.7 MS-XVRBFNPAPWUI
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	public partial class LeftMenu
	{
		[SerializeField] public UnityEngine.UI.Button Btn_new_program;

		public void Clear()
		{
			Btn_new_program = null;
		}

		public override string ComponentName
		{
			get { return "LeftMenu";}
		}
	}
}
