using UnityEngine;
using UnityEngine.UI;
using QFramework;
using System;

namespace KH_Panorama
{
	public class UIProgramEditPanelData : UIPanelData
	{
	}
	public partial class UIProgramEditPanel : UIPanel
	{
		private MissionProgram MissionProgram;
		protected override void OnInit(IUIData uiData = null)
		{
			mData = uiData as UIProgramEditPanelData ?? new UIProgramEditPanelData();
			// please add init code here
			EnumEventSystem.Global.Register(UIEventID.CreateProgram, OnCreateProgram);
			MenuBar.Init();
			ZoneFunction.Init();
			ZonePreview.Init();
			ZoneProperty.Init();
            Trigger_Elements_SelectPanel.Init();

        }

        private void OnCreateProgram(int id, object[] pars)
        {
			Debug.Log(Convert.ToString(pars[0]));
			Debug.Log(Convert.ToString(pars[1]));
			//MissionProgram = new MissionProgram()
			//{
			//	Name = Convert.ToString(pars[0]),
			//	Directory = Convert.ToString(pars[1]),
			//	CreatDate = DateTime.Now
			//};
			MenuBar.Tt_programname.text = Convert.ToString(pars[0]);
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
