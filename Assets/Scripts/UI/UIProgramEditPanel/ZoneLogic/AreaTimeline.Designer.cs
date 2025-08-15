/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	public partial class AreaTimeline
	{
		[SerializeField] public TimeScaleplate TimeScaleplate;

		public void Clear()
		{
			TimeScaleplate = null;
		}

		public override string ComponentName
		{
			get { return "AreaTimeline";}
		}
	}
}
