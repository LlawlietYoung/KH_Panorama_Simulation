/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	public partial class Trigger_Elements_SelectPanel
	{
		[SerializeField] public UnityEngine.UI.Text tt_title;
		[SerializeField] public UnityEngine.UI.Button Btn_close;
		[SerializeField] public RectTransform Content;

		public void Clear()
		{
			tt_title = null;
			Btn_close = null;
			Content = null;
		}

		public override string ComponentName
		{
			get { return "Trigger_Elements_SelectPanel";}
		}
	}
}
