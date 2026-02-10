using System.IO;
using UnityEngine;

namespace QFramework.SpaceWar
{
    public static class GamePathConfig
    {
        /// <summary>
        /// 获取背包二进制存档的绝对路径（已从 .json 改为 .dat）
        /// </summary>
        public static string InventorySavePath
        {
            get
            {
                string path;
                // 定义文件名常量，方便后续统一修改
                const string fileName = "inventory.dat";

                if (Application.isEditor)
                {
                    // 你指定的自定义路径，注意后缀也改为了 .dat
                    path = Path.Combine(@"D:\Python\PythonServer\UnityClient\HttpClient\Apks", fileName);
                }
                else
                {
                    // 移动端或打包后的默认路径
                    path = Path.Combine(Application.persistentDataPath, fileName);
                }

                // 自动创建文件夹，防止 FileStream 报错
                EnsureDirectory(path);
                return path;
            }
        }

        private static void EnsureDirectory(string filePath)
        {
            string directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }
    }
}