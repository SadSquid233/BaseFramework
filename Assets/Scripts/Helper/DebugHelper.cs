using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using PredefineEnums;
using Tool;
using UnityEngine;

public static class DebugHelper
{
    /// <summary>
    /// 打印并持久化日志信息
    /// </summary>
    public static void LogSave(string msg, LogMode mode = LogMode.Normal)
    {
#if UNITY_EDITOR
        if (mode == LogMode.Normal)
        {
            Debug.Log(msg);
        }
        else if (mode == LogMode.Warning)
        {
            Debug.LogWarning(msg);
        }
        else if (mode == LogMode.Error)
        {
            Debug.LogError(msg);
        }
#endif
        string targetPath = Path.Combine(Application.persistentDataPath, "Log.txt");
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        string content = $"[{timestamp}][LogMode.{mode}]:\n{msg}";
        File.AppendAllText(targetPath, content);
    }
}