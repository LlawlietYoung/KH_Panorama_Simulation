using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	// Generate Id:e03122c1-97ec-489a-8471-1b754195ecb8
	public partial class UICreateProgramPanel
	{
		public const string Name = "UICreateProgramPanel";
		
		[SerializeField]
		public UnityEngine.UI.Button Btn_close;
		[SerializeField]
		public UnityEngine.UI.InputField If_scenename;
		[SerializeField]
		public UnityEngine.UI.Button If_directory;
		[SerializeField]
		public UnityEngine.UI.Button Btn_create;
		[SerializeField]
		public UnityEngine.UI.Button Btn_cancel;
		
		private UICreateProgramPanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			Btn_close = null;
			If_scenename = null;
			If_directory = null;
			Btn_create = null;
			Btn_cancel = null;
			
			mData = null;
		}
		
		public UICreateProgramPanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		UICreateProgramPanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new UICreateProgramPanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
