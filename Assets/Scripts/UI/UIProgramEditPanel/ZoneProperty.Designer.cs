/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	public partial class ZoneProperty
	{
		[SerializeField] public Module_Title Module_Title;
		[SerializeField] public Module_Size Module_Size;
		[SerializeField] public Module_ImageSelect_ForClick Module_ImageSelect_ForClick;
		[SerializeField] public Module_ImageSelect Module_ImageSelect;
		[SerializeField] public Module_TextConfig Module_TextConfig;
		[SerializeField] public Module_VideoSelect Module_VideoSelect;
		[SerializeField] public Module_Trigger_click Module_Trigger_click;
		[SerializeField] public Module_Trigger_video Module_Trigger_video;
		[SerializeField] public Module_Answer_Choice Module_Answer_Choice;
		[SerializeField] public Module_Trigger_ChoiceResult Module_Trigger_ChoiceResult;
		[SerializeField] public Module_ImageSelect_fordragitem Module_ImageSelect_fordragitem;
		[SerializeField] public Module_config_fordrag Module_config_fordrag;

		public void Clear()
		{
			Module_Title = null;
			Module_Size = null;
			Module_ImageSelect_ForClick = null;
			Module_ImageSelect = null;
			Module_TextConfig = null;
			Module_VideoSelect = null;
			Module_Trigger_click = null;
			Module_Trigger_video = null;
			Module_Answer_Choice = null;
			Module_Trigger_ChoiceResult = null;
			Module_ImageSelect_fordragitem = null;
			Module_config_fordrag = null;
		}

		public override string ComponentName
		{
			get { return "ZoneProperty";}
		}
	}
}
