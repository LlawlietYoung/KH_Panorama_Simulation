using QFramework;
using RenderHeads.Media.AVProVideo;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace KH_Panorama
{
    public class PanoramaPlayer : MonoBehaviour/*, IPointerDownHandler, IDragHandler*/
    {
        private string url;
        public string URL
        {
            get => url;
            set
            {
                if (url == value) return;
                url = value;
                SourceItemType = url.GetFileType();
                Debug.Log("场景文件类型" + SourceItemType);
                switch (SourceItemType)
                {
                    case FileType.Image:
                        _player.CloseMedia();
                        GetComponent<ApplyToMesh>().DefaultTexture = SimulationManager.Instance.GetTextureByPath(url);
                        break;
                    case FileType.Video:
                        //创建缩略图
                        //本地创建缩略图
                        //SetThumnail(url);
                        _player.OpenMedia(MediaPathType.AbsolutePathOrURL, URL, false);
                        break;
                    default:
                        break;
                }
            }
        }
        public string Uniqueguid { get; set; }

        [HideInInspector]
        public FileType SourceItemType;
        public ApplyToMesh _ApplyToMesh;
        public MediaPlayer _player;

        public PanoramaCamera _camera;


        public Transform fixedpointparent;
        public FixedPoint fixedPoint;
        private List<FixedPoint> fixedPoints = new List<FixedPoint>();

        private void Start()
        {
            EnumEventSystem.Global.Register(UIEventID.FixPoint, (id, pars) =>
            {
                string guid = Convert.ToString(pars[0]);
                Vector2 vector2 = Vector2.zero;
                vector2.x = Convert.ToSingle(pars[1]);
                vector2.y = Convert.ToSingle(pars[2]);
                SpawnFixedPoint(vector2, guid);
            });
        }
        public void Play()
        {
            switch (SourceItemType)
            {
                case FileType.Image:
                    break;
                case FileType.Video:
                    _player.Play();
                    break;
                default:
                    break;
            }
        }
        public void Stop()
        {
            switch (SourceItemType)
            {
                case FileType.Image:
                    break;
                case FileType.Video:
                    _player.Stop();
                    break;
                default:
                    break;
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Right)
            {
                Debug.Log(transform.InverseTransformPoint(eventData.pointerPressRaycast.worldPosition));
                Debug.Log(transform.InverseTransformVector(eventData.pointerPressRaycast.worldPosition));
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                transform.Rotate(Vector3.up, eventData.delta.x * Time.deltaTime * 10, Space.World);
                transform.Rotate(Vector3.right, -eventData.delta.y * Time.deltaTime * 10, Space.World);
            }
        }

        public void SpawnFixedPoint(Vector2 screenopint,string guid)
        {
            RaycastHit hit;
            if(Physics.Raycast(_camera._camera.ScreenPointToRay(screenopint), out hit, 30, 1 << 6))
            {
                FixedPoint point = Instantiate(fixedPoint, fixedpointparent);
                point.bindpropertyguid = guid;
                point.transform.position = hit.point;
                fixedPoints.Add(point);
            }
        }
    }
}
