using DG.Tweening;
using KH_Panorama;
using QFramework;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace KH_Panorama
{
    public class Element_Handleable_Drag : Element_Handleable
    {
        public DragTrigger trigger;
        public DragTarget target;
        private float triggerdistance =>  target.GetComponent<RectTransform>().sizeDelta.x;
        private bool hideonstart = false;
        protected override void Start()
        {
            base.Start();
            trigger.window.OnDrop += Window_OnDrop;
            EnumEventSystem.Global.Register(UIEventID.DragInteractionConfig, (id, pars) =>
            {
                string type = Convert.ToString(pars[0]);
                switch (type)
                {
                    case "hideonstart":
                        hideonstart = Convert.ToBoolean(pars[1]);
                        break;
                    default:
                        break;
                }
            });
            doubleClicker.OnDoublueClick.AddListener(() =>
            {
                EnumEventSystem.Global.Send(UIEventID.CallPropertyItem, PropertyLayer.config_fordrag, hideonstart);
            });
        }

        private void Window_OnDrop()
        {
            if(viewMode == ViewMode.Preview)
            {
                if (Vector3.Distance(trigger.LocalPosition(), target.LocalPosition()) <= triggerdistance)
                {
                    trigger.transform.DOLocalMove(target.LocalPosition(), 0.1f);
                    //这里触发
                    Debug.Log("触发");
                    PreviewTriggerMethod();
                }
                else
                {
                    trigger.ResetPosition();
                }
            }
        }
        public override void SwitchMode(ViewMode mode)
        {
            base.SwitchMode(mode);
            switch (mode)
            {
                case ViewMode.Edit:
                    target.Show();
                    this.Show();
                    break;
                case ViewMode.Preview:
                    target.Hide();
                    if(hideonstart)
                    {
                        Hidden();
                    }
                    break;
                default:
                    break;
            }
        }
        internal override void Privew()
        {
            base.Privew();
            this.Show();
        }
        protected override void OnDeSelected()
        {
            base.OnDeSelected();
            trigger.DeSelect();
            target.DeSelect();
        }
        protected override void OnSelected()
        {
            base.OnSelected();
        }
    }
}

