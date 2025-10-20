using System;
using System.IO;

namespace DAS.Library.Helpers;

public static class PathHelper
{
    private static string _localFolder = string.Empty;

    private static string LocalFolder
    {
        get
        {
            if (!string.IsNullOrEmpty(_localFolder))
            {
                return _localFolder;
            }

            // 设置项目文件夹目录 
            _localFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
                , nameof(DAS));

            //若项目目录不存在，初始化项目目录
            if (!Directory.Exists(_localFolder))
            {
                Directory.CreateDirectory(_localFolder);
            }

            return _localFolder;
        }
    }

    public static string GetLocalFilePath(string fileName)
    {
        return Path.Combine(LocalFolder, fileName);
    }
}