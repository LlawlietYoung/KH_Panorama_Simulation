using QFramework;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace KH_Panorama
{
    public class LoadModule_Text : LoadModuleBase
    {
        public Text tt_content;
        protected override void Start()
        {
            base.Start();
            doubleClicker.OnDoublueClick.AddListener(() =>
            {
                EnumEventSystem.Global.Send(UIEventID.CallPropertyItem, PropertyLayer.TextConfig, tt_content.text, tt_content.fontSize);
            });
            EnumEventSystem.Global.Register(UIEventID.LoadTextConfig, (id, pars) =>
            {
                if (!selected) return;
                switch (Convert.ToString(pars[0]))
                {
                    case "Content":
                        tt_content.text = Convert.ToString(pars[1]);
                        break;
                    case "FontSize":
                        tt_content.fontSize = Convert.ToInt32(pars[1]);
                        break;
                    default:
                        break;
                }
            });
        }
    }
}

