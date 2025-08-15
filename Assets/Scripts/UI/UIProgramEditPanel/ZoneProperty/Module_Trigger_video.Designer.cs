/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	public partial class Module_Trigger_video
	{
		[SerializeField] public UnityEngine.UI.Toggle Tg_TriggerTargetType_load;
		[SerializeField] public UnityEngine.UI.Text Tt_result_load;
		[SerializeField] public UnityEngine.UI.Button Btn_select_load;
		[SerializeField] public UnityEngine.UI.Toggle Tg_TriggerTargetType_answer;
		[SerializeField] public UnityEngine.UI.Text Tt_result_answer;
		[SerializeField] public UnityEngine.UI.Button Btn_select_answer;

		public void Clear()
		{
			Tg_TriggerTargetType_load = null;
			Tt_result_load = null;
			Btn_select_load = null;
			Tg_TriggerTargetType_answer = null;
			Tt_result_answer = null;
			Btn_select_answer = null;
		}

		public override string ComponentName
		{
			get { return "Module_Trigger_video";}
		}
	}
}
