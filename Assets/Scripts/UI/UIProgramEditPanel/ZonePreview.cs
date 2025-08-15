/****************************************************************************
 * 2025.7 MS-XVRBFNPAPWUI
 ****************************************************************************/

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using QFramework;
using RenderHeads.Media.AVProVideo;
using System.Linq;

namespace KH_Panorama
{
	/// <summary>
	/// 触发结果类型
	/// </summary>
	public enum InteractionType
	{
		Trigger,
		LoadMode,
		AnsweringMode,
		Scene
	}
	public enum ViewMode
	{
		Edit,
		Preview
	}
	public enum SceneMode
	{
		Panorama,
		_2D
	}
	public partial class ZonePreview : UIElement
	{
		private ViewMode viewMode = ViewMode.Edit;
		private SceneMode sceneMode = SceneMode._2D;
		private string currentsceneguid = string.Empty;
		public Element_Handleable_Click Element_Handleable_Click_prefab;
		public Element_Handleable_Drag Element_Handleable_Drag_prefab;

		public LoadModule_Image LoadModule_Image_pre;
		public LoadModule_Video LoadModule_Video_pre;
		public LoadModule_Text LoadModule_Text_pre;

		public AnsweringModule_MultipleChoiceTask AnsweringModule_MultipleChoiceTask_pre;

		public Element_Handleable[] elementHandlerBases => ElementParent.GetComponentsInChildren<Element_Handleable>(true).Where(p=>p.sceneguid.ToString() == currentsceneguid).ToArray();
		public LoadModuleBase[] loadModuleBases => LoadModule.GetComponentsInChildren<LoadModuleBase>(true).Where(p => p.sceneguid.ToString() == currentsceneguid).ToArray();
		public AnsweringModuleBase[] answeringModuleBases => AnsweringModule.GetComponentsInChildren<AnsweringModuleBase>(true).Where(p => p.sceneguid.ToString() == currentsceneguid).ToArray();

		private Dictionary<string, List<PropertySettingCaller>> callerdict = new Dictionary<string, List<PropertySettingCaller>>();
        private void Awake()
		{
		}
		public void Init()
		{
			EnumEventSystem.Global.Register(UIEventID.SpawnInteractionElement, SpawnInteractionElement);
			EnumEventSystem.Global.Register(UIEventID.SpawnLoadModule, SpawnLoadModule);
			EnumEventSystem.Global.Register(UIEventID.SpawnAnsweringModule, SpawnAnsweringModule);
			EnumEventSystem.Global.Register(UIEventID.SwitchScene, SwitchScene);
			EnumEventSystem.Global.Register(UIEventID.SwitchViewMode, (id, pars) =>
			{
				viewMode = (ViewMode)pars[0];
				Debug.Log(elementHandlerBases.Length);
				foreach (var item in elementHandlerBases)
				{
					item.SwitchMode(viewMode);
				}
                foreach (var item in loadModuleBases)
                {
					item.SwitchMode(viewMode);
                }
				foreach (var item in answeringModuleBases)
				{
					item.SwitchMode(viewMode);
				}
            });
			ViewHandler.Init();
        }
		/// <summary>
		/// 切换场景
		/// </summary>
		/// <param name="arg1"></param>
		/// <param name="arg2"></param>
		private void SwitchScene(int id, object[] pars)
		{
            sceneMode = (SceneMode)Convert.ToInt32(pars[0]);
            //int sceneid = Convert.ToInt32(pars[1]);
            string _guid = Convert.ToString(pars[1]);
			Guid guid = new Guid(_guid);
			Debug.Log(guid);

			MissionScene tempscene = SimulationManager.Instance.GetScene(guid);
			Debug.Log(tempscene.Name);
			if (tempscene == null) return;

			FileType fileType = tempscene.File.GetFileType();

            switch (sceneMode)
			{
				case SceneMode.Panorama:
                    View2D.Hide();
                    ViewPanorama.Show();

                    break;
				case SceneMode._2D:
					View2D.Show();
					ViewPanorama.Hide();
					switch (fileType)
					{
						case FileType.Image:
							View2D.DefaultTexture = SimulationManager.Instance.GetTextureByPath(tempscene.File);
							View2D.NoDefaultDisplay = false;
							break;
						case FileType.Video:
							View2D.NoDefaultDisplay = true;
							View2D.DefaultTexture = null;
							View2D.Player.OpenMedia(MediaPathType.AbsolutePathOrURL, tempscene.File, false);
                            break;
						default:
							break;
					}

                    break;
				default:
					break;
			}
            //先隐藏之前场景的所有控件
            if (callerdict.ContainsKey(currentsceneguid))
            {
                List<PropertySettingCaller> list = callerdict[currentsceneguid];
                if (list != null)
                {
                    foreach (var item in list)
                    {
                        item.Hidden();
                    }
                }
            }
            currentsceneguid = _guid;
            //显示出当前场景的所有控件
            if (callerdict.ContainsKey(currentsceneguid))
            {
                List<PropertySettingCaller> list = callerdict[currentsceneguid];
                if (list != null)
                {
                    foreach (var item in list)
                    {
                        item.SwitchMode(viewMode);
                    }
                }
            }
            Debug.Log("切换场景" + tempscene.Name);
            //切换播放文件内容
            if (tempscene.File.GetFileType() == FileType.Image)
			{
				Debug.Log("场景为全息图片");
				ViewHandler.OpenAsImageScene();
			}
			if(tempscene.File.GetFileType() == FileType.Video)
			{
                Debug.Log("场景为全息视频");
                ViewHandler.OpenAsVideoScene();
			}
        }

