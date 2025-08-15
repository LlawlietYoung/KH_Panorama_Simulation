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
	public partial class Module_config_fordrag : UIElement, IPropertyModule
    {
        [SerializeField]
        private PropertyLayer propertyLayer;
        public PropertyLayer PropertyLayer => propertyLayer;

        private void Awake()
		{
		}
        public void Init()
        {
            Tg_hideonstart.onValueChanged.AddListener(b =>
            {
                EnumEventSystem.Global.Send(UIEventID.DragInteractionConfig,"hideonstart", b);
            });
            EnumEventSystem.Global.Register(UIEventID.CallPropertyItem, (id, pars) =>
            {
                PropertyLayer layer = (PropertyLayer)Convert.ToInt16(pars[0]);
                if(layer == PropertyLayer)
                {
                    Tg_hideonstart.SetIsOnWithoutNotify(Convert.ToBoolean(pars[1]));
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