using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


#region 用于任务项目编辑时的Models
/// <summary>
/// 任务项目
/// </summary>
public class MissionProgram
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string Directory {  get; set; }
    public DateTime CreatDate { get; set; }

    public List<MissionScene> MissionScenes { get; set; } = new List<MissionScene>();
    public void AddScene(MissionScene scene)
    {
        scene.Id = MissionScenes.Count;
        MissionScenes.Add(scene);
    }
    public void RemoveScene(Guid id)
    {
        var scene = MissionScenes.Find(s => s.Guid == id);
        if (scene != null) MissionScenes.Remove(scene);
        for (int i = 0; i < MissionScenes.Count; i++)
        {
            MissionScenes[i].Guid = id;
        }
    }

    internal MissionScene GetScene(Guid sceneid)
    {
        if (MissionScenes.Exists(s => s.Guid == sceneid)) return MissionScenes.Find(s => s.Guid == sceneid);
        return null;
    }
    internal MissionScene GetScene(string guid)
    {
        if(string.IsNullOrEmpty(guid)) return null;
        Debug.Log("查找场景" +  guid);
        Guid id = Guid.Parse(guid);
        return GetScene(id);
    }
}
/// <summary>
/// 任务场景
/// </summary>
public class MissionScene
{
    public Guid Guid { get; set; }
    public int Id { get; set; }
    public string Name { get; set; }
    public string File { get; set; }
}
#endregion