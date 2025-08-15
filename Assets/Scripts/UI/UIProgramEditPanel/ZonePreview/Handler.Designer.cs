/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	public partial class Handler
	{
		[SerializeField] public UnityEngine.UI.Toggle Tg_editmode;
		[SerializeField] public UnityEngine.UI.Toggle Tg_priview;
		[SerializeField] public RectTransform Video_PlayHandle;

		public void Clear()
		{
			Tg_editmode = null;
			Tg_priview = null;
			Video_PlayHandle = null;
		}

		public override string ComponentName
		{
			get { return "Handler";}
		}
	}
}
