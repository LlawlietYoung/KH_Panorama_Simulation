using QFramework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
namespace KH_Panorama
{
    public class Element_Handleable_Click : Element_Handleable
    {
        private string sp_normal, sp_pressed;
        private Button btn;
        public GameObject outline;//用于在隐藏状态下，编辑模式下显示
        private bool transparent = false;
        private bool Transparent
        {
            get => transparent;
            set
            {
                transparent = value;
                if(transparent)
                {
                    btn.GetComponent<Image>().color = Color.clear;
                    btn.transition = Selectable.Transition.None;
                    outline.Show();
                }
                else
                {
                    btn.GetComponent<Image>().color = Color.white;
                    btn.transition = Selectable.Transition.SpriteSwap;
                    outline.Hide();
                }
            }
        }
        private bool hideonstart = false;
        protected override void Start()
        {
            base.Start();
            btn = GetComponent<Button>();
            btn.onClick.AddListener(() =>
            {
                PreviewTriggerMethod();
            });
            doubleClicker.OnDoublueClick.AddListener(() =>
            {
                EnumEventSystem.Global.Send(UIEventID.CallClickConfig, sp_normal, sp_pressed, Transparent);
                EnumEventSystem.Global.Send(UIEventID.CallPropertyItem, PropertyLayer.ImageSelect_ForClick);
            });
            EnumEventSystem.Global.Register(UIEventID.ClickElementConfig, (id, pars) =>
            {
                if (!selected) return;
                string type = Convert.ToString(pars[0]);
                SpriteState state = btn.spriteState;

                switch (type)
                {
                    case "normal":
                        sp_normal = Convert.ToString(pars[1]);
                        Texture2D tex_normal = SimulationManager.Instance.GetTextureByPath(sp_normal);
                        Sprite sp_nor = Sprite.Create(tex_normal, new Rect(0, 0, tex_normal.width, tex_normal.height), Vector2.zero);
                        GetComponent<Image>().sprite = sp_nor;
                        state.selectedSprite = sp_nor;
                        state.highlightedSprite = sp_nor;
                        break;
                    case "pressed":
                        sp_pressed = Convert.ToString(pars[1]);
                        Texture2D tex_pressed = SimulationManager.Instance.GetTextureByPath(sp_pressed);
                        Sprite sp_pre = Sprite.Create(tex_pressed, new Rect(0, 0, tex_pressed.width, tex_pressed.height), Vector2.zero);
                        state.disabledSprite = sp_pre;
                        state.pressedSprite = sp_pre;
                        break;
                    case "transparent":
                        Transparent = Convert.ToBoolean(pars[1]);
                        break;
                    case "hideonstart":
                        hideonstart = Convert.ToBoolean(pars[1]);
                        break;
                    default:
                        break;
                }
                btn.spriteState = state;
            });
        }
        public override void SwitchMode(ViewMode mode)
        {
            base.SwitchMode(mode);
            switch (mode)
            {
                case ViewMode.Edit:
                    this.Show();
                    if(Transparent)
                    {
                        outline.Show();
                    }
                    break;
                case ViewMode.Preview:
                    if(Transparent)
                    {
                        outline.Hide();
                    }
                    if (hideonstart) this.Hide();
                    break;
                default:
                    break;
            }
        }
        internal override void Privew()
        {
            base.Privew();
            if(viewMode == ViewMode.Preview)
            {
                this.Show();
            }
        }
    }
}

