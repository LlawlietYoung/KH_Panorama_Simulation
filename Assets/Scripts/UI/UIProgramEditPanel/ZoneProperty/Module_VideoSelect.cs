/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using QFramework;
using SFB;
using RenderHeads.Media.AVProVideo;

namespace KH_Panorama
{
	public partial class Module_VideoSelect : UIElement, IPropertyModule
    {
        [SerializeField]
        private PropertyLayer propertyLayer;
        public PropertyLayer PropertyLayer => propertyLayer;

        private void Awake()
		{
		}
		public void Init()
		{
			Btn_select.onClick.AddListener(() =>
			{
                var extensions = new[] {
                new ExtensionFilter("Video Files", "mp4", "mkv"),
				};
                string[] files = StandaloneFileBrowser.OpenFilePanel("Ñ¡ÔñÊÓÆµ", "", extensions, false);
				if(files != null && files.Length > 0)
				{
                    IF_vidoefile.SetTextWithoutNotify(files[0]);
					Thumbnail.Player.OpenMedia(MediaPathType.AbsolutePathOrURL, files[0], false);
                    EnumEventSystem.Global.Send(UIEventID.VideoConfig, "SelectVideoFile", files[0]);
				}
			});
            EnumEventSystem.Global.Register(UIEventID.CallVideoConfigProperty, (id, pars) =>
            {
                Open();
                string url = Convert.ToString(pars[0]);
                Thumbnail.Player.CloseMedia();
                IF_vidoefile.SetTextWithoutNotify(url);
                if (!string.IsNullOrEmpty(url))
                {
                    Thumbnail.Player.OpenMedia(MediaPathType.AbsolutePathOrURL, Convert.ToString(pars[0]), false);
                }
            });
            Tg_FullScreen.onValueChanged.AddListener(b =>
            {
                EnumEventSystem.Global.Send(UIEventID.VideoConfig, "FullScreen", b);
            });
		}
		protected override void OnBeforeDestroy()
		{
		}

        public void Open()
        {
            Show();
        }

        public void Close()
        {
            this.Hide();
        }
    }
}