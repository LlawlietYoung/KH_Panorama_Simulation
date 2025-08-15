/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	public partial class Module_Trigger_ChoiceResult
	{
		[SerializeField] public UnityEngine.UI.Toggle Tg_TriggerTargetType_right;
		[SerializeField] public UnityEngine.UI.Text Tt_result_right;
		[SerializeField] public UnityEngine.UI.Button Btn_select_right;
		[SerializeField] public UnityEngine.UI.Toggle Tg_TriggerTargetType_wrong;
		[SerializeField] public UnityEngine.UI.Text Tt_result_wrong;
		[SerializeField] public UnityEngine.UI.Button Btn_select_wrong;

		public void Clear()
		{
			Tg_TriggerTargetType_right = null;
			Tt_result_right = null;
			Btn_select_right = null;
			Tg_TriggerTargetType_wrong = null;
			Tt_result_wrong = null;
			Btn_select_wrong = null;
		}

		public override string ComponentName
		{
			get { return "Module_Trigger_ChoiceResult";}
		}
	}
}
