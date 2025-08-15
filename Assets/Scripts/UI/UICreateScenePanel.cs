using UnityEngine;
using UnityEngine.UI;
using QFramework;
using SFB;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using DG.Tweening;
using System;

namespace KH_Panorama
{
	public class UICreateScenePanelData : UIPanelData
	{
	}
	public partial class UICreateScenePanel : UIPanel
	{
		private string sourcedir = "";
		public Toggle Tg_fileItem;
		[SerializeField]
		private List<Toggle> tg_files = new List<Toggle>();
		private string[] files;
		public AnimationCurve shake;
        protected override void OnInit(IUIData uiData = null)
		{
			mData = uiData as UICreateScenePanelData ?? new UICreateScenePanelData();
			// please add init code here
			Btn_close.onClick.AddListener(() =>
			{
				Hide();
			});
			Btn_directory.onClick.AddListener(() =>
			{
				LoadDirectory();
            });
			Btn_confirm.onClick.AddListener(() =>
			{
				if (string.IsNullOrEmpty(If_scenename.text))
				{
					Debug.Log("未输入项目名称");
					If_scenename.GetComponent<Image>().DOColor(new Color(0.8f, 0.8f, 0.8f), 0.1f).OnComplete(() =>
					{
						If_scenename.GetComponent<Image>().DOColor(Color.white, 0.1f).OnComplete(() =>
						{
							If_scenename.GetComponent<Image>().DOColor(new Color(0.8f, 0.8f, 0.8f), 0.1f).OnComplete(() =>
							{
								Debug.Log("完毕");
								If_scenename.GetComponent<Image>().DOColor(Color.white, 0.1f);

							});
						});
					});
					return;
				}
				int index = -1;
				for (int i = 0; i < tg_files.Count; i++)
				{
					if (tg_files[i].isOn)
					{
						index = i;
						break;
					}
				}
				Debug.Log("选择了第" + index + "个");
				if(index != -1)
				{
					Guid guid = Guid.NewGuid();
					EnumEventSystem.Global.Send(UIEventID.CreateScene, guid.ToString(), If_scenename.text, files[index]);
                }
                Hide();
            });
		}
		
		protected override void OnOpen(IUIData uiData = null)
		{
			if(string.IsNullOrEmpty(sourcedir))
			{
				LoadDirectory();
            }
		}
		private void LoadDirectory()
		{
            string[] dirs = StandaloneFileBrowser.OpenFolderPanel("选择素材文件夹", "", false);
            if (dirs.Length > 0)
            {
                sourcedir = dirs[0];
            }
            files = Directory.GetFiles(sourcedir).Where(s => s.EndsWith("png") || s.EndsWith("jpg") || s.EndsWith("mp4") || s.EndsWith("mkv")).ToArray();
			ClearList();
            for (int i = 0; i < files.Length; i++)
            {
				Toggle tg = Instantiate(Tg_fileItem, Content);
                tg_files.Add(tg);
				tg.GetComponentInChildren<Text>().text = files[i];
				tg.group = Content.GetComponent<ToggleGroup>();
            }
        }
		private void ClearList()
		{
            foreach (var item in tg_files)
            {
                Destroy(item.gameObject);
            }
			tg_files.Clear();
        }
		
		protected override void OnShow()
		{
		}
		
		protected override void OnHide()
		{
		}
		
		protected override void OnClose()
		{
		}
	}
}
