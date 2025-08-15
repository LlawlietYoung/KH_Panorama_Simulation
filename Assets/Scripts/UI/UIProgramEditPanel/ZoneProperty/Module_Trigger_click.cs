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
	public partial class Module_Trigger_click : UIElement, IPropertyModule
    {
        [SerializeField]
        private PropertyLayer propertyLayer;
        public PropertyLayer PropertyLayer => propertyLayer;

        private string currentguid = "";
        private void Awake()
		{
		}
        public void Init()
        {
            Btn_select_Interation.onClick.AddListener(() =>
            {
                EnumEventSystem.Global.Send(UIEventID.CallTriggerSelectPanel, InteractionType.Trigger, currentguid);
            });
            Btn_select_load.onClick.AddListener(() =>
            {
                EnumEventSystem.Global.Send(UIEventID.CallTriggerSelectPanel, InteractionType.LoadMode,currentguid);
            });
            Btn_select_answer.onClick.AddListener(() =>
            {
                EnumEventSystem.Global.Send(UIEventID.CallTriggerSelectPanel, InteractionType.AnsweringMode,currentguid);
            });
            Btn_select_scene.onClick.AddListener(() =>
            {
                EnumEventSystem.Global.Send(UIEventID.CallTriggerSelectPanel, InteractionType.Scene, currentguid);
            });
            //触控结果选择面板发来消息
            EnumEventSystem.Global.Register(UIEventID.SelectElement, OnSelectElement);
            EnumEventSystem.Global.Register(UIEventID.CallTriggerResultProperty, (id, pars) =>
            {
                currentguid = Convert.ToString(pars[0]);
                Element_Handleable interaction = UIKit.GetPanel<UIProgramEditPanel>().ZonePreview.elementHandlerBases.FirstOrDefault(inter =>
                    inter.propertyguid.ToString() == Convert.ToString(pars[1]));
                if (interaction != null) Tt_result_Interation.text = interaction.Name;
                else Tt_result_Interation.text = "选择交互";
                LoadModuleBase loadmode = UIKit.GetPanel<UIProgramEditPanel>().ZonePreview.loadModuleBases.FirstOrDefault(lm => lm.propertyguid.ToString() == Convert.ToString(pars[2]));
                if (loadmode != null) Tt_result_load.text = loadmode.Name;
                else Tt_result_load.text = "选择加载";
                AnsweringModuleBase answeringmode = UIKit.GetPanel<UIProgramEditPanel>().ZonePreview.answeringModuleBases.FirstOrDefault(lm => lm.propertyguid.ToString() == Convert.ToString(pars[3]));
                if (answeringmode != null) Tt_result_answer.text = answeringmode.Name;
                else Tt_result_answer.text = "选择答题";
                MissionScene scene = SimulationManager.Instance.MissionProgram.GetScene(Convert.ToString(pars[4]));
                if (scene != null) Tt_result_scene.text = scene.Name;
                else Tt_result_scene.text = "选择场景";
                Open();
            });
        }
        /// <summary>
        /// 当选择了触发控件
        /// </summary>
        /// <param name="id"></param>
        /// <param name="pars"></param>
        private void OnSelectElement(int id, object[] pars)
        {
            InteractionType type = (InteractionType)Convert.ToInt32(pars[0]);
            switch (type)
            {
                case InteractionType.Trigger:
                    Element_Handleable interaction = UIKit.GetPanel<UIProgramEditPanel>().ZonePreview.elementHandlerBases.FirstOrDefault(inter =>
                    inter.propertyguid.ToString() == Convert.ToString(pars[1]));
                    Tt_result_Interation.text = interaction.Name;
                    break;
                case InteractionType.LoadMode:
                    LoadModuleBase loadmode = UIKit.GetPanel<UIProgramEditPanel>().ZonePreview.loadModuleBases.FirstOrDefault(lm => lm.propertyguid.ToString() == Convert.ToString(pars[1]));
                    Tt_result_load.text = loadmode.Name;
                    break;
                case InteractionType.AnsweringMode:
                    AnsweringModuleBase answeringmode = UIKit.GetPanel<UIProgramEditPanel>().ZonePreview.answeringModuleBases.FirstOrDefault(lm => lm.propertyguid.ToString() == Convert.ToString(pars[1]));
                    Tt_result_answer.text = answeringmode.Name;
                    break;
                    
                case InteractionType.Scene: // 跳转场景的方式先以选择场景跳转的方式，用于编辑器逻辑
                    //Tg_scene_select_item tg_scene = UIKit.GetPanel<UIProgramEditPanel>().ZoneFunction.HandleArea_Scene.tg_Scene_Select_Items.FirstOrDefault(tg => tg.SceneGUID.ToString() == Convert.ToString(pars[1]));
                    //tg_scene.toggle.onValueChanged.Invoke(true);
                    MissionScene scene = SimulationManager.Instance.MissionProgram.GetScene(Convert.ToString(pars[1]));
                    Debug.Log("选择了绑定场景" + Convert.ToString(pars[1]) + (scene != null ? scene.Name:""));
                    if(scene != null) Tt_result_scene.text = scene.Name;
                    break;
                default:
                    break;
            }
        }

        protected override void OnBeforeDestroy()
		{
		}

        public void Open()
        {
            //Tt_result_load.text = "";
            //Tt_result_answer.text = "";
            Show();
        }

        public void Close()
        {

            this.Hide();
        }
    }
}