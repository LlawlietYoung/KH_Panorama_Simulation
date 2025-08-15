/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using QFramework;
using UnityEngine.EventSystems;

namespace KH_Panorama
{
	public partial class TimeScaleplate : UIElement,IScrollHandler
	{
		public Text[] texts;
		private BindableProperty<float> scale = new BindableProperty<float>(5);
		private void Awake()
		{
		}
		public void Init()
		{
            for (int i = 0; i < texts.Length; i++)
            {
                texts[i].text = (i * scale.Value).ToString();
            }
            scale.Register(v =>
			{
				for (int i = 0; i < texts.Length; i++)
				{
					texts[i].text = (i * scale.Value).ToString();
				}
			});
        }
		protected override void OnBeforeDestroy()
		{
		}

        public void OnScroll(PointerEventData eventData)
        {
			Debug.Log(eventData.scrollDelta);
        }
    }
}