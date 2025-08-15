/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	public partial class Module_TextConfig : UIElement, IPropertyModule
    {
        [SerializeField]
        private PropertyLayer propertyLayer;
        public PropertyLayer PropertyLayer => propertyLayer;

        private void Awake()
		{
		}
        public void Init()
        {
            EnumEventSystem.Global.Register(UIEventID.CallPropertyItem, (id, pars) =>
            {
                PropertyLayer pro = (PropertyLayer)pars[0];
                if(pro == PropertyLayer)
                {
                    IF_content.SetTextWithoutNotify(Convert.ToString(pars[1]));
                    If_fontsize.SetTextWithoutNotify(Convert.ToString(pars[2]));
                }
            });
            IF_content.onEndEdit.AddListener(v =>
            {
                EnumEventSystem.Global.Send(UIEventID.LoadTextConfig, "Content", v);
            });
            If_fontsize.onEndEdit.AddListener(v =>
            {
                EnumEventSystem.Global.Send(UIEventID.LoadTextConfig, "FontSize", v);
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