        private void SpawnAnsweringModule(int id, object[] pars)
        {
			Debug.Log(currentsceneguid);
			if (string.IsNullOrEmpty(currentsceneguid)) return;
			if (viewMode == ViewMode.Preview) return;
			Debug.Log("生成答题模组");
			QuestionType questionType = Enum.Parse<QuestionType>(Convert.ToString(pars[0]));
			switch (questionType)
			{
				case QuestionType.MultipleChoiceTask:
					AnsweringModule_MultipleChoiceTask mct = Instantiate(AnsweringModule_MultipleChoiceTask_pre, AnsweringModule.transform);
                    AddPropertyCaller(mct);
                    break;
				default:
					break;
			}
		}

        private void SpawnLoadModule(int id, object[] pars)
        {
            if (string.IsNullOrEmpty(currentsceneguid)) return;
            if (viewMode == ViewMode.Preview) return;

            Debug.Log("创建加载模组控件");
            LoadModuleType loadModuleType = Enum.Parse<LoadModuleType>(Convert.ToString(pars[0]));
			switch (loadModuleType)
			{
				case LoadModuleType.Video:
					LoadModule_Video loadModule_Video = Instantiate(LoadModule_Video_pre, LoadModule.transform);
					AddPropertyCaller(loadModule_Video);
                    break;
				case LoadModuleType.Image:
                    LoadModule_Image loadModule_Image = Instantiate(LoadModule_Image_pre, LoadModule.transform);
					AddPropertyCaller(loadModule_Image);
                    break;
				case LoadModuleType.Text:
                    LoadModule_Text loadModule_Text = Instantiate(LoadModule_Text_pre, LoadModule.transform);
					AddPropertyCaller(loadModule_Text);
                    break;
				case LoadModuleType.Audio:
					break;
				case LoadModuleType.File:
					break;
				case LoadModuleType.URL:
					break;
				default:
					break;
			}
		}

        private void SpawnInteractionElement(int id, object[] pars)
        {
            if (string.IsNullOrEmpty(currentsceneguid)) return;
            if (viewMode == ViewMode.Preview) return;

            Debug.Log("创建交互控件");
			CategoryType categoryType = Enum.Parse<CategoryType>(Convert.ToString(pars[0]));
			switch (categoryType)
			{
				case CategoryType.Click:
					Element_Handleable_Click click = Instantiate(Element_Handleable_Click_prefab, ElementParent.transform);
					AddPropertyCaller(click);
                    break;
				case CategoryType.Drag:
					Element_Handleable_Drag drag = Instantiate(Element_Handleable_Drag_prefab, ElementParent.transform);
					AddPropertyCaller(drag);
					break;
				case CategoryType.Password:
					break;
				default:
					break;
			}
		}
		private void AddPropertyCaller(PropertySettingCaller propertySettingCaller)
		{
			if(callerdict.ContainsKey(currentsceneguid))
			{
				callerdict[currentsceneguid].Add(propertySettingCaller);
			}
			else
			{
				List<PropertySettingCaller> list = new List<PropertySettingCaller>();
				list.Add(propertySettingCaller);
				callerdict.Add(currentsceneguid, list);
            }
            propertySettingCaller.sceneguid = new Guid(currentsceneguid);
        }
        protected override void OnBeforeDestroy()
		{
		}
	}
}