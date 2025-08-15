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
	public partial class HandleArea_Interaction : UIElement
	{
		private void Awake()
		{
		}
		public void Init()
		{
			Zone_Category.Init();
			Zone_Load.Init();
			Zone_Question.Init();
		}
		protected override void OnBeforeDestroy()
		{
		}
	}
}