/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	public partial class HandleArea_Interaction
	{
		[SerializeField] public UnityEngine.UI.ScrollRect SceneListArea;
		[SerializeField] public RectTransform InteractionListContent;
		[SerializeField] public Zone_Category Zone_Category;
		[SerializeField] public Zone_Load Zone_Load;
		[SerializeField] public Zone_Question Zone_Question;

		public void Clear()
		{
			SceneListArea = null;
			InteractionListContent = null;
			Zone_Category = null;
			Zone_Load = null;
			Zone_Question = null;
		}

		public override string ComponentName
		{
			get { return "HandleArea_Interaction";}
		}
	}
}
