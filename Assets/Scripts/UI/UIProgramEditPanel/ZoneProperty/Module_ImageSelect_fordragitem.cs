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
	public partial class Module_ImageSelect_fordragitem : UIElement, IPropertyModule
    {
        [SerializeField]
        private PropertyLayer propertyLayer;
        public PropertyLayer PropertyLayer => propertyLayer;

        public Texture2D tex_ori, tex_dragtrigger;


        private void Awake()
		{
		}
        public void Init()
        {
            Btn_normal.onClick.AddListener(() =>
            {
                string[] files = StandaloneFileBrowser.OpenFilePanel("Ñ¡ÔñÍ¼±ê", "", new ExtensionFilter[]
                {
                    new ExtensionFilter("Image file","png","jpg","jpeg")
                }, false);
                if(files != null && files.Length != 0)
                {
                    Btn_normal.GetComponent<RawImage>().texture = SimulationManager.Instance.GetTextureByPath(files[0]);
                    EnumEventSystem.Global.Send(UIEventID.SelectDragItemImage,"settexture", files[0]);
                }
            });
            Tg_tranparent.onValueChanged.AddListener(b =>
            {
                EnumEventSystem.Global.Send(UIEventID.SelectDragItemImage,"settransparent", b);
            });
            EnumEventSystem.Global.Register(UIEventID.CallPropertyItem, (id, pars) =>
            {
                PropertyLayer layer = (PropertyLayer)pars[0];
                if(layer == PropertyLayer)
                {
                    string url = (string)pars[1];
                    if(!string.IsNullOrEmpty(url)) Btn_normal.GetComponent<RawImage>().texture = SimulationManager.Instance.GetTextureByPath(url);
                    else
                    {
                        int type = (int)pars[2];
                        switch (type)
                        {
                            case 0:
                                Btn_normal.GetComponent<RawImage>().texture = tex_ori;
                                break;
                            case 1:
                                Btn_normal.GetComponent<RawImage>().texture = tex_dragtrigger;
                                break;
                            default:
                                break;
                        }
                    }
                    Tg_tranparent.SetIsOnWithoutNotify(Convert.ToBoolean(pars[3]));
                }
            });
        }
		protected override void OnBeforeDestroy()
		{
		}

        public void Open()
        {
            this.Show();
        }

        public void Close()
        {
            this.Hide();
        }
    }
}