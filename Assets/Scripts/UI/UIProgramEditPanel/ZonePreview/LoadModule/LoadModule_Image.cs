using DG.Tweening;
using QFramework;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace KH_Panorama
{
    public enum ImageEndMode
    {
        click,
        delay
    }
    public class LoadModule_Image : LoadModuleBase
    {
        private string url;
        public RawImage rawimage;



        private bool fullscreen = false; 
        private Vector2 orisize = Vector2.zero;
        private Vector3 oripos = Vector3.zero;
        private ImageEndMode imageendmode = ImageEndMode.click;
        private float delayendtime = 3;
        private bool hideonpreview = true;//初始默认是否隐藏
        private bool stayonend = true;//一直保留到场景
        public Button btn_close;
        private Coroutine delaytrigger;

        protected override void Start()
        {
            base.Start();
            doubleClicker.OnDoublueClick.AddListener(() =>
            {
                EnumEventSystem.Global.Send(UIEventID.CallPropertyItem, PropertyLayer.ImageSelect, url, fullscreen, imageendmode, delayendtime, hideonpreview, stayonend);

            });
            EnumEventSystem.Global.Register(UIEventID.LoadImageConfig, (id, pars) =>
            {
                if (!selected) return;
                switch (Convert.ToString(pars[0]))
                {
                    case "selectimagefile":
                        url = Convert.ToString(pars[1]);
                        if (!string.IsNullOrEmpty(url))
                        {
                            rawimage.texture = SimulationManager.Instance.GetTextureByPath(url);
                        }
                        break;
                    case "FullScreen":
                        fullscreen = Convert.ToBoolean(pars[1]);
                        break;
                    case "EndMode":
                        imageendmode = (ImageEndMode)Convert.ToInt32(pars[1]);
                        break;
                    case "EndModeDelaytime":
                        delayendtime = Convert.ToSingle(pars[1]);
                        break;
                    case "HideOnPreview":
                        hideonpreview = Convert.ToBoolean(pars[1]);
                        break;
                    case "StayOnEnd":
                        stayonend = Convert.ToBoolean(pars[1]);
                        Debug.Log("设置了是否保留" + stayonend);
                        break;
                    default:
                        break;
                }

            });
            btn_close.onClick.AddListener(() =>
            {
                if(viewMode == ViewMode.Preview)
                {
                    PreviewTriggerMethod();
                    this.Hide();
                }
            });
        }
        public override void SwitchMode(ViewMode mode)
        {
            base.SwitchMode(mode);
            switch (mode)
            {
                case ViewMode.Edit:
                    this.Show();
                    GetComponent<RectTransform>().DOAnchorMax(Vector2.one / 2f, 0.2f);
                    GetComponent<RectTransform>().DOAnchorMin(Vector2.one / 2f, 0.2f);
                    GetComponent<RectTransform>().DOLocalMove(oripos, 0.2f);
                    GetComponent<RectTransform>().DOSizeDelta(orisize, 0.2f);
                    btn_close.Hide();
                    break;
                case ViewMode.Preview:
                    orisize = GetComponent<RectTransform>().sizeDelta;
                    oripos = GetComponent<RectTransform>().localPosition;
                    if(hideonpreview) this.Hide();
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
        public override void Play()
        {
            base.Play();
            this.Show();


            //如果不保留，判断关闭方式
            if(!stayonend)
            {
                if (fullscreen)
                {
                    //video.rectTransform.DOSizeDelta(GetComponent<RectTransform>().sizeDelta, 0.3f);
                    GetComponent<RectTransform>().DOAnchorMax(Vector2.one, 0.2f);
                    GetComponent<RectTransform>().DOAnchorMin(Vector2.zero, 0.2f);
                    GetComponent<RectTransform>().DOLocalMove(Vector3.zero, 0.2f);
                    GetComponent<RectTransform>().DOSizeDelta(Vector3.zero, 0.2f);
                    transform.parent.SetAsLastSibling();
                    transform.SetAsLastSibling();
                }
                switch (imageendmode)
                {
                    case ImageEndMode.click:
                        btn_close.Show();
                        break;
                    case ImageEndMode.delay:
                        this.Delay(delayendtime, () =>
                        {
                            if (viewMode == ViewMode.Edit) return;
                            PreviewTriggerMethod();
                            this.Hide();
                        });
                        break;
                    default:
                        break;
                }
            }
            else
            {
                this.Delay(0.1f, () =>
                {
                    if (viewMode == ViewMode.Edit) return;
                    PreviewTriggerMethod();
                }).Execute();
            }
        }
    }
}

