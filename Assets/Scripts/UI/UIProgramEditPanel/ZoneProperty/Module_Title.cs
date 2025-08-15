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
	public partial class Module_Title : UIElement, IPropertyModule
    {
		[SerializeField]
		private PropertyLayer propertyLayer;
        public PropertyLayer PropertyLayer => propertyLayer;

        private void Awake()
		{
		}
        public void Init()
        {
            EnumEventSystem.Global.Register(UIEventID.CallPropertyItem, CallPropertyItem);
            IF_Widget_Name.onEndEdit.AddListener(str =>
            {
                Debug.Log(" ‰»Î√˚≥∆" + str);
                EnumEventSystem.Global.Send(UIEventID.SetElementName, str);
            });
        }

        private void CallPropertyItem(int id, object[] pars)
        {
            PropertyLayer a = (PropertyLayer)Convert.ToInt32(pars[0]);
            if(a == PropertyLayer)
            {
                string type = Convert.ToString(pars[1]);
                Tt_widget_type.text = type;
                string name = Convert.ToString(pars[2]);
                IF_Widget_Name.SetTextWithoutNotify(name);
            }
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