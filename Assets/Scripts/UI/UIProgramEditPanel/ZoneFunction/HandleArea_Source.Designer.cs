/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	public partial class HandleArea_Source
	{
		[SerializeField] public UnityEngine.UI.Button Btn_AddScene;
		[SerializeField] public UnityEngine.UI.Button Btn_RemoveScene;
		[SerializeField] public UnityEngine.UI.ScrollRect SceneListArea;
		[SerializeField] public RectTransform SceneContent;

		public void Clear()
		{
			Btn_AddScene = null;
			Btn_RemoveScene = null;
			SceneListArea = null;
			SceneContent = null;
		}

		public override string ComponentName
		{
			get { return "HandleArea_Source";}
		}
	}
}
