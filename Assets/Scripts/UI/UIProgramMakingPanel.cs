using UnityEngine;
using UnityEngine.UI;
using QFramework;
using SFB;
using System.Collections.Generic;
using System;
using UnityEditor;

namespace KH_Panorama
{
	public class UIProgramMakingPanelData : UIPanelData
	{
	}
	public partial class UIProgramMakingPanel : UIPanel
	{
		//预制体
		public SourceItem SourceItem_Image, SourceItem_Video;

		private List<SourceItem> sourceItems = new List<SourceItem>();

        protected override void OnInit(IUIData uiData = null)
		{
			mData = uiData as UIProgramMakingPanelData ?? new UIProgramMakingPanelData();
			// please add init code here
			Btn_PanoramaPic.onClick.AddListener(() =>
			{
                var extensions = new[] {
                new ExtensionFilter("Image Files", "png", "jpg", "jpeg" )
				};
                string[] urls = StandaloneFileBrowser.OpenFilePanel("选择2:1全景图", "", extensions, true);
				if (urls != null && urls.Length > 0 )
				{
					for (int i = 0; i < urls.Length; i++)
					{
						SourceItem so = Instantiate(SourceItem_Image, Content_SourceList);
						so.BindSourceURL = urls[i];
                        so.GetComponent<Toggle>().group = Content_SourceList.GetComponent<ToggleGroup>();
						Guid guid = Guid.NewGuid();
						so.Uniqueguid = guid.ToString();
						so.Init();
                    }
				}
            });
			Btn_PanoramaVideo.onClick.AddListener(() =>
			{
                var extensions = new[] {
                new ExtensionFilter("Videos", "mp4", "mkv")
                };
                string[] urls = StandaloneFileBrowser.OpenFilePanel("选择2:1全景视频", "", extensions, true);
                if (urls != null && urls.Length > 0)
                {
                    for (int i = 0; i < urls.Length; i++)
                    {
                        SourceItem so = Instantiate(SourceItem_Video, Content_SourceList);
                        so.BindSourceURL = urls[i];
                        so.GetComponent<Toggle>().group = Content_SourceList.GetComponent<ToggleGroup>();
                        Guid guid = Guid.NewGuid();
                        so.Uniqueguid = guid.ToString();
                        so.Init();
                    }
                }
            });
		}
		
		protected override void OnOpen(IUIData uiData = null)
		{
		}
		
		protected override void OnShow()
		{
		}
		
		protected override void OnHide()
		{
		}
		
		protected override void OnClose()
		{
		}
	}
}
