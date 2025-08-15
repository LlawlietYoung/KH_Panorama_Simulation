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
	public partial class Module_ImageSelect_ForClick : UIElement, IPropertyModule
    {
        [SerializeField]
        private PropertyLayer propertyLayer;
        public PropertyLayer PropertyLayer => propertyLayer;

        private void Awake()
		{
		}
        public void Init()
        {
            Btn_normal.onClick.AddListener(() =>
            {
                ExtensionFilter filter = new ExtensionFilter("Image files","png","jpg","jpeg");
                string[] files = StandaloneFileBrowser.OpenFilePanel("Ñ¡ÔñÍ¼Æ¬", "", new ExtensionFilter[]
                {
                    filter
                }, false);
                if(files != null && files.Length > 0)
                {
                    Texture2D tex = SimulationManager.Instance.GetTextureByPath(files[0]);
                    if(tex != null )
                    {
                        Sprite sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero);
                        Btn_normal.GetComponent<Image>().sprite = sp;
                        EnumEventSystem.Global.Send(UIEventID.ClickElementConfig, "normal",files[0]);
                    }
                }
            });
            Btn_press.onClick.AddListener(() =>
            {
                ExtensionFilter filter = new ExtensionFilter("Image files", "png", "jpg", "jpeg");
                string[] files = StandaloneFileBrowser.OpenFilePanel("Ñ¡ÔñÍ¼Æ¬", "", new ExtensionFilter[]
                {
                    filter
                }, false);
                if (files != null && files.Length > 0)
                {
                    Texture2D tex = SimulationManager.Instance.GetTextureByPath(files[0]);
                    if (tex != null)
                    {
                        Sprite sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero);
                        Btn_press.GetComponent<Image>().sprite = sp;
                        EnumEventSystem.Global.Send(UIEventID.ClickElementConfig, "pressed", files[0]);
                    }
                }
            });
            EnumEventSystem.Global.Register(UIEventID.CallClickConfig, (id, pars) =>
            {
                string sp_normal = Convert.ToString(pars[0]);
                if(!string.IsNullOrEmpty(sp_normal))
                {
                    Texture2D tex_normal = SimulationManager.Instance.GetTextureByPath(sp_normal);
                    Sprite sp_nor = Sprite.Create(tex_normal, new Rect(0, 0, tex_normal.width, tex_normal.height), Vector2.zero);
                    Btn_normal.GetComponent<Image>().sprite = sp_nor;
                }
                string sp_pressed = Convert.ToString(pars[1]);
                if(!string.IsNullOrEmpty(sp_pressed))
                {
                    Texture2D tex_pressed = SimulationManager.Instance.GetTextureByPath(sp_pressed);
                    Sprite sp_pre = Sprite.Create(tex_pressed, new Rect(0, 0, tex_pressed.width, tex_pressed.height), Vector2.zero);
                    Btn_press.GetComponent<Image>().sprite = sp_pre;
                }
                bool hide = Convert.ToBoolean(pars[2]);
                Tg_transparent.SetIsOnWithoutNotify(hide);
            });
            Tg_transparent.onValueChanged.AddListener(b =>
            {
                EnumEventSystem.Global.Send(UIEventID.ClickElementConfig, "transparent", b);
            });
            Tg_hideonstart.onValueChanged.AddListener(b =>
            {
                EnumEventSystem.Global.Send(UIEventID.ClickElementConfig, "hideonstart", b);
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