using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace KH_Panorama
{
	public class UIMenuPanelData : UIPanelData
	{
	}
	public partial class UIMenuPanel : UIPanel
	{
		protected override void OnInit(IUIData uiData = null)
		{
			mData = uiData as UIMenuPanelData ?? new UIMenuPanelData();
			// please add init code here
		}
		
		protected override void OnOpen(IUIData uiData = null)
		{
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
