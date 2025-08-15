/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	public partial class ZoneFunction
	{
		[SerializeField] public HandleArea_Scene HandleArea_Scene;
		[SerializeField] public HandleArea_Interaction HandleArea_Interaction;
		[SerializeField] public HandleArea_Source HandleArea_Source;

		public void Clear()
		{
			HandleArea_Scene = null;
			HandleArea_Interaction = null;
			HandleArea_Source = null;
		}

		public override string ComponentName
		{
			get { return "ZoneFunction";}
		}
	}
}
