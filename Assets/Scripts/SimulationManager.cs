using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using QFramework;
using RenderHeads.Media.AVProVideo;
using System;
using System.Threading.Tasks;
using System.Threading;
using System.IO;
using KH_Panorama;
public class SimulationManager : MonoSingleton<SimulationManager>
{
    public MediaPlayer mediaPlayergetthumbnail;     //用于获取视频缩略图的MediaPlayer
    private Material mt;                            //用于获取视频缩略图
    private RenderTexture thumbnailrt;              //用于获取视频缩略图  
    private bool getvideothumbnailerror = false;

    public Texture2D crossArrow;
    public Texture2D[] cornerArrows;

    public MissionProgram MissionProgram;

    //临时先放在这里，在做场景分类后，可以放到别的位置
    public PanoramaViewController PanoramaViewController;

    private void Start()
    {
        mediaPlayergetthumbnail.Events.AddListener(GetThumbnailEvet);
        EnumEventSystem.Global.Register(UIEventID.CreateProgram, OnCreateProgram);
        EnumEventSystem.Global.Register(UIEventID.CreateScene, OnCreateScene);
        EnumEventSystem.Global.Register(UIEventID.RemoveScene, OnRemoveScene);
    }
    public MissionScene GetScene(Guid sceneid)
    {
        return MissionProgram.GetScene(sceneid);
    }
    private void OnRemoveScene(int id, object[] pars)
    {
        int sceneid = Convert.ToInt32(pars[1]);
        string _guid = Convert.ToString(pars[0]);
        Guid guid = new Guid(_guid);
        MissionProgram.RemoveScene(guid);
    }

    private void OnCreateScene(int id, object[] pars)
    {
        MissionScene scene = new MissionScene()
        {
            Guid = new Guid(Convert.ToString(pars[0])),
            Name = Convert.ToString(pars[1]),
            File = Convert.ToString(pars[2]),
        };

        MissionProgram.AddScene(scene);
    }

    private void OnCreateProgram(int id, object[] pars)
    {
        MissionProgram = new MissionProgram()
        {
            Name = Convert.ToString(pars[0]),
            Directory = Convert.ToString(pars[1]),
            CreatDate = DateTime.Now
        };
    }

    private void GetThumbnailEvet(MediaPlayer mp, MediaPlayerEvent.EventType et, ErrorCode arg2)
    {
        if (arg2 == ErrorCode.DecodeFailed || arg2 == ErrorCode.LoadFailed)
        {
            getvideothumbnailerror = true;
        }
        switch (et)
        {
            case MediaPlayerEvent.EventType.FinishedSeeking:
                Debug.Log("搜索完成时触发");

                //本地创建缩略图
                //GetComponent<ApplyToMesh>().DefaultTexture = GetVideoRenderTexture(mp);
                thumbnailrt = GetVideoRenderTexture(mp);
                break;
        }
    }
    private RenderTexture GetVideoRenderTexture(MediaPlayer mp)
    {
        if (mt == null)
        {
            mt = new Material(Shader.Find("AVProVideo/Internal/Resolve"));
            mt.color = Color.white;//颜色设置
            mt.DisableKeyword("USE_HSBC");//禁用USE_HSBC关键字
        }
        VideoRender.SetupMaterialForMedia(mt, mp, -1); //设置材质贴图等

        VideoRender.ResolveFlags resolveFlags = (VideoRender.ResolveFlags.ColorspaceSRGB | VideoRender.ResolveFlags.Mipmaps | VideoRender.ResolveFlags.PackedAlpha | VideoRender.ResolveFlags.StereoLeft);//播放器标志

        return VideoRender.ResolveVideoToRenderTexture(mt, null, mp.TextureProducer, resolveFlags);//将视频解析为RenderTexture
    }
    public async Task<RenderTexture> GetVideoThumbnail(string url)
    {
        getvideothumbnailerror = false;
        thumbnailrt = null;
        mediaPlayergetthumbnail.OpenMedia(MediaPathType.AbsolutePathOrURL, url, false);
        mediaPlayergetthumbnail.Control.Seek(5);// 执行Seek操作
        Debug.Log(10);
        while (!getvideothumbnailerror && thumbnailrt == null)
        {
            await Task.Delay(10);
            Debug.Log(1);
        }
        Debug.Log(getvideothumbnailerror);
        if (getvideothumbnailerror) return null;
        Debug.Log(111111111111);
        return thumbnailrt;
    }
    /// <summary>
    /// 将RenderTexture转换为Texture2D
    /// </summary>
    public static Texture2D ConvertRenderTextureToTexture2D(RenderTexture renderTexture, TextureFormat format = TextureFormat.RGBA32)
    {
        // 保存当前激活的RenderTexture
        RenderTexture currentActiveRT = RenderTexture.active;

        // 设置目标RenderTexture为激活状态
        RenderTexture.active = renderTexture;

        // 创建Texture2D并读取像素
        Texture2D texture2D = new Texture2D(renderTexture.width, renderTexture.height, format, false);
        texture2D.ReadPixels(new Rect(0, 0, renderTexture.width, renderTexture.height), 0, 0);
        texture2D.Apply();

        // 恢复之前激活的RenderTexture
        RenderTexture.active = currentActiveRT;
        Debug.Log("返回T" + texture2D);

        return texture2D;
    }

    public Texture2D GetTextureByPath(string path)
    {
        if (string.IsNullOrEmpty(path)) return null;
        using (FileStream fs = new FileStream(path, FileMode.Open))
        {
            byte[] buffer = new byte[fs.Length];
            fs.Read(buffer, 0, buffer.Length);
            Texture2D tex = new Texture2D(10, 10, TextureFormat.ARGB32, false);
            tex.LoadImage(buffer);
            return tex;
        }
    }

}
