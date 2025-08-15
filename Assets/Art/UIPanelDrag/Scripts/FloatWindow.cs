using KH_Panorama;
using QFramework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum DragDirection
{
    None,
    Left,
    Top,
    Right,
    Bottom,
    LeftTop,
    LeftBottom,
    RightTop,
    RightBottom,
    Center,
}
public class FloatWindow : MonoBehaviour
{
    public Vector2 minSize = new Vector2(540, 280);


    private RectTransform rectTransform;
    private DragDirection dragDirection = DragDirection.None;
    private Vector2 lastPos;
    private Vector3 offset;

    private DoubleClicker doubleClicker;

    private Canvas canvas;
    public Canvas UICanvas
    {
        get
        {
            return canvas;
        }
    }
    //固定跟随到全景场景
    [HideInInspector]
    public bool Fixed = false;
    private Vector3 fixedpos;

    public event Action OnDrop;

    void Start()
    {
        canvas = FindObjectOfType<Canvas>();
        rectTransform = GetComponent<RectTransform>();
        doubleClicker = GetComponent<DoubleClicker>() ?? gameObject.AddComponent<DoubleClicker>();
        doubleClicker.OnDoublueClick.AddListener(() =>
        {
            EnumEventSystem.Global.Send(UIEventID.SetSizeByElement, rectTransform.sizeDelta.x, rectTransform.sizeDelta.y);
            EnumEventSystem.Global.Send(UIEventID.SetTransformByElement, "r", rectTransform.eulerAngles.z);
        });
    }

    private void FloatingWindow(DragDirection dragDirection, Vector2 offsetValue)
    {
        if (Fixed) return;

        Vector2 size = Vector2.zero;
        switch (dragDirection)
        {
            case DragDirection.None:
                return;
            case DragDirection.Left:

                offsetValue.y = 0;
                size = rectTransform.rect.size - new Vector2(offsetValue.x, offsetValue.y);//移动的新区域大小
                break;
            case DragDirection.Top:

                offsetValue.x = 0;
                size = rectTransform.rect.size + new Vector2(offsetValue.x, offsetValue.y);//移动的新区域大小
                break;
            case DragDirection.Right:

                offsetValue.y = 0;
                size = rectTransform.rect.size + new Vector2(offsetValue.x, offsetValue.y);//移动的新区域大小
                break;
            case DragDirection.Bottom:

                offsetValue.x = 0;
                size = rectTransform.rect.size - new Vector2(offsetValue.x, offsetValue.y);//移动的新区域大小
                break;
            case DragDirection.LeftTop:


                size = rectTransform.rect.size + new Vector2(-offsetValue.x, offsetValue.y);//移动的新区域大小
                break;
            case DragDirection.LeftBottom:

                size = rectTransform.rect.size - new Vector2(offsetValue.x, offsetValue.y);//移动的新区域大小
                break;
            case DragDirection.RightTop:


                size = rectTransform.rect.size + new Vector2(offsetValue.x, offsetValue.y);//移动的新区域大小
                break;
            case DragDirection.RightBottom:
                size = rectTransform.rect.size + new Vector2(offsetValue.x, -offsetValue.y);//移动的新区域大小
                break;
            default:
                break;
        }
        size.x = Mathf.Max(size.x, minSize.x);
        size.y = Mathf.Max(size.y, minSize.y);


        rectTransform.SetRectTransformSizeWithCurrentAnchors(size.x, size.y);
        EnumEventSystem.Global.Send(UIEventID.SetSizeByElement, size.x, size.y);
    }


    public void SetDragDirection(DragDirection dragDirection)
    {
        if (Fixed) return;

        this.dragDirection = dragDirection;

        switch (dragDirection)
        {
            case DragDirection.None:
                return;
            case DragDirection.Left:
                SetPovit(new Vector2(1, 0.5f));


                break;
            case DragDirection.Top:
                SetPovit(new Vector2(0.5f, 0));


                break;
            case DragDirection.Right:
                SetPovit(new Vector2(0, 0.5f));


                break;
            case DragDirection.Bottom:
                SetPovit(new Vector2(0.5f, 1f));

                break;
            case DragDirection.LeftTop:
                SetPovit(new Vector2(1f, 0f));


                break;
            case DragDirection.LeftBottom:
                SetPovit(new Vector2(1f, 1f));


                break;
            case DragDirection.RightTop:
                SetPovit(new Vector2(0f, 0f));


                break;
            case DragDirection.RightBottom:
                SetPovit(new Vector2(0f, 1f));

                break;

            case DragDirection.Center:
                SetPovit(new Vector2(0.5f, 0.5f));

                break;
            default:
                break;
        }
    }

    public void SetPovit(Vector2 povit)
    {
        if (Fixed) return;

        rectTransform.SetRectTransformPivot(povit);
    }

    public void FixToPanorama()
    {
        fixedpos = transform.localPosition;
        RectTransform parentrect = rectTransform.parent.GetComponent<RectTransform>();
        Debug.Log(parentrect.rect.width + "    " + parentrect.rect.height);
        float fw = Screen.width / parentrect.rect.width;
        float fh = Screen.height / parentrect.rect.height;
        fixedpos.x *= fw; 
        fixedpos.y *= fh;
        fixedpos.x += Screen.width / 2f;
        fixedpos.y += Screen.width / 2f;
        Debug.Log(fixedpos);
        EnumEventSystem.Global.Send(UIEventID.FixPoint, GetComponentInParent<PropertySettingCaller>().propertyguid.ToString(), fixedpos.x, fixedpos.y);
    }

    public void OnBeginDrag()
    {
        if (Fixed) return;
        transform.SetAsLastSibling();

        if (dragDirection == DragDirection.Center)
        {
            offset = UIUtil.GetScreenPointToWorldPointInRectangle(Input.mousePosition, UICanvas);
            offset = new Vector3(transform.position.x, transform.position.y, offset.z) - offset;
        }
        else
        {
            lastPos = rectTransform.GetScreenPointToLocalPointInRectangle(Input.mousePosition, UICanvas);

        }

    }

    public void OnDrag()
    {
        if(Fixed) return;
        if (dragDirection == DragDirection.Center)
        {
            transform.position = UIUtil.GetScreenPointToWorldPointInRectangle(Input.mousePosition, UICanvas) + offset;

        }
        else
        {

            Vector3 mousePosition = Input.mousePosition;

            Vector2 offset = rectTransform.GetScreenPointToLocalPointInRectangle(mousePosition, UICanvas) - lastPos;
            lastPos = rectTransform.GetScreenPointToLocalPointInRectangle(mousePosition, UICanvas);
            FloatingWindow(dragDirection, offset);
        }
    }
    public void OnEndDrag()
    {
        if (Fixed) return;

        dragDirection = DragDirection.None;
        OnDrop?.Invoke();

    }


}
