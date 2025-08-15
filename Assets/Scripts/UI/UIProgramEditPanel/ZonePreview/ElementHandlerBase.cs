using QFramework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
namespace KH_Panorama
{
    public enum UI_Edge
    {
        None,
        TopLeft,
        TopRight,
        BottomLeft,
        BottomRight,
        Mid
    }
    public class ElementHandlerBase : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerEnterHandler, IPointerExitHandler, IPointerUpHandler, ISelectHandler, IPointerMoveHandler
    {
        public Transform LU, RU, LD, RD;
        public RectTransform Panel;
        private Vector2 v2PointEnter;
        // 当前操作方向
        public UI_Edge ui_edge = UI_Edge.None;

        public void OnDrag(PointerEventData eventData)
        {

        }

        public void OnPointerDown(PointerEventData eventData)
        {

        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            StartCoroutine("edgeJudge");
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
            StopCoroutine("edgeJudge");
        }

        public void OnPointerMove(PointerEventData eventData)
        {
            Debug.Log(111111);

        }

        public void OnPointerUp(PointerEventData eventData)
        {

        }

        public void OnSelect(BaseEventData eventData)
        {
            Debug.Log("被选择");
            Panel.Show();
        }
        /// <summary>
        /// 边缘判断协程
        /// </summary>
        /// <returns></returns>
        IEnumerator edgeJudge()
        {
            yield return new WaitForEndOfFrame();
            while (true)
            {
                //通过图片内部点的位置与四边的距离 判断上下左右
                RectTransformUtility.ScreenPointToLocalPointInRectangle(Panel,
                    Input.mousePosition, null,
                    out v2PointEnter);

                //  Debug.Log("_pos:" + v2PointEnter);  
                ui_edge = GetCurrentEdge(v2PointEnter);
                switch (ui_edge)
                {
                    case UI_Edge.None:
                        break;
                    case UI_Edge.TopLeft:
                    case UI_Edge.BottomRight:
                        Cursor.SetCursor(SimulationManager.Instance.cornerArrows[0], Vector2.zero, CursorMode.Auto);
                        break;
                    case UI_Edge.TopRight:
                    case UI_Edge.BottomLeft:
                        Cursor.SetCursor(SimulationManager.Instance.cornerArrows[1], Vector2.zero, CursorMode.Auto);
                        break;
                    case UI_Edge.Mid:
                        Cursor.SetCursor(SimulationManager.Instance.crossArrow, Vector2.zero, CursorMode.Auto);
                        break;
                    default:
                        break;
                }
                yield return new WaitForEndOfFrame();
            }

        }
        /// <summary>
        /// 判断鼠标在 Panel 的那个边缘
        /// </summary>
        /// <param name="pos"></param>
        /// <returns></returns>
        private UI_Edge GetCurrentEdge(Vector2 pos)
        {

            if (pos.x < -Panel.sizeDelta.x / 2 + 20 && pos.y > Panel.sizeDelta.y / 2 - 20)
            {
                return UI_Edge.TopLeft;
            }

            else if (pos.x > Panel.sizeDelta.x / 2 - 20 && pos.y > Panel.sizeDelta.y / 2 - 20)
            {
                return UI_Edge.TopRight;
            }
            else if (pos.x < -Panel.sizeDelta.x / 2 + 20 && pos.y < -Panel.sizeDelta.y / 2 + 20)
            {
                return UI_Edge.BottomLeft;
            }
            else if (pos.x > Panel.sizeDelta.x / 2 - 20 && pos.y < -Panel.sizeDelta.y / 2 + 20)
            {
                return UI_Edge.BottomRight;
            }
            else return UI_Edge.Mid;
            return UI_Edge.None;
        }
    }
}