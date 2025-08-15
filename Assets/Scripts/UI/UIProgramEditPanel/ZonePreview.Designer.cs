/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	public partial class ZonePreview
	{
		[SerializeField] public UnityEngine.UI.RawImage ViewPanorama;
		[SerializeField] public RenderHeads.Media.AVProVideo.DisplayUGUI View2D;
		[SerializeField] public ElementParent ElementParent;
		[SerializeField] public LoadModule LoadModule;
		[SerializeField] public AnsweringModule AnsweringModule;
		[SerializeField] public Handler ViewHandler;

		public void Clear()
		{
			ViewPanorama = null;
			View2D = null;
			ElementParent = null;
			LoadModule = null;
			AnsweringModule = null;
			ViewHandler = null;
		}

		public override string ComponentName
		{
			get { return "ZonePreview";}
		}
	}
}
