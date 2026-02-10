using UnityEngine;
using UnityEditor;
using System.IO;
using System.Data;
using ExcelDataReader;
using System.Runtime.Serialization.Formatters.Binary;

namespace QFramework.SpaceWar
{
    public class ExcelToBinaryEditor : Editor
    {
        [MenuItem("Tools/Export Level Config")]
        public static void ExportLevelConfig()
        {
            // --- 1. 路径准备 (使用 Path.Combine 更安全) ---
            string configDir = Path.Combine(Application.dataPath, "Configs");
            string excelPath = Path.Combine(configDir, "LevelConfig.xlsx");

            string outDir = Path.Combine(Application.dataPath, "Resources/Configs");
            string outPath = Path.Combine(outDir, "LevelConfig.dat");

            // --- 2. 检查并创建输入目录 (如果没有 Configs 文件夹就建一个) ---
            if (!Directory.Exists(configDir))
            {
                Directory.CreateDirectory(configDir);
                Debug.LogWarning($"[ExcelExporter] 没找到配置文件夹，已自动创建: {configDir}。请将 Excel 放入此处后再试。");
                return;
            }

            if (!File.Exists(excelPath))
            {
                Debug.LogError($"[ExcelExporter] 找不到 Excel 文件: {excelPath}");
                return;
            }

            // --- 3. 读取 Excel 数据 ---
            LevelConfigTable table = new LevelConfigTable();

            try
            {
                // 使用 FileAccess.Read 和 FileShare.ReadWrite 允许你在 Excel 打开时也能导出
                using (var stream = File.Open(excelPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    using (var reader = ExcelReaderFactory.CreateReader(stream))
                    {
                        var result = reader.AsDataSet();
                        if (result.Tables.Count == 0)
                        {
                            Debug.LogError("Excel 中没有任何工作表！");
                            return;
                        }

                        DataTable sheet = result.Tables[0];

                        // 从第1行开始读 (跳过表头)
                        for (int i = 1; i < sheet.Rows.Count; i++)
                        {
                            // 过滤掉空行 (防止读取到 Excel 下方的空白行)
                            if (string.IsNullOrEmpty(sheet.Rows[i][0]?.ToString())) continue;

                            LevelConfig cfg = new LevelConfig
                            {
                                Id = int.Parse(sheet.Rows[i][0].ToString()),
                                TotalMinutes = int.Parse(sheet.Rows[i][1].ToString()),
                                DifficultyMult = float.Parse(sheet.Rows[i][2].ToString())
                            };

                            table.Configs.Add(cfg);
                        }
                    }
                }

                // --- 4. 序列化并导出 ---
                // 检查并创建输出 Resources 目录
                if (!Directory.Exists(outDir))
                {
                    Directory.CreateDirectory(outDir);
                }

                BinaryFormatter bf = new BinaryFormatter();
                using (FileStream fs = File.Create(outPath))
                {
                    bf.Serialize(fs, table);
                }

                // 刷新资源列表，让 Unity 感知到新产生的 .dat 文件
                AssetDatabase.Refresh();
                Debug.Log($"<color=green>【导出成功】</color> 关卡配置已保存至: {outPath}");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"导出过程中发生异常: {ex.Message}");
            }
        }
    }
}