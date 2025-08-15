/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	public partial class Module_ImageSelect_fordragitem
	{
		[SerializeField] public UnityEngine.UI.Button Btn_normal;
		[SerializeField] public UnityEngine.UI.Toggle Tg_tranparent;

		public void Clear()
		{
			Btn_normal = null;
			Tg_tranparent = null;
		}

		public override string ComponentName
		{
			get { return "Module_ImageSelect_fordragitem";}
		}
	}
}
