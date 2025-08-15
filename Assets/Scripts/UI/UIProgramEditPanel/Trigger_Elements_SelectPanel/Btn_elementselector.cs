using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace KH_Panorama
{

    public class Btn_elementselector : MonoBehaviour
    {
        public DoubleClicker doubleClicker;
        [SerializeField]
        private Text tt_content;
        public string Content
        {
            set
            {
                Debug.Log(tt_content + "2");

                tt_content.text = value;
            }
        }
        public void SetContent(string content)
        {
            Debug.Log(content);
            Debug.Log(tt_content + "2");
            tt_content.text = content;
        }
        public void Init()
        {
            doubleClicker = GetComponent<DoubleClicker>();
            tt_content = GetComponentInChildren<Text>();
            Debug.Log(tt_content + "1");

        }
    }
}

