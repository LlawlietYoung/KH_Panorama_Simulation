/****************************************************************************
 * 2025.7 MS-XVRBFNPAPWUI
 ****************************************************************************/

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	public enum CategoryType
	{
		Click,
		Drag,
		Password
	}
	public partial class Zone_Category : UIElement
	{

		private void Awake()
		{
		}
		public void Init()
		{
			Tg_interactionitem_click.OnDoublueClick.AddListener(() =>
			{
				AddCategoryElement(CategoryType.Click);

			});
			Tg_interactionitem_drag.OnDoublueClick.AddListener(() =>
			{
				AddCategoryElement(CategoryType.Drag);
			});
			Tg_interactionitem_password.OnDoublueClick.AddListener(() =>
			{
				AddCategoryElement(CategoryType.Password);
			});
		}
		private void AddCategoryElement(CategoryType categoryType)
		{
			Debug.Log("Ìí¼Ó½»»¥¿Ø¼þ");
			EnumEventSystem.Global.Send(UIEventID.SpawnInteractionElement, categoryType);
			switch (categoryType)
			{
				case CategoryType.Click:
					break;
				case CategoryType.Drag:
					break;
				case CategoryType.Password:
					break;
				default:
					break;
			}
		}
		protected override void OnBeforeDestroy()
		{
		}
	}
}