using DG.Tweening;
using QFramework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace KH_Panorama
{
    public class DragTrigger : DragItemBase
    {
        public GameObject dragger;
        private float triggerdistance;
        internal override void Start()
        {
            base.Start();
            window.OnDrop += Window_OnDrop;
        }


        internal override void SwitchMode(ViewMode mode)
        {
            base.SwitchMode(mode);
            switch (mode)
            {
                case ViewMode.Edit:
                    dragger.Hide();
                    break;
                case ViewMode.Preview:
                    dragger.Show();
                    break;
                default:
                    break;
            }
        }
        public void ResetPosition()
        {
            transform.DOLocalMove(_position, 0.1f);
        }
    }
}

