using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class FixDetection : MonoBehaviour
{
    [HideInInspector]
    public FloatWindow FloatWindow;
    public Sprite sp_fix, sp_movable;
    private void Start()
    {
        FloatWindow = GetComponentInParent<FloatWindow>();
        GetComponent<Button>().onClick.AddListener(() =>
        {
            FloatWindow.Fixed = !FloatWindow.Fixed;
            if (FloatWindow.Fixed)
            {
                GetComponent<Image>().sprite = sp_fix;
                FloatWindow.FixToPanorama();
            }
            else
            {
                GetComponent<Image>().sprite = sp_movable;
            }
        });
    }
}
