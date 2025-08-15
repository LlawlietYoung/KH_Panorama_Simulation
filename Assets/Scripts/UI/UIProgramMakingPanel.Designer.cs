using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	// Generate Id:9654633b-1ddd-4bca-8721-4d98b7492106
	public partial class UIProgramMakingPanel
	{
		public const string Name = "UIProgramMakingPanel";
		
		[SerializeField]
		public UnityEngine.UI.Button Btn_PanoramaVideo;
		[SerializeField]
		public UnityEngine.UI.Button Btn_PanoramaPic;
		[SerializeField]
		public UnityEngine.UI.ScrollRect ScrollView_SourceList;
		[SerializeField]
		public RectTransform Content_SourceList;
		
		private UIProgramMakingPanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			Btn_PanoramaVideo = null;
			Btn_PanoramaPic = null;
			ScrollView_SourceList = null;
			Content_SourceList = null;
			
			mData = null;
		}
		
		public UIProgramMakingPanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		UIProgramMakingPanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new UIProgramMakingPanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
