using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Tg_scene_select_item : MonoBehaviour
{
    public Text tt_white,tt_black;
    public Toggle toggle;
    private int sceneid;
    public int SceneID
    {
        get { return sceneid; }
        private set { sceneid = value; }
    }
    private string scenename;
    public string SceneName
    {
        get { return scenename; }
        private set { scenename = value; }
    }
    private Guid sceneguid;
    public Guid SceneGUID
    {
        get { return sceneguid; }
        private set { sceneguid = value; }
    }
    public void SetScene(Guid guid, int index,string scenename)
    {
        SceneGUID = guid;
        string label = (index + 1) + "-" + scenename;
        tt_black.text = label;
        tt_white.text = label;
        SceneID = index;
        SceneName = scenename;
    }
}
