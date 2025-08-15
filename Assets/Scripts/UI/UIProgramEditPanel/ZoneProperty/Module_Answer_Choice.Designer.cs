/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	public partial class Module_Answer_Choice
	{
		[SerializeField] public UnityEngine.UI.InputField IF_vidoefile;
		[SerializeField] public UnityEngine.UI.Button Btn_select;
		[SerializeField] public UnityEngine.UI.InputField IF_Question;
		[SerializeField] public RectTransform Choices;
		[SerializeField] public UnityEngine.UI.Button Btm_add;
		[SerializeField] public UnityEngine.UI.Dropdown Dd_rightanswer;

		public void Clear()
		{
			IF_vidoefile = null;
			Btn_select = null;
			IF_Question = null;
			Choices = null;
			Btm_add = null;
			Dd_rightanswer = null;
		}

		public override string ComponentName
		{
			get { return "Module_Answer_Choice";}
		}
	}
}
