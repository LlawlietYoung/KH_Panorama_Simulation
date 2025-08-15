using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	// Generate Id:a1e79dcd-6e52-4f40-9745-9dc1c9d04c28
	public partial class UIMenuPanel
	{
		public const string Name = "UIMenuPanel";
		
		[SerializeField]
		public LeftMenu Menu_LeftMenu;
		[SerializeField]
		public UnityEngine.UI.Dropdown Dropdown_sort;
		[SerializeField]
		public UnityEngine.UI.InputField InputField_filter;
		[SerializeField]
		public UnityEngine.UI.ScrollRect ScrollViewPrograms;
		[SerializeField]
		public RectTransform ProgramContent;
		
		private UIMenuPanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			Menu_LeftMenu = null;
			Dropdown_sort = null;
			InputField_filter = null;
			ScrollViewPrograms = null;
			ProgramContent = null;
			
			mData = null;
		}
		
		public UIMenuPanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		UIMenuPanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new UIMenuPanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
