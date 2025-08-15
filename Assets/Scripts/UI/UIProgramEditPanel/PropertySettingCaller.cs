using QFramework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace KH_Panorama
{
    /// <summary>
    /// 所有需要调用属性面板的交互控件都需要继承这个基类
    /// </summary>
    [RequireComponent(typeof(DoubleClicker))]
    public class PropertySettingCaller : MonoBehaviour
    {
        public string Type;
        public string Name;
        public InteractionType interactionType;
        public Guid propertyguid;
        public Guid sceneguid;
        private DoubleClicker _doubleClicker;
        [HideInInspector]
        public DoubleClicker doubleClicker => _doubleClicker ? _doubleClicker : _doubleClicker = GetComponent<DoubleClicker>();
        public GameObject SelectedPanel;
        protected ViewMode viewMode = ViewMode.Edit;
        [HideInInspector]
        public bool selected = false;
        protected string bindinteractionguid = "";
        //临时只能绑定一个
        protected string bindloadguid = "";
        //后续绑定多个
        protected List<string> bindelements = new List<string>();
        //临时只能绑定一个
        protected string bindanswerguid = "";
        //绑定跳转的场景
        protected string bindswitchscene = "";

        protected virtual void Start()
        {
            propertyguid = Guid.NewGuid();
            doubleClicker.OnDoublueClick.AddListener(() =>
            {
                if (selected) return;
                if(SelectedPanel != null) SelectedPanel?.Show();
                selected = true;
                EnumEventSystem.Global.Send(UIEventID.OpenPropertyPanel, propertyguid.ToString());
                EnumEventSystem.Global.Send(UIEventID.CallPropertyItem, PropertyLayer.Default, Type, Name);
                EnumEventSystem.Global.Send(UIEventID.CallTriggerResultProperty, propertyguid.ToString(), bindinteractionguid, bindloadguid, bindanswerguid, bindswitchscene);

                transform.parent.SetAsLastSibling();
                transform.SetAsLastSibling();
                OnSelected();
            });
            EnumEventSystem.Global.Register(UIEventID.SelectElement, (id, pars) =>
            {
                if (!selected) return;
                //bindemeletguid = string.Empty;
                //bindanswerguid = string.Empty;
                //bindswitchscene = string.Empty;
                string guid = Convert.ToString(pars[1]);
                InteractionType interactionType = (InteractionType)Convert.ToInt32(pars[0]);
                switch (interactionType)
                {
                    case InteractionType.Trigger:
                        bindinteractionguid = guid;
                        break;
                    case InteractionType.LoadMode:
                        bindloadguid = guid;
                        break;
                    case InteractionType.AnsweringMode:
                        bindanswerguid = guid;
                        break;
                    case InteractionType.Scene:
                        bindswitchscene = guid;
                        break;
                    default:
                        break;
                }
            });
            EnumEventSystem.Global.Register(UIEventID.OpenPropertyPanel, OpenPropertyPanel);
            EnumEventSystem.Global.Register(UIEventID.SetElementName, SetElementName);
            transform.parent.SetAsLastSibling();
            transform.SetAsLastSibling();
        }

        private void SetElementName(int id, object[] pars)
        {
            if(selected)
            {
                Name = pars[0].ToString();
            }
        }

        /// <summary>
        /// 每个控件在双击时都会发送这个方法，如果是自己发的，不触发
        /// </summary>
        /// <param name="id"></param>
        /// <param name="pars"></param>
        private void OpenPropertyPanel(int id, object[] pars)
        {
            if (pars.Length <= 0) return;
            string guid = pars[0].ToString();
            Debug.Log(guid);
            if (guid == propertyguid.ToString())
            {
                return;
            }
            else
            {
                OnDeSelected();
                if(SelectedPanel != null)
                SelectedPanel.Hide();
                selected = false;
            }
        }
        /// <summary>
        /// 切换编辑和预览
        /// </summary>
        /// <param name="mode"></param>
        public virtual void SwitchMode(ViewMode mode)
        {
            Debug.Log(mode);
            viewMode = mode;
            switch (mode)
            {
                //case ViewMode.Hiden:
                //    this.Hide();
                //    SelectedPanel.Hide();
                //    selected = false;
                //    break;
                case ViewMode.Edit:
                    this.Show();
                    doubleClicker.enabled = true;
                    break;
                case ViewMode.Preview:
                    this.Show();
                    doubleClicker.enabled = false;
                    if(SelectedPanel != null)
                    SelectedPanel.Hide();
                    selected = false;
                    break;
                default:
                    break;
            }
        }
        public virtual void Hidden()
        {
            Debug.Log("隐藏自己");

            this.Hide();
            if(SelectedPanel != null)
            SelectedPanel.Hide();
            selected = false;
        }
        protected virtual void PreviewTriggerMethod()
        {
            if (viewMode == ViewMode.Preview)
            {
                if(!string.IsNullOrEmpty(bindinteractionguid))
                {
                    Element_Handleable interaction = UIKit.GetPanel<UIProgramEditPanel>().ZonePreview.elementHandlerBases.FirstOrDefault(inter => inter.propertyguid.ToString() == bindinteractionguid);
                    if (interaction != null) interaction.Privew();
                }
                if (!string.IsNullOrEmpty(bindloadguid))
                {
                    LoadModuleBase module = UIKit.GetPanel<UIProgramEditPanel>().ZonePreview.loadModuleBases.FirstOrDefault(m => m.propertyguid.ToString() == bindloadguid);
                    module.Play();
                }
                if (!string.IsNullOrEmpty(bindanswerguid))
                {
                    Debug.Log(bindanswerguid);
                    AnsweringModuleBase answer = UIKit.GetPanel<UIProgramEditPanel>().ZonePreview.answeringModuleBases.FirstOrDefault(m => m.propertyguid.ToString() == bindanswerguid);
                    answer.Preview();
                }
                if(!string.IsNullOrEmpty(bindswitchscene))
                {
                    Tg_scene_select_item tg_scene = UIKit.GetPanel<UIProgramEditPanel>().ZoneFunction.HandleArea_Scene.tg_Scene_Select_Items.FirstOrDefault(tg => tg.SceneGUID.ToString() == bindswitchscene);
                    tg_scene.toggle.isOn = true;
                }
            }
        }
        protected virtual void OnSelected()
        {

        }
        protected virtual void OnDeSelected()
        {

        }
    }
}

