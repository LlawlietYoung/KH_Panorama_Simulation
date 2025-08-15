using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class DoubleClicker : MonoBehaviour,IPointerClickHandler
{
    public UnityEvent OnDoublueClick;
    public void OnPointerClick(PointerEventData eventData)
    {
        if(eventData.clickCount == 2)
        {
            Debug.Log("Ë«»÷");
            OnDoublueClick.Invoke();
        }
    }
}
