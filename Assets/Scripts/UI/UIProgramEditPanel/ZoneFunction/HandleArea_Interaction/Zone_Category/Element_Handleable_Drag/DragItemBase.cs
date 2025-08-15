using QFramework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
namespace KH_Panorama
{
    [RequireComponent(typeof(FloatWindow))]
    [RequireComponent(typeof(DoubleClicker))]
    public class DragItemBase : MonoBehaviour
    {
        public Guid Guid;

        private bool seleced = false;
        public GameObject sizehandler;
        public GameObject outline;
        public DoubleClicker doubleClicker;
        private FloatWindow _window;
        public FloatWindow window => _window ? _window : _window = GetComponent<FloatWindow>();
        private string imageurl = string.Empty;

        internal Vector3 _position = Vector3.zero;

        [SerializeField]
        private int type = 0;
        private bool transparent = false;
        private bool Transparent
        {
            get { return transparent; }
            set
            {
                transparent = value;
                outline.SetActive(transparent);
                GetComponent<Image>().color = transparent ? Color.clear : Color.white;
            }
        }
        internal ViewMode viewMode = ViewMode.Edit;
        internal virtual void Start()
        {
            Guid = Guid.NewGuid();
            _position = transform.localPosition;
            doubleClicker = GetComponent<DoubleClicker>();
            doubleClicker.OnDoublueClick.AddListener(() =>
            {
                if (seleced) return;
                seleced = true;
                sizehandler.Show();
                PropertySettingCaller caller = GetComponentInParent<PropertySettingCaller>();
                if (caller != null) caller.doubleClicker.OnDoublueClick.Invoke();
                EnumEventSystem.Global.Send(UIEventID.DragItemSelected, Guid.ToString());
                EnumEventSystem.Global.Send(UIEventID.CallPropertyItem, PropertyLayer.ImageSelect_fordragitem, imageurl, type, transparent);
            });
            EnumEventSystem.Global.Register(UIEventID.DragItemSelected, (id, pars) =>
            {
                string _guid = Convert.ToString(pars[0]);
                if(!Guid.ToString().Equals(_guid))
                {
                    DeSelect();
                }
            });
            EnumEventSystem.Global.Register(UIEventID.SelectDragItemImage, (id, pars) =>
            {
                if(!seleced) return;
                string type = Convert.ToString(pars[0]);
                switch (type)
                {
                    case "settexture":
                        imageurl = Convert.ToString(pars[1]);
                        if (File.Exists(imageurl))
                        {
                            Texture2D tex = SimulationManager.Instance.GetTextureByPath(imageurl);
                            if (tex != null)
                            {
                                Sprite sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero);
                                GetComponent<Image>().sprite = sp;
                            }
                        }
                        break;
                    case "settransparent":
                        Transparent = Convert.ToBoolean(pars[1]);
                        break;
                    default:
                        break;
                }

            });
            EnumEventSystem.Global.Register(UIEventID.SwitchViewMode, (id, pars) =>
            {
                ViewMode viewMode = (ViewMode)Convert.ToInt32(pars[0]);
                SwitchMode(viewMode);
            });
            window.OnDrop += Window_OnDrop;
        }

        protected virtual void Window_OnDrop()
        {
            switch (viewMode)
            {
                case ViewMode.Edit:
                    _position = transform.localPosition;
                    break;
                case ViewMode.Preview:

                    break;
                default:
                    break;
            }
        }

        internal virtual void SwitchMode(ViewMode mode)
        {
            viewMode = mode;
            switch (mode)
            {
                case ViewMode.Edit:
                    doubleClicker.enabled = true;
                    transform.localPosition = _position;
                    if(Transparent)
                    {
                        outline.Show();
                    }
                    break;
                case ViewMode.Preview:
                    seleced = false;
                    sizehandler.Hide();
                    doubleClicker.enabled = false;
                    transform.localPosition = _position;
                    if (Transparent)
                    {
                        outline.Hide();
                    }
                    break;
                default:
                    break;
            }
        }
        internal virtual void DeSelect()
        {
            seleced = false;
            sizehandler.Hide();
        }
    }
}

