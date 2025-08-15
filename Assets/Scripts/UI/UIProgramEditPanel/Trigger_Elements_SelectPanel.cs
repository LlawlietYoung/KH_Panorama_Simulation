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
	public partial class Trigger_Elements_SelectPanel : UIElement
	{
		public Btn_elementselector btn_Elementselector;
		private List<Btn_elementselector> lst_elementselector = new List<Btn_elementselector>();
		private void Awake()
		{
		}
		public void Init()
		{
			Btn_close.onClick.AddListener(Close);
			EnumEventSystem.Global.Register(UIEventID.CallTriggerSelectPanel, CallTriggerSelectPanel);
			EnumEventSystem.Global.Register(UIEventID.CallTriggerSelectPanel_foranswerchoice, (id, pars) =>
			{
				string triggerguid = Convert.ToString(pars[1]);
				Open(Convert.ToString(pars[0]),triggerguid);
			});
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="result">正确反馈/错误反馈</param>
        /// <param name="guid">当前操作的控件</param>
		private void Open(string result,string guid)
		{
			Show();
            ZonePreview zonePreview = UIKit.GetPanel<UIProgramEditPanel>().ZonePreview;
            tt_title.text = "选择" + result;

            for (int i = 0; i < zonePreview.loadModuleBases.Length; i++)
            {
                //if (zonePreview.loadModuleBases[i].propertyguid.ToString() == guid)
                //{
                //    continue;
                //}
                Btn_elementselector btn = Instantiate(btn_Elementselector, Content);
                btn.Init();
                lst_elementselector.Add(btn);
                LoadModuleBase module = zonePreview.loadModuleBases[i];
                btn.doubleClicker.OnDoublueClick.AddListener(() =>
                {
                    EnumEventSystem.Global.Send(UIEventID.SelectAnswerResultElement, result, module.propertyguid);
                    Close();
                });

                //通过类型判断是什么类型
                string moduletype = "";
                if (zonePreview.loadModuleBases[i] is LoadModule_Video)
                {
                    moduletype = "视频模组";
                }
                else if (zonePreview.loadModuleBases[i] is LoadModule_Image)
                {
                    moduletype = "图片模组";
                }
                else if (zonePreview.loadModuleBases[i] is LoadModule_Text)
                {
                    moduletype = "文字模组";
                }
                btn.SetContent(i + "-" + moduletype + "-" + zonePreview.loadModuleBases[i].Name);
            }
        }
        private void CallTriggerSelectPanel(int id, object[] pars)
        {
			InteractionType type = (InteractionType)Convert.ToInt32(pars[0]);
			string triggerguid = Convert.ToString(pars[1]);
			Open(type, triggerguid);
        }

        public void Open(InteractionType interactionType,string guid)
		{
			Show();
			
			ZonePreview zonePreview = UIKit.GetPanel<UIProgramEditPanel>().ZonePreview;
			switch (interactionType)
			{
				case InteractionType.Trigger:
                    tt_title.text = "选择交互控件";
                    for (int i = 0; i < zonePreview.elementHandlerBases.Length; i++)
                    {
                        if (zonePreview.elementHandlerBases[i].propertyguid.ToString() == guid)
                        {
                            continue;
                        }
                        Btn_elementselector btn = Instantiate(btn_Elementselector, Content);
                        btn.Init();
                        lst_elementselector.Add(btn);
                        Element_Handleable inter = zonePreview.elementHandlerBases[i];
                        btn.doubleClicker.OnDoublueClick.AddListener(() =>
                        {
                            EnumEventSystem.Global.Send(UIEventID.SelectElement, InteractionType.Trigger, inter.propertyguid);
                            Close();
                        });
                        //通过类型判断是什么类型
                        string moduletype = "";
                        if (zonePreview.elementHandlerBases[i] is Element_Handleable_Click)
                        {
                            moduletype = "点击交互";
                        }
                        else if (zonePreview.elementHandlerBases[i] is Element_Handleable_Drag)
                        {
                            moduletype = "拖拽交互";
                        }
                        btn.SetContent(i + "-" + moduletype + "-" + zonePreview.elementHandlerBases[i].Name);
                    }
					break;
				case InteractionType.LoadMode://加载模组类型列表
					tt_title.text = "选择加载模组";

                    for (int i = 0; i < zonePreview.loadModuleBases.Length; i++)
					{
                        if (zonePreview.loadModuleBases[i].propertyguid.ToString() == guid)
                        {
							continue;
                        }
                        Btn_elementselector btn = Instantiate(btn_Elementselector, Content);
						btn. Init();
                        lst_elementselector.Add(btn);
						LoadModuleBase module = zonePreview.loadModuleBases[i];
						btn.doubleClicker.OnDoublueClick.AddListener(() =>
						{
							EnumEventSystem.Global.Send(UIEventID.SelectElement, InteractionType.LoadMode, module.propertyguid);
							Close();
						});

						//通过类型判断是什么类型
						string moduletype = "";
						if(zonePreview.loadModuleBases[i] is LoadModule_Video)
						{
							moduletype = "视频模组";
						}
						else if (zonePreview.loadModuleBases[i] is LoadModule_Image)
						{
							moduletype = "图片模组";
						}
						else if (zonePreview.loadModuleBases[i] is LoadModule_Text)
						{
							moduletype = "文字模组";
						}
                        btn.SetContent(i + "-" + moduletype + "-" + zonePreview.loadModuleBases[i].Name);
                    }
					break;
				case InteractionType.AnsweringMode:
                    tt_title.text = "选择答题模组";
					for (int i = 0; i < zonePreview.answeringModuleBases.Length; i++)
					{
                        if (zonePreview.answeringModuleBases[i].propertyguid.ToString() == guid)
                        {
							continue;
                        }
                        Btn_elementselector btn = Instantiate(btn_Elementselector, Content);
                        btn.Init();
                        lst_elementselector.Add(btn);
                        AnsweringModuleBase module = zonePreview.answeringModuleBases[i];
                        btn.doubleClicker.OnDoublueClick.AddListener(() =>
                        {
                            EnumEventSystem.Global.Send(UIEventID.SelectElement, InteractionType.AnsweringMode, module.propertyguid);
                            Close();
                        });

                        //通过类型判断是什么类型
                        string moduletype = "";
                        if (zonePreview.answeringModuleBases[i] is AnsweringModule_MultipleChoiceTask)
                        {
                            moduletype = "答题模组";
                        }
                        btn.SetContent(i + "-" + moduletype + "-" + zonePreview.answeringModuleBases[i].Name);
                    }
                    break;
                case InteractionType.Scene:
                    tt_title.text = "选择场景";
                    for (int i = 0; i < SimulationManager.Instance.MissionProgram.MissionScenes.Count; i++)
                    {
                        Btn_elementselector btn = Instantiate(btn_Elementselector, Content);
                        btn.Init();
                        lst_elementselector.Add(btn);
                        string _guid = SimulationManager.Instance.MissionProgram.MissionScenes[i].Guid.ToString();
                        btn.doubleClicker.OnDoublueClick.AddListener(() =>
                        {
                            EnumEventSystem.Global.Send(UIEventID.SelectElement, InteractionType.Scene, _guid);
                            Close();
                        });
                        btn.SetContent(i + "-" + SimulationManager.Instance.MissionProgram.MissionScenes[i].Name);
                    }
                    break;
				default:
					break;
			}
		}
		private void Close()
		{
            foreach (var item in lst_elementselector)
            {
                Destroy(item.gameObject);
            }
			lst_elementselector?.Clear();
			this.Hide();
        }
		protected override void OnBeforeDestroy()
		{
		}
	}
}