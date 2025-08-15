using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PanoramaCamera : MonoBehaviour
{
    public Camera _camera;
    private Vector3 lastmouse = Vector3.zero;
    // Start is called before the first frame update
    void Start()
    {
        Physics.queriesHitBackfaces = true;
        _camera = GetComponent<Camera>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(1))
        {
            Vector3 delta = Input.mousePosition - lastmouse;
            transform.Rotate(Vector3.up, -delta.x * Time.deltaTime * 10, Space.World);
            transform.Rotate(Vector3.right, delta.y * Time.deltaTime * 10, Space.Self);
        }
        lastmouse = Input.mousePosition;
    }
}
