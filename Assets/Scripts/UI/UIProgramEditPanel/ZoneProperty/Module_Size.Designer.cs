/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	public partial class Module_Size
	{
		[SerializeField] public UnityEngine.UI.Toggle Tg_Lock;
		[SerializeField] public UnityEngine.UI.InputField IF_Width;
		[SerializeField] public UnityEngine.UI.InputField IF_Height;
		[SerializeField] public UnityEngine.UI.InputField IF_X;
		[SerializeField] public UnityEngine.UI.InputField IF_Y;
		[SerializeField] public UnityEngine.UI.InputField IF_R;

		public void Clear()
		{
			Tg_Lock = null;
			IF_Width = null;
			IF_Height = null;
			IF_X = null;
			IF_Y = null;
			IF_R = null;
		}

		public override string ComponentName
		{
			get { return "Module_Size";}
		}
	}
}
