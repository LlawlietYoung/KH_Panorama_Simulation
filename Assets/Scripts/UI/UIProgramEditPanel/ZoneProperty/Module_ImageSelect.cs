/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using QFramework;
using SFB;

namespace KH_Panorama
{
	public partial class Module_ImageSelect : UIElement, IPropertyModule
    {
        [SerializeField]
        private PropertyLayer propertyLayer;
        public PropertyLayer PropertyLayer => propertyLayer;

        public Texture2D tex_ori;
        private void Awake()
		{
		}
        public void Init()
        {
            Btn_normal.onClick.AddListener(() =>
            {
                var extensions = new[] {
                new ExtensionFilter("Images", "png", "jpg", "jpeg")
                };
                string[] dirs = StandaloneFileBrowser.OpenFilePanel("选择图片", "", extensions, false);
                if(dirs != null && dirs.Length != 0)
                {
                    Btn_normal.GetComponent<RawImage>().texture = SimulationManager.Instance.GetTextureByPath(dirs[0]);
                    EnumEventSystem.Global.Send(UIEventID.LoadImageConfig,"selectimagefile",dirs[0]);
                }
            });
            Tg_FullScreen.onValueChanged.AddListener(b =>
            {
                EnumEventSystem.Global.Send(UIEventID.LoadImageConfig, "FullScreen", b);
            });
            Tg_click_end.onValueChanged.AddListener(b =>
            {
                if (b) EnumEventSystem.Global.Send(UIEventID.LoadImageConfig, "EndMode", ImageEndMode.click);
            });
            Tg_delay_end.onValueChanged.AddListener(b =>
            {
                if (b) EnumEventSystem.Global.Send(UIEventID.LoadImageConfig, "EndMode", ImageEndMode.delay);
            });
            If_delaytime.onSubmit.AddListener(v =>
            {
                EnumEventSystem.Global.Send(UIEventID.LoadImageConfig, "EndModeDelaytime", v);
            });
            Tg_Hide.onValueChanged.AddListener(b =>
            {
                EnumEventSystem.Global.Send(UIEventID.LoadImageConfig, "HideOnPreview", b);
            });
            Tg_StayOnEnd.onValueChanged.AddListener(b =>
            {
                EndConfig.gameObject.SetActive(!b);
                Tg_FullScreen.gameObject.SetActive(!b);
                EnumEventSystem.Global.Send(UIEventID.LoadImageConfig, "StayOnEnd", b);
            });
            EnumEventSystem.Global.Register(UIEventID.CallPropertyItem, (id, pars) =>
            {
                PropertyLayer pro = (PropertyLayer)Convert.ToInt32(pars[0]);
                if (pro == PropertyLayer)
                {
                    string url = Convert.ToString(pars[1]);
                    if (!string.IsNullOrEmpty(url))
                    {
                        Btn_normal.GetComponent<RawImage>().texture = SimulationManager.Instance.GetTextureByPath((url));
                    }
                    else
                    {
                        Btn_normal.GetComponent<RawImage>().texture = tex_ori;
                    }
                    Tg_FullScreen.SetIsOnWithoutNotify(Convert.ToBoolean(pars[2]));
                    ImageEndMode imageEndMode = (ImageEndMode)Convert.ToInt32(pars[3]);
                    Debug.Log(imageEndMode);
                    switch (imageEndMode)
                    {
                        case ImageEndMode.click:
                            Debug.Log(1111111111111111);
                            Tg_click_end.isOn = true;
                            break;
                        case ImageEndMode.delay:
                            Debug.Log(22222222222222222);
                            Tg_delay_end.isOn = true;
                            break;
                        default:
                            break;
                    }
                    If_delaytime.SetTextWithoutNotify(Convert.ToString(pars[4]));
                    Tg_Hide.SetIsOnWithoutNotify(Convert.ToBoolean(pars[5]));
                    bool stayonend = Convert.ToBoolean(pars[6]);
                    Debug.Log("设置是否保留 " + stayonend);
                    Tg_StayOnEnd.SetIsOnWithoutNotify(stayonend);
                    Tg_FullScreen.gameObject.SetActive(!stayonend);
                    EndConfig.gameObject.SetActive(!stayonend);
                }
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