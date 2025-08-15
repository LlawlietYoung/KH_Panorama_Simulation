using DG.Tweening;
using QFramework;
using RenderHeads.Media.AVProVideo;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace KH_Panorama
{
    public class LoadModule_Video : LoadModuleBase
    {


        private bool full_screen = false;
        public DisplayUGUI video;
        private string url;
        private Vector2 orisize = Vector2.zero;
        private Vector3 oripos = Vector3.zero;
        protected override void Start()
        {
            base.Start();
            //当属性栏选择了视频文件
            //EnumEventSystem.Global.Register(UIEventID.SelectVideoFile, SelectVideoFile);
            EnumEventSystem.Global.Register(UIEventID.VideoConfig, (id, pars) =>
            {
                if(selected)
                {
                    string type = Convert.ToString(pars[0]);
                    switch (type)
                    {
                        case "FullScreen":
                            full_screen = Convert.ToBoolean(pars[1]);
                            break;
                        case "SelectVideoFile":
                            url = Convert.ToString(pars[1]);
                            video.Player.OpenMedia(MediaPathType.AbsolutePathOrURL, url, false);
                            break;
                        default:
                            break;
                    }
                }
            });
            doubleClicker.OnDoublueClick.AddListener(() =>
            {
                //唤出视频属性面板
                EnumEventSystem.Global.Send(UIEventID.CallVideoConfigProperty, url);
            });

            video.Player.Events.AddListener(PlayerEventListener);
        }

        private void PlayerEventListener(MediaPlayer vp, MediaPlayerEvent.EventType evet, ErrorCode code)
        {
            if (evet == MediaPlayerEvent.EventType.FinishedPlaying)
            {
                PreviewTriggerMethod();
                this.Hide();
            }
        }

        private void SelectVideoFile(int id, object[] pars)
        {
            if (selected)
            {
                url = Convert.ToString(pars[0]);
                video.Player.OpenMedia(MediaPathType.AbsolutePathOrURL, url, false);
            }
        }
        public override void Play()
        {
            base.Play();
            this.Show();
            video.Player.Play();
            if(full_screen)
            {
                //video.rectTransform.DOSizeDelta(GetComponent<RectTransform>().sizeDelta, 0.3f);
                GetComponent<RectTransform>().DOAnchorMax(Vector2.one, 0.2f);
                GetComponent<RectTransform>().DOAnchorMin(Vector2.zero, 0.2f);
                GetComponent<RectTransform>().DOLocalMove(Vector3.zero, 0.2f);
                GetComponent<RectTransform>().DOSizeDelta(Vector3.zero, 0.2f);
                transform.parent.SetAsLastSibling();
                transform.SetAsLastSibling();
            }
        }
        public override void SwitchMode(ViewMode mode)
        {
            base.SwitchMode(mode);
            switch (mode)
            {
                case ViewMode.Edit:
                    this.Show();
                    video.Player.Rewind(true);
                    GetComponent<RectTransform>().DOAnchorMax(Vector2.one / 2f, 0.2f);
                    GetComponent<RectTransform>().DOAnchorMin(Vector2.one / 2f, 0.2f);
                    GetComponent<RectTransform>().DOLocalMove(oripos, 0.2f);
                    GetComponent<RectTransform>().DOSizeDelta(orisize, 0.2f);
                    break;
                case ViewMode.Preview:
                    this.Hide();
                    orisize = GetComponent<RectTransform>().sizeDelta;
                    oripos = GetComponent<RectTransform>().localPosition;
                    break;
                default:
                    break;
            }
        }
        public override void Hidden()
        {
            base.Hidden();
            orisize = GetComponent<RectTransform>().sizeDelta;
            oripos = GetComponent<RectTransform>().localPosition;
        }
    }
}

