using UnityEngine;
using QFramework;
using System.Xml;
using System;
using System.Collections.Generic;

namespace KH_Panorama
{
	public partial class PanoramaController : ViewController
	{
		public PanoramaPlayer PanoramaPlayerPrefab;
        private List<PanoramaPlayer> panoramaPlayers = new List<PanoramaPlayer>();

        private void Start()
        {
            EnumEventSystem.Global.Register<EventID>(EventID.PrivewPanoramaSource, PriviewPanoramaSource);
        }

        private void PriviewPanoramaSource(int arg1, object[] paramers)
        {
            switch ((EventID)arg1)
            {
                case EventID.PrivewPanoramaSource:
                    ShowPanoramaPlayer(Convert.ToString(paramers[0]), Convert.ToString(paramers[1]), (SourceItemType)Convert.ToInt32(paramers[2]));
                    break;
                default:
                    break;
            }
        }
        private void ShowPanoramaPlayer(string guid,string url,SourceItemType sourceItemType)
        {
            Debug.Log(guid + " " + url  + " " + sourceItemType);
            var player = panoramaPlayers.Find(p => p.Uniqueguid == guid);
            if (player == null)
            {
                player = Instantiate(PanoramaPlayerPrefab, Vector3.zero, Quaternion.identity, transform);
                player.Uniqueguid = guid;
                //player.SourceItemType = sourceItemType;
                player.URL = url;
                panoramaPlayers.Add(player);
            }
            player.Show();
            panoramaPlayers.ForEach(p =>
            {
                if (p.Uniqueguid != guid) p.Hide();
            });
        }
    }
}
