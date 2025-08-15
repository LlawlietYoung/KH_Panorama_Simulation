/****************************************************************************
 * 2025.7 MS-XVRBFNPAPWUI
 ****************************************************************************/

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using QFramework;
using SFB;

namespace KH_Panorama
{
	public partial class MenuBar : UIElement
	{
		private void Awake()
		{
		}
		public void Init()
		{
			Btn_close.onClick.AddListener(() =>
			{
				Application.Quit();
			});
			Btn_NewProgram.onClick.AddListener(() =>
			{
				UIKit.OpenPanel<UICreateProgramPanel>();
			});
			Btn_LoadPrrogram.onClick.AddListener(() =>
			{

			});
		}
		protected override void OnBeforeDestroy()
		{
		}
	}
}