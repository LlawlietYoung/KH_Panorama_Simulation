/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	public partial class Module_Title
	{
		[SerializeField] public UnityEngine.UI.Text Tt_widget_type;
		[SerializeField] public UnityEngine.UI.InputField IF_Widget_Name;

		public void Clear()
		{
			Tt_widget_type = null;
			IF_Widget_Name = null;
		}

		public override string ComponentName
		{
			get { return "Module_Title";}
		}
	}
}
