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
	public enum QuestionType
	{
        MultipleChoiceTask
    }
	public partial class Zone_Question : UIElement
	{
		private void Awake()
		{
		}
		public void Init()
		{
			Btn_select.onClick.AddListener(() =>
			{
				EnumEventSystem.Global.Send(UIEventID.SpawnAnsweringModule,QuestionType.MultipleChoiceTask);
			});
		}
		protected override void OnBeforeDestroy()
		{
		}
	}
}