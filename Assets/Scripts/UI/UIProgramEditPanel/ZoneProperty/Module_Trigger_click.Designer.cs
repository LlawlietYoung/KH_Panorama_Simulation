/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	public partial class Module_Trigger_click
	{
		[SerializeField] public UnityEngine.UI.Toggle Tg_TriggerTargetType_Interation;
		[SerializeField] public UnityEngine.UI.Text Tt_result_Interation;
		[SerializeField] public UnityEngine.UI.Button Btn_select_Interation;
		[SerializeField] public UnityEngine.UI.Toggle Tg_TriggerTargetType_load;
		[SerializeField] public UnityEngine.UI.Text Tt_result_load;
		[SerializeField] public UnityEngine.UI.Button Btn_select_load;
		[SerializeField] public UnityEngine.UI.Toggle Tg_TriggerTargetType_answer;
		[SerializeField] public UnityEngine.UI.Text Tt_result_answer;
		[SerializeField] public UnityEngine.UI.Button Btn_select_answer;
		[SerializeField] public UnityEngine.UI.Toggle Tg_TriggerTargetType_scene;
		[SerializeField] public UnityEngine.UI.Text Tt_result_scene;
		[SerializeField] public UnityEngine.UI.Button Btn_select_scene;

		public void Clear()
		{
			Tg_TriggerTargetType_Interation = null;
			Tt_result_Interation = null;
			Btn_select_Interation = null;
			Tg_TriggerTargetType_load = null;
			Tt_result_load = null;
			Btn_select_load = null;
			Tg_TriggerTargetType_answer = null;
			Tt_result_answer = null;
			Btn_select_answer = null;
			Tg_TriggerTargetType_scene = null;
			Tt_result_scene = null;
			Btn_select_scene = null;
		}

		public override string ComponentName
		{
			get { return "Module_Trigger_click";}
		}
	}
}
