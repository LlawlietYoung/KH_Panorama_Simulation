/****************************************************************************
 * 2025.8 MS-XVRBFNPAPWUI
 ****************************************************************************/

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using QFramework;
using SFB;

namespace KH_Panorama
{
	public partial class Module_Answer_Choice : UIElement, IPropertyModule
    {
        [SerializeField]
        private PropertyLayer propertyLayer;
        public PropertyLayer PropertyLayer => propertyLayer;
        public InputField tg_choiceitem;
        private List<InputField> tg_choiceitems = new List<InputField>();

        private void Awake()
		{
		}
		public void Init()
		{
            Btn_select.onClick.AddListener(() =>
            {
                string[] files = StandaloneFileBrowser.OpenFilePanel("选择背景图片", "", new ExtensionFilter[]
                {
                    new ExtensionFilter("image file","png","jpg","jpeg")
                }, false);
                if (files != null && files.Length != 0)
                {
                    IF_vidoefile.SetTextWithoutNotify(files[0]);
                    EnumEventSystem.Global.Send(UIEventID.SelectAnswerChoiceBG, files[0]);
                }
            });
            EnumEventSystem.Global.Register(UIEventID.CallAnswerChoice, (id, pars) =>
            {
                if (gameObject.activeInHierarchy) return;
                IF_Question.SetTextWithoutNotify(Convert.ToString(pars[0]));
                int choicenum = Convert.ToInt32(pars[1]);//一共几个选项
                //不管几个选项，选项合并为字符串，以“@”间隔
                string[] answers = Convert.ToString(pars[2]).Split('@');
                if(!(answers.Length == 1 && string.IsNullOrEmpty(answers[0])))
                {
                    for (int i = 0; i < answers.Length; i++)
                    {
                        InputField choice = Instantiate(tg_choiceitem, Choices);
                        tg_choiceitems.Add(choice);

                        choice.SetTextWithoutNotify(answers[i]);
                        int a = i;
                        choice.GetComponentInChildren<Button>().onClick.AddListener(() =>
                        {
                            Debug.Log("删除选项");
                            EnumEventSystem.Global.Send(UIEventID.AnswerConfig, "delete", tg_choiceitems.IndexOf(choice));
                            Destroy(choice.gameObject);
                            tg_choiceitems.Remove(choice);
                        });
                        choice.onEndEdit.AddListener(str =>
                        {
                            EnumEventSystem.Global.Send(UIEventID.AnswerConfig, "choice", tg_choiceitems.IndexOf(choice), str);
                        });
                        RefreshRightAnswerDD();
                    }
                }
                //正确答案
                int rightanswer = Convert.ToInt32(pars[3]);
                Open();
            });
            IF_Question.onEndEdit.AddListener(str =>
            {
                EnumEventSystem.Global.Send(UIEventID.AnswerConfig, "question", str);
            });
            Btm_add.onClick.AddListener(() =>
            {
                InputField choice = Instantiate(tg_choiceitem, Choices);
                tg_choiceitems.Add(choice);
                int a = tg_choiceitems.Count - 1;

                choice.GetComponentInChildren<Button>().onClick.AddListener(() =>
                {
                    Debug.Log("删除选项");
                    EnumEventSystem.Global.Send(UIEventID.AnswerConfig, "delete", tg_choiceitems.IndexOf(choice));
                    Destroy(choice.gameObject);
                    tg_choiceitems.Remove(choice);
                });
                choice.onEndEdit.AddListener(str =>
                {
                    EnumEventSystem.Global.Send(UIEventID.AnswerConfig, "choice", tg_choiceitems.IndexOf(choice), str);
                });
                EnumEventSystem.Global.Send(UIEventID.AnswerConfig, "addchoice");
                RefreshRightAnswerDD();
            });
            Dd_rightanswer.onValueChanged.AddListener(v =>
            {
                EnumEventSystem.Global.Send(UIEventID.AnswerConfig, "rightanwer", v);
            });

        }
        private void RefreshRightAnswerDD()
        {
            int va = Dd_rightanswer.value;
            Dd_rightanswer.ClearOptions();
            for (int i = 0; i < tg_choiceitems.Count; i++)
            {
                Dd_rightanswer.options.Add(new Dropdown.OptionData((i + 1).ToString()));
            }
            if (va >= Dd_rightanswer.options.Count) Dd_rightanswer.value = 0;
            else Dd_rightanswer.value = va;
        }
		protected override void OnBeforeDestroy()
		{
		}

        public void Open()
        {
            Show();
        }

        public void Close()
        {
            foreach (var item in tg_choiceitems)
            {
                Destroy(item.gameObject);
            }
            tg_choiceitems.Clear();
            this.Hide();
        }
    }
}