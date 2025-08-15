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
	public enum LoadModuleType
	{
		Video,
		Image,
		Text,
		Audio,
		File,
		URL
	}
	public partial class Zone_Load : UIElement
	{
		private void Awake()
		{
		}
		public void Init()
		{
			Btn_video.onClick.AddListener(()=>CreateLoadModuleType(LoadModuleType.Video));
			Btn_picture.onClick.AddListener(()=>CreateLoadModuleType(LoadModuleType.Image));
			Btn_audio.onClick.AddListener(()=>CreateLoadModuleType(LoadModuleType.Audio));
			Btn_text.onClick.AddListener(()=>CreateLoadModuleType(LoadModuleType.Text));
			Btn_file.onClick.AddListener(()=>CreateLoadModuleType(LoadModuleType.File));
			Btn_url.onClick.AddListener(()=>CreateLoadModuleType(LoadModuleType.URL));
        }
		public void CreateLoadModuleType(LoadModuleType type)
		{
			Debug.Log("创建加载模组");
			EnumEventSystem.Global.Send(UIEventID.SpawnLoadModule, type);
			switch (type)
			{
				case LoadModuleType.Video:
					break;
				case LoadModuleType.Image:
					break;
				case LoadModuleType.Text:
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
		protected override void OnBeforeDestroy()
		{
		}
	}
}