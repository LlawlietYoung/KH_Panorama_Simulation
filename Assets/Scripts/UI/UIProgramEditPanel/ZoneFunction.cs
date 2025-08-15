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
	public partial class ZoneFunction : UIElement
	{
		private void Awake()
		{
		}
		public void Init()
		{
			HandleArea_Scene.Init();
			HandleArea_Interaction.Init();
		}
		protected override void OnBeforeDestroy()
		{
		}
	}
}