using UnityEngine;
using UnityEngine.UI;
using QFramework;
using SFB;
using System;

namespace KH_Panorama
{
	public class UICreateProgramPanelData : UIPanelData
	{
	}
	public partial class UICreateProgramPanel : UIPanel
	{
		private string programDir;
		private string ProgramDir
		{
			get => programDir;
			set
			{
				If_directory.transform.Find("Placeholder").GetComponent<Text>().text = value;
				programDir = value;
            }
        }
		protected override void OnInit(IUIData uiData = null)
		{
			mData = uiData as UICreateProgramPanelData ?? new UICreateProgramPanelData();
			// please add init code here
			Btn_close.onClick.AddListener(CloseSelf);
			Btn_cancel.onClick.AddListener(CloseSelf);
			Btn_create.onClick.AddListener(() =>
			{
				if (string.IsNullOrEmpty(If_scenename.text)) return;
				if (string.IsNullOrEmpty(ProgramDir)) return;
				EnumEventSystem.Global.Send(UIEventID.CreateProgram,If_scenename.text,ProgramDir);
				CloseSelf();
            });
			If_directory.onClick.AddListener(() =>
			{
				string[] dirs = StandaloneFileBrowser.OpenFolderPanel("选择项目位置", "", false);
				if(dirs!= null && dirs.Length > 0)
				{
                    ProgramDir = dirs[0];
                }
			});
		}
		
		protected override void OnOpen(IUIData uiData = null)
		{
            
        }
		
		protected override void OnShow()
		{
		}
		
		protected override void OnHide()
		{
		}
		
		protected override void OnClose()
		{
		}
	}
}
