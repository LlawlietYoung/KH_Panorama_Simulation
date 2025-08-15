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
	public partial class Module_Size : UIElement, IPropertyModule
    {
        [SerializeField]
        private PropertyLayer propertyLayer;
        public PropertyLayer PropertyLayer => propertyLayer;

        private void Awake()
		{
			
		}
		public void Init()
		{
			IF_Width.onValueChanged.AddListener(v =>
			{
				float w = float.Parse(v);
				EnumEventSystem.Global.Send(UIEventID.ResizeW, w);
			});
			IF_Height.onValueChanged.AddListener(v =>
			{
				float h = float.Parse(v);
                EnumEventSystem.Global.Send(UIEventID.ResizeH, h);
            });
			IF_X.onValueChanged.AddListener(v =>
			{
				float x = float.Parse(v);
                EnumEventSystem.Global.Send(UIEventID.SetPosX, x);
            });
			IF_Y.onValueChanged.AddListener(v =>
			{
				float y = float.Parse(v);
                EnumEventSystem.Global.Send(UIEventID.SetPosY, y);
            });
			IF_R.onValueChanged.AddListener(v =>
			{
				float r = float.Parse(v);
                EnumEventSystem.Global.Send(UIEventID.SetRotate, r);
            });
			EnumEventSystem.Global.Register(UIEventID.SetTransformByElement, SetTransformByElement);
			EnumEventSystem.Global.Register(UIEventID.SetSizeByElement, SetSizeByElement);
			EnumEventSystem.Global.Register(UIEventID.SetPosByElement, SetPosByElement);
        }

        private void SetPosByElement(int id, object[] pars)
        {
            float x = Convert.ToSingle(pars[0]);
            float y = Convert.ToSingle(pars[1]);
            IF_X.SetTextWithoutNotify(Convert.ToString(x));
            IF_Y.SetTextWithoutNotify(Convert.ToString(y));
        }

        private void SetSizeByElement(int id, object[] pars)
        {
			float w = Convert.ToSingle(pars[0]);
			float h = Convert.ToSingle(pars[1]);
            IF_Width.SetTextWithoutNotify(Convert.ToString(w));
			IF_Height.SetTextWithoutNotify(Convert.ToString(h));
        }

        private void SetTransformByElement(int id, object[] pars)
        {
			switch (Convert.ToString(pars[0]))
			{
				case "x":
					IF_X.text = Convert.ToString(pars[1]);
					break;
				case "y":
					IF_Y.text = Convert.ToString(pars[1]);
					break;
				case "w":
					IF_Width.text = Convert.ToString(pars[1]);
					break;
				case "h":
					IF_Height.text = Convert.ToString(pars[1]);
					break;
				case "r":
					IF_R.text = Convert.ToString(pars[1]);
					break;
				default:
					break;
			}
		}

        public void Open()
        {
            Show();
        }
        protected override void OnBeforeDestroy()
		{
		}

        public void Close()
        {
			this.Hide();
        }
    }
}