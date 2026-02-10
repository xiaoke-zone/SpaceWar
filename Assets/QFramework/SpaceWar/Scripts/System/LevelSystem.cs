using UnityEngine;
using System.Collections.Generic;

namespace QFramework.SpaceWar
{
    public interface ILevelSystem : ISystem
    {
        BindableProperty<int> CurrentLevelIndex { get; }
        BindableProperty<int> UnlockedLevelCount { get; } // 已解锁的最大关卡数
        void EnterLevel(int levelIndex);

        int MaxLevelCount { get; }
    }

    public class LevelSystem : AbstractSystem, ILevelSystem
    {

        // 统一在这里定义总关卡数
        public int MaxLevelCount => 7;

        public BindableProperty<int> CurrentLevelIndex { get; } = new BindableProperty<int>(1);
        public BindableProperty<int> UnlockedLevelCount { get; } = new BindableProperty<int>(1);

        protected override void OnInit()
        {
            // 这里可以读取保存的进度
            UnlockedLevelCount.Value = PlayerPrefs.GetInt("UnlockedLevel", 1);
        }

        public void EnterLevel(int levelIndex)
        {
            CurrentLevelIndex.Value = levelIndex;
            // 使用 Unity 原生场景管理或你自己的加载逻辑
            UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
        }
    }
}