/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	public partial class Handler : UIElement
	{
		private void Awake()
		{
		}
		public void Init()
		{
			Tg_editmode.onValueChanged.AddListener(b =>
			{
				if(b)
				{
					EnumEventSystem.Global.Send(UIEventID.SwitchViewMode, ViewMode.Edit);
				}
			});
			Tg_priview.onValueChanged.AddListener(b =>
			{
				if(b)
				{
					EnumEventSystem.Global.Send(UIEventID.SwitchViewMode, ViewMode.Preview);
                    EnumEventSystem.Global.Send(UIEventID.OpenPropertyPanel);
                }
			});
		}
		public void OpenAsImageScene()
		{
			Video_PlayHandle.Hide();
		}
		public void OpenAsVideoScene()
		{
			Video_PlayHandle.Show();
		}
		protected override void OnBeforeDestroy()
		{
		}
	}
}