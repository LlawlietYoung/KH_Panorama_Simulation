/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	public partial class Module_TextConfig
	{
		[SerializeField] public UnityEngine.UI.InputField IF_content;
		[SerializeField] public UnityEngine.UI.InputField If_fontsize;

		public void Clear()
		{
			IF_content = null;
			If_fontsize = null;
		}

		public override string ComponentName
		{
			get { return "Module_TextConfig";}
		}
	}
}
