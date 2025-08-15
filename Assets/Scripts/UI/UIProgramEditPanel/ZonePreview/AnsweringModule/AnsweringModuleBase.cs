using QFramework;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace KH_Panorama
{
    public class AnsweringModuleBase : PropertySettingCaller
    {
        protected string rightbindresultguid = "";//正确反馈触发控件
        protected string wrongbindresultguid = "";//错误反馈触发控件
        protected override void Start()
        {

            base.Start();
            interactionType = InteractionType.AnsweringMode;
            EnumEventSystem.Global.Register(UIEventID.SelectAnswerResultElement, (id, pars) =>
            {
                if (!selected) return;
                switch (Convert.ToString(pars[0]))
                {
                    case "正确反馈":
                        rightbindresultguid = Convert.ToString(pars[1]);
                        break;
                    case "错误反馈":
                        wrongbindresultguid = Convert.ToString(pars[1]);
                        break;
                    default:
                        break;
                }
            });
            doubleClicker.OnDoublueClick.AddListener(() =>
            {
                Debug.Log(11111111111111111);
                EnumEventSystem.Global.Send(UIEventID.CallTriggerResultProperty_foranswer, propertyguid.ToString(), rightbindresultguid, wrongbindresultguid);
            });
        }
        public virtual void Preview()
        {

        }
    }

}
