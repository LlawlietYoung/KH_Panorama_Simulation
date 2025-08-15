using UnityEngine;
using QFramework;
using System;

namespace KH_Panorama
{
	public partial class PanoramaViewController : ViewController
	{
        private ResLoader mResLoader = null;
        void Start()
		{
            mResLoader = ResLoader.Allocate();
            // Code Here
            RenderTexture rt = mResLoader.LoadSync<RenderTexture>("Preview");
            MainCamera.GetComponent<Camera>().targetTexture = rt;
            EnumEventSystem.Global.Register(UIEventID.SwitchScene, SwitchScene);

        }

        private void SwitchScene(int id, object[] pars)
        {
            SceneMode sceneMode = (SceneMode)Convert.ToInt32(pars[0]);
            if (sceneMode == SceneMode.Panorama) return;
            //int sceneid = Convert.ToInt32(pars[1]);
            string _guid = Convert.ToString(pars[1]);
            Guid guid = new Guid(_guid);
            MissionScene tempscene = SimulationManager.Instance.GetScene(guid);
            if (tempscene != null)
            {
                Debug.Log("ÇÐ»»³¡¾°" + tempscene.Name + "  " + "ViewController");
                PanoramaPlayer.URL = tempscene.File;
            }
        }
    }
}
