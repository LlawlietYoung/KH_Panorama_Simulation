using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	// Generate Id:213a84c5-19aa-411b-8ea5-46d981857c11
	public partial class UICreateScenePanel
	{
		public const string Name = "UICreateScenePanel";
		
		[SerializeField]
		public UnityEngine.UI.InputField If_scenename;
		[SerializeField]
		public UnityEngine.UI.Button Btn_close;
		[SerializeField]
		public UnityEngine.UI.Button Btn_search;
		[SerializeField]
		public UnityEngine.UI.Button Btn_directory;
		[SerializeField]
		public UnityEngine.UI.ScrollRect FileList;
		[SerializeField]
		public RectTransform Content;
		[SerializeField]
		public UnityEngine.UI.Button Btn_confirm;
		
		private UICreateScenePanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			If_scenename = null;
			Btn_close = null;
			Btn_search = null;
			Btn_directory = null;
			FileList = null;
			Content = null;
			Btn_confirm = null;
			
			mData = null;
		}
		
		public UICreateScenePanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		UICreateScenePanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new UICreateScenePanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
