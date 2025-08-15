/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using QFramework;
using System.Linq;
using System.Windows.Forms;

namespace KH_Panorama
{
	public partial class ZoneProperty : UIElement
	{
		public IPropertyModule[] propertyModules;
        private void Awake()
		{
		}
		public void Init()
        {
            EnumEventSystem.Global.Register(UIEventID.CallPropertyItem, CallPropertyItem);
            EnumEventSystem.Global.Register(UIEventID.OpenPropertyPanel, OpenPropertyPanel);

            Module_Title.Init();
			Module_Size.Init();
			Module_ImageSelect_ForClick.Init();
			Module_ImageSelect.Init();
			Module_Trigger_click.Init();
			Module_VideoSelect.Init();
			Module_Answer_Choice.Init();
			Module_TextConfig.Init();
			Module_ImageSelect_fordragitem.Init();
			Module_config_fordrag.Init();

            Debug.Log(Module_Trigger_ChoiceResult);
			Module_Trigger_ChoiceResult.Init();
			propertyModules = GetComponentsInChildren<IPropertyModule>(true);
			CloseAll();
            Debug.Log(propertyModules.Length);

        }
        private void OpenPropertyPanel(int id, object[] pars)
        {
            foreach (var par in propertyModules)
			{
				par.Close();
			}
        }
        /// <summary>
        /// 唤醒对应类型的属性面板
        /// </summary>
        /// <param name="id"></param>
        /// <param name="pars"></param>
        public void CallPropertyItem(int id, object[] pars)
		{
			Debug.Log(propertyModules.Length);
			PropertyLayer propertylayer = (PropertyLayer)Convert.ToInt32(pars[0]);
			Debug.Log(propertylayer);
            propertyModules.FirstOrDefault(p=>p.PropertyLayer == propertylayer).Open();

        }
		public void OpenModules(int propertylayers)
		{

		}
		public void CloseAll()
		{
			foreach(var module in propertyModules)
			{
				module.Close();
			}
		}
		protected override void OnBeforeDestroy()
		{
		}
	}
}