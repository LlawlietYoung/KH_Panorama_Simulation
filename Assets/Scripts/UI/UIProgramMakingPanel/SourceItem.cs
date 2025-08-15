using KH_Panorama;
using QFramework;
using RenderHeads.Media.AVProVideo;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
namespace KH_Panorama
{
    public enum SourceItemType
    {
        Picture,
        Video
    }
    public struct ThumbnailData
    {
        public Action OnComplete;      //回调函数
        public float thumbnailTime;    //时间戳，用于生成缩略图的位置
        public MediaPlayer mediaPlayer;
    }
    public class SourceItem : MonoBehaviour
    {
        private string bindsourceurl;
        public string BindSourceURL
        {
            get => bindsourceurl;
            set
            {
                bindsourceurl = value;
                switch (SourceType)
                {
                    case SourceItemType.Picture:
                        GetComponent<RawImage>().texture = SimulationManager.Instance.GetTextureByPath(bindsourceurl);
                        break;
                    case SourceItemType.Video:
                        DisplayUGUI display = GetComponent<DisplayUGUI>();
                        if (display != null)
                        {
                            //创建缩略图
                            //GenThumbnail(display.Player, value);
                            Task<RenderTexture> gettexture = SimulationManager.Instance.GetVideoThumbnail(bindsourceurl);
                            gettexture.ContinueWith(t =>
                            {
                                display.DefaultTexture = t.Result;
                            });
                        }
                        break;
                    default:
                        break;
                }
            }
        }
        public string Uniqueguid { get; set; }
        public SourceItemType SourceType;


        public void Init()
        {
            Toggle tg = GetComponent<Toggle>();
            tg.onValueChanged.AddListener(b =>
            {
                EnumEventSystem.Global.Send<EventID>(EventID.PrivewPanoramaSource, Uniqueguid, BindSourceURL, SourceType);
            });
        }
    }

}
