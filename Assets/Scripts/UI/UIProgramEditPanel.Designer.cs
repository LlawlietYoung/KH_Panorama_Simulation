using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	// Generate Id:9b8f14a2-9439-4f9b-9452-f8153df5dbc8
	public partial class UIProgramEditPanel
	{
		public const string Name = "UIProgramEditPanel";
		
		[SerializeField]
		public ZonePreview ZonePreview;
		[SerializeField]
		public MenuBar MenuBar;
		[SerializeField]
		public ZoneFunction ZoneFunction;
		[SerializeField]
		public UnityEngine.UI.ScrollRect Scroll_ZoneProperty;
		[SerializeField]
		public ZoneProperty ZoneProperty;
		[SerializeField]
		public ZoneLogic ZoneLogic;
		[SerializeField]
		public Trigger_Elements_SelectPanel Trigger_Elements_SelectPanel;
		
		private UIProgramEditPanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			ZonePreview = null;
			MenuBar = null;
			ZoneFunction = null;
			Scroll_ZoneProperty = null;
			ZoneProperty = null;
			ZoneLogic = null;
			Trigger_Elements_SelectPanel = null;
			
			mData = null;
		}
		
		public UIProgramEditPanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		UIProgramEditPanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new UIProgramEditPanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
