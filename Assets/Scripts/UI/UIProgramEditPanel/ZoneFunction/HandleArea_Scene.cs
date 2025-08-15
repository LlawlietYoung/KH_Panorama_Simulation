 /****************************************************************************
 * 2025.7 MS-XVRBFNPAPWUI
 ****************************************************************************/

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	public partial class HandleArea_Scene : UIElement
	{
		//这个区域可用
		private bool Enable = false;
		//private List<MissionScene> missionScenes = new List<MissionScene>();

		public Tg_scene_select_item tg_Scene_Select_Item;
		[HideInInspector]
		public List<Tg_scene_select_item> tg_Scene_Select_Items = new List<Tg_scene_select_item>();
		private void Awake()
		{
		}
		public void Init()
		{
			EnumEventSystem.Global.Register(UIEventID.CreateProgram, OnCreateProgram);
			EnumEventSystem.Global.Register(UIEventID.CreateScene, OnCreateScene);
            Btn_AddScene.onClick.AddListener(() =>
			{
				if (!Enable) return;
				UIKit.OpenPanel<UICreateScenePanel>();
			});
			Btn_RemoveScene.onClick.AddListener(() =>
			{
				int index = -1;
				for (int i = 0; i < tg_Scene_Select_Items.Count; i++)
				{
					if (tg_Scene_Select_Items[i].toggle.isOn)
					{
						index = i;
						break;
					}
				}
				if (index != -1)
				{
					EnumEventSystem.Global.Send(UIEventID.RemoveScene, tg_Scene_Select_Items[index].SceneGUID.ToString(), index);
                    Tg_scene_select_item item = tg_Scene_Select_Items[index];
					Destroy(item.gameObject);
                    tg_Scene_Select_Items.Remove(item);
					for(int i = index; i < tg_Scene_Select_Items.Count; i++)
					{
						tg_Scene_Select_Items[i].SetScene(tg_Scene_Select_Items[i].SceneGUID,i, tg_Scene_Select_Items[i].SceneName);
                    }
                }
            });
		}

        private void OnCreateScene(int id, object[] pars)
        {
            Tg_scene_select_item btn = Instantiate(tg_Scene_Select_Item, SceneContent);
            tg_Scene_Select_Items.Add(btn);
			string _guid = Convert.ToString(pars[0]);
			Guid guid = new Guid(_guid);

			btn.SetScene(guid, tg_Scene_Select_Items.IndexOf(btn), Convert.ToString(pars[1]));
			btn.toggle.onValueChanged.AddListener(b =>
			{
				//切换预览栏的文件显示
				if(b)
				{
					//暂时先做2D场景
					EnumEventSystem.Global.Send(UIEventID.SwitchScene, SceneMode._2D, btn.SceneGUID);
					EnumEventSystem.Global.Send(UIEventID.OpenPropertyPanel);
                }
            });
            btn.toggle.group = SceneContent.GetComponent<ToggleGroup>();
            btn.toggle.isOn = true;
        }

        /// <summary>
        /// 当创建项目时调用
        /// </summary>
        /// <param name="arg1"></param>
        /// <param name="arg2"></param>
        private void OnCreateProgram(int id, object[] pars)
        {
            Enable = true;
            foreach (var item in tg_Scene_Select_Items)
            {
                Destroy(item.gameObject);
            }
            tg_Scene_Select_Items.Clear();
        }

        protected override void OnBeforeDestroy()
		{
		}
	}
}