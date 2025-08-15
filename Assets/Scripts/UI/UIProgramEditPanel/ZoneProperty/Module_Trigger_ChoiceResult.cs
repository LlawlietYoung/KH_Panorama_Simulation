/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using QFramework;
using System.Linq;

namespace KH_Panorama
{
	public partial class Module_Trigger_ChoiceResult : UIElement, IPropertyModule
    {
        [SerializeField]
        private PropertyLayer propertyLayer;
        public PropertyLayer PropertyLayer => propertyLayer;
        private string rightguid = "", wrongguid = "";
        private string currentguid = "";

        private void Awake()
		{
		}
        public void Init()
        {
            Btn_select_right.onClick.AddListener(() =>
            {
                EnumEventSystem.Global.Send(UIEventID.CallTriggerSelectPanel_foranswerchoice, "正确反馈", currentguid);
            });
            Btn_select_wrong.onClick.AddListener(() =>
            {
                EnumEventSystem.Global.Send(UIEventID.CallTriggerSelectPanel_foranswerchoice, "错误反馈", currentguid);
            });
            EnumEventSystem.Global.Register(UIEventID.SelectAnswerResultElement, (id, pars) =>
            {
                ZonePreview zonePreview = UIKit.GetPanel<UIProgramEditPanel>().ZonePreview;
                LoadModuleBase loadmodule = zonePreview.loadModuleBases.FirstOrDefault(m=>m.propertyguid.ToString() == Convert.ToString(pars[1]));
                switch (Convert.ToString(pars[0]))
                {
                    case "正确反馈":
                        Tt_result_right.text = loadmodule.Name;
                        break;
                    case "错误反馈":
                        Tt_result_wrong.text = loadmodule.Name;
                        break;
                    default:
                        break;
                }
            });
            EnumEventSystem.Global.Register(UIEventID.CallTriggerResultProperty_foranswer, (id, pars) =>
            {
                Debug.Log(2222222222222);
                Open();
                currentguid = Convert.ToString(pars[0]);
                rightguid = Convert.ToString(pars[1]);
                wrongguid = Convert.ToString(pars[2]);
                LoadModuleBase ri = UIKit.GetPanel<UIProgramEditPanel>().ZonePreview.loadModuleBases.FirstOrDefault(lm=>lm.propertyguid.ToString() == rightguid);
                if(ri != null) Tt_result_right.text = ri.Name;
                LoadModuleBase wr = UIKit.GetPanel<UIProgramEditPanel>().ZonePreview.loadModuleBases.FirstOrDefault(lm=>lm.propertyguid.ToString() == wrongguid);
                if(wr != null) Tt_result_wrong.text = wr.Name;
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
            currentguid = "";
            rightguid = "";
            wrongguid = "";
            Tt_result_right.text = "";
            Tt_result_wrong.text = "";
            this.Hide();
        }
    }
}