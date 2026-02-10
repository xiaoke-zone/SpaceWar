
using QFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace QFramework.SpaceWar 
{
    //public class LevelPassedCommand : AbstractCommand
    //{
    //    protected override void OnExecute()
    //    {
    //        int currentLevel = this.GetSystem<IDifficultySystem>().GetCurrentLevel(); // 假设你存了当前关卡
    //        int nextLevel = currentLevel + 1;

    //        // 获取当前已解锁最高关卡
    //        int unlocked = PlayerPrefs.GetInt("UnlockedLevel", 1);

    //        // 如果通关的是当前最高关，则解锁下一关
    //        if (nextLevel > unlocked)
    //        {
    //            PlayerPrefs.SetInt("UnlockedLevel", nextLevel);
    //            PlayerPrefs.Save();
    //        }

    //        // 然后可以弹窗：恭喜通关，返回主菜单
    //        UnityEngine.SceneManagement.SceneManager.LoadScene("StartScene");
    //    }


    //}

    //public class LevelPassedCommand : AbstractCommand
    //{
    //    protected override void OnExecute()
    //    {
    //        var difficultySystem = this.GetSystem<IDifficultySystem>();
    //        var levelSystem = this.GetSystem<ILevelSystem>(); // 获取 LevelSystem

    //        int currentLevel = difficultySystem.GetCurrentLevel();
    //        int nextLevel = currentLevel + 1;

    //        int unlocked = PlayerPrefs.GetInt("UnlockedLevel", 1);

    //        // 使用 levelSystem.MaxLevelCount 替代固定的 5
    //        if (nextLevel > unlocked && currentLevel < levelSystem.MaxLevelCount)
    //        {
    //            PlayerPrefs.SetInt("UnlockedLevel", nextLevel);
    //            PlayerPrefs.Save();
    //        }

    //        UnityEngine.SceneManagement.SceneManager.LoadScene("StartScene");
    //    }
    //}

    public class LevelPassedCommand : AbstractCommand
    {
        protected override void OnExecute()
        {
            var difficultySystem = this.GetSystem<IDifficultySystem>(); 
            var levelSystem = this.GetSystem<ILevelSystem>(); // 获取 LevelSystem


            int currentLevel = difficultySystem.GetCurrentLevel();
            int nextLevel = currentLevel + 1;

            // 1. 处理进度保存逻辑 (保持不变)
            int unlocked = PlayerPrefs.GetInt("UnlockedLevel", 1);
            if (currentLevel + 1 > unlocked)
            {
                PlayerPrefs.SetInt("UnlockedLevel", currentLevel + 1);
                PlayerPrefs.Save();
            }

            // 2. 发送通关事件，不再直接切场景
            // VictoryPanel 会监听到这个事件并自己 Show 出来
            this.SendEvent<OnLevelPassedEvent>();

            // 3. 停止战斗逻辑
            this.GetSystem<IEnemySpawnSystem>().StopSpawn();
        }
    }
}
