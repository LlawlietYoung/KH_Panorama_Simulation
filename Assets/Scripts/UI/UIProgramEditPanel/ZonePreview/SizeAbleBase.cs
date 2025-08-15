using QFramework;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace KH_Panorama
{
    [RequireComponent(typeof(FloatWindow))]
    public class SizeAbleBase : PropertySettingCaller
    {
        private RectTransform selfrect;
        private FloatWindow floatwindow;
        protected override void Start()
        {
            base.Start();
            selfrect = GetComponent<RectTransform>();
            floatwindow = GetComponent<FloatWindow>();
            EnumEventSystem.Global.Register(UIEventID.ResizeFromProperty, SetTransform);
            doubleClicker.OnDoublueClick.AddListener(() =>
            {
                EnumEventSystem.Global.Send(UIEventID.CallPropertyItem, PropertyLayer.Size);
            });
        }

        private void SetTransform(int id, object[] pars)
        {
            float w = Convert.ToSingle(pars[0]);
            float h = Convert.ToSingle(pars[1]);
            float x = Convert.ToSingle(pars[2]);
            float y = Convert.ToSingle(pars[3]);
            float r = Convert.ToSingle(pars[4]);
            selfrect.sizeDelta = new Vector2(w, h);
            selfrect.localPosition = new Vector2(x, y);
            Vector3 euler = selfrect.localEulerAngles;
            euler.z = r;
            selfrect.localEulerAngles = euler;
        }
    }
}

