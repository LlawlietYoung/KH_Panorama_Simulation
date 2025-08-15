using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum FileType
{
    Unknow,
    Image,
    Video,
    Audio,
    Text,
    Word,
    Excel,
    PDF,
    PPT
}
public static class Utils
{
    public static FileType GetFileType(this string path)
    {
        if (path.EndsWith("png") || path.EndsWith("jpg") || path.EndsWith("jpeg")) return FileType.Image;
        if (path.EndsWith("mp4") || path.EndsWith("mkv")) return FileType.Video;
        if (path.EndsWith("mp3") || path.EndsWith("ogg") || path.EndsWith("wav")) return FileType.Audio;
        if (path.EndsWith("txt")) return FileType.Text;
        if (path.EndsWith("doc") || path.EndsWith("docx")) return FileType.Word;
        if (path.EndsWith("xls") || path.EndsWith("xlsx")) return FileType.Excel;
        if (path.EndsWith("pdf")) return FileType.PDF;
        if (path.EndsWith("ppt") || path.EndsWith("pptx")) return FileType.PPT;
        return FileType.Unknow;
    }
}
