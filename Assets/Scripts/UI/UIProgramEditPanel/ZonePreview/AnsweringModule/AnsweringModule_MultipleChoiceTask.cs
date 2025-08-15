using QFramework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
namespace KH_Panorama
{
    public enum ChoiceType
    {
        Multiple,
        Single
    }
    public class Question_MultipleChoice
    {
        public ChoiceType ChoiceType = ChoiceType.Single;
        public string Question { get; set; }
        public string[] Choices { get; set; }
        public int[] AnswerIndex { get; set; }
    }

    public class AnsweringModule_MultipleChoiceTask : AnsweringModuleBase
    {
        public Text QuestionText;
        public Toggle tg_choiceitem_pre;
        private List<Toggle> choices = new List<Toggle>();
        public Transform layout;
        public Button btn_confirm;
        public Image BG;

        private string question;
        private List<string> answers = new List<string>();
        private int rightanswer = 0;

        private bool open = false;
        public void Init(Question_MultipleChoice question_MultipleChoice)
        {
            QuestionText.text = question_MultipleChoice.Question;
            for (int i = 0; i < question_MultipleChoice.Choices.Length; i++)
            {
                Toggle tg = Instantiate(tg_choiceitem_pre, layout);
                choices.Add(tg);
                tg.GetComponentInChildren<Text>().text = question_MultipleChoice.Choices[i];
                tg.group = layout.GetComponent<ToggleGroup>();
            }
            btn_confirm.onClick.AddListener(() =>
            {
                this.Hide();
                switch (question_MultipleChoice.ChoiceType)
                {
                    case ChoiceType.Multiple:
                        break;
                    case ChoiceType.Single:
                        break;
                    default:
                        break;
                }
            });
        }
        protected override void Start()
        {
            base.Start();
            EnumEventSystem.Global.Register(UIEventID.SelectAnswerChoiceBG, (id, pars) =>
            {
                if (!selected) return;
                Texture2D tex = SimulationManager.Instance.GetTextureByPath(Convert.ToString(pars[0]));
                Sprite sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero);
                BG.sprite = sp;
                BG.color = Color.white;
            });
            doubleClicker.OnDoublueClick.AddListener(() =>
            {
                if (open) return;
                open = true;
                string an = "";
                for (int i = 0; i < answers.Count; i++)
                {
                    an += answers[i];
                    if (i < answers.Count - 1) an += "@";
                }
                Debug.Log("选择题双击");
                EnumEventSystem.Global.Send(UIEventID.CallAnswerChoice, question, answers.Count, an, rightanswer);
                //EnumEventSystem.Global.Send(UIEventID.CallAnswerChoice, question, answers.Count, an, rightanswer);
            });
            EnumEventSystem.Global.Register(UIEventID.AnswerConfig, (id, pars) =>
            {
                if (!selected)
                {
                    return;
                }
                switch (Convert.ToString(pars[0]))
                {
                    case "question":
                        string quetion = Convert.ToString(pars[1]);
                        QuestionText.text = quetion;
                        this.question = quetion;
                        break;
                    case "addchoice":
                        Toggle tg = Instantiate(tg_choiceitem_pre, layout);
                        choices.Add(tg);
                        answers.Add("");
                        tg.group = layout.GetComponent<ToggleGroup>();
                        break;
                    case "choice":
                        int a = Convert.ToInt32(pars[1]);
                        if(a >= choices.Count)
                        {
                            
                        }
                        else
                        {
                            string an = Convert.ToString(pars[2]);
                            choices[a].GetComponentInChildren<Text>().text = an;
                            answers[a] = an;
                        }
                        break;
                    case "delete":
                        int b = Convert.ToInt32(pars[1]);
                        Debug.Log(b);
                        Destroy(choices[b].gameObject);
                        choices.RemoveAt(b);
                        answers.RemoveAt(b);
                        break;
                    case "rightanwer":
                        int c = Convert.ToInt32(pars[1]);
                        rightanswer = c;
                        break;
                    default:
                        break;
                }
            });
            btn_confirm.onClick.AddListener(() =>
            {
                if(viewMode == ViewMode.Preview)
                {
                    //PreviewTriggerMethod();
                    int a = -1;
                    for (int i = 0; i < choices.Count; i++)
                    {
                        if (choices[i].isOn)
                        {
                            a = i;
                            break;
                        }
                    }
                    bool b = a == rightanswer;
                    //反馈结果触发控件
                    ZonePreview zonePreview = UIKit.GetPanel<UIProgramEditPanel>().ZonePreview;
                    if(b)
                    {
                        if(!string.IsNullOrEmpty(rightbindresultguid))
                        {
                            LoadModuleBase module = zonePreview.loadModuleBases.FirstOrDefault(m => m.propertyguid.ToString() == rightbindresultguid);
                            if(module != null)
                            {
                                module.Play();
                            }
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(wrongbindresultguid))
                        {
                            LoadModuleBase module = zonePreview.loadModuleBases.FirstOrDefault(m => m.propertyguid.ToString() == wrongbindresultguid);
                            if (module != null)
                            {
                                module.Play();
                            }
                        }
                    }
                    ///////////////////////////////
                    this.Hide();
                }
            });
        }
        public void Init()
        {
            
        }
        protected override void OnDeSelected()
        {
            base.OnDeSelected();
            open = false;
        }
        public override void Preview()
        {
            base.Preview();
            this.Show();
            transform.parent.SetAsLastSibling();
            transform.SetAsLastSibling();
        }
        public override void SwitchMode(ViewMode mode)
        {
            base.SwitchMode(mode);
            switch (mode)
            {
                case ViewMode.Edit:
                    this.Show();
                    break;
                case ViewMode.Preview:
                    this.Hide();
                    break;
                default:
                    break;
            }
        }
        
    }
}