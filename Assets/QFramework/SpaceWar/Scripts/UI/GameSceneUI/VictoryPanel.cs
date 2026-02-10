using UnityEngine;
using UnityEngine.UI;
using QFramework;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

namespace QFramework.SpaceWar
{
    public class VictoryPanel : MonoBehaviour, IController
    {
        [Header("UI 文本与基础组件")]
        public TMP_Text TitleText;
        public TMP_Text LevelInfoText;
        public Button BackToMenuButton;

        [Header("奖励展示区域")]
        public GameObject RewardItemPrefab;
        public Transform RewardContainer;

        void Awake()
        {
            gameObject.SetActive(false);

            this.RegisterEvent<OnLevelPassedEvent>(e => Show())
                .UnRegisterWhenGameObjectDestroyed(gameObject);

            BackToMenuButton.onClick.AddListener(() =>
            {
                SceneManager.LoadScene("StartScene");
            });
        }

        private void Show()
        {
            gameObject.SetActive(true);
            TitleText.text = "战斗胜利";

            var levelSystem = this.GetSystem<IDifficultySystem>();
            int currentLevel = levelSystem.GetCurrentLevel();
            LevelInfoText.text = $"LEVEL {currentLevel} 已清空";

            GenerateRandomLoot(currentLevel);
        }

        private void GenerateRandomLoot(int level)
        {
            var inventory = this.GetSystem<IInventorySystem>();

            // 1. 清空旧 UI 列表
            foreach (Transform child in RewardContainer) Destroy(child.gameObject);

            // 2. 构建当前关卡的随机奖励池
            // 这里将 LootReward 的定义与 Command 关联起来
            List<LootReward> rewardPool = new List<LootReward>
            {
                new LootReward { Name = "生命", Description = $"血量上限 +{level}",
                    OnApply = () => this.SendCommand(new UpgradeMaxHPCommand(level)) },
                new LootReward { Name = "攻击", Description = $"攻击力 +{level}",
                    OnApply = () => this.SendCommand(new UpgradeAtkCommand(level)) },
                new LootReward { Name = "暴击", Description = $"暴击率 +{level}%",
                    OnApply = () => this.SendCommand(new UpgradeCritRateCommand(level * 0.01f)) },
                new LootReward { Name = "爆伤", Description = $"暴击伤害 +{level * 2}%",
                    OnApply = () => this.SendCommand(new UpgradeCritDmgCommand(level * 0.02f)) },
                new LootReward { Name = "射速", Description = $"射击间隔 -{level * 0.02f}s",
                    OnApply = () => this.SendCommand(new UpgradeFireRateCommand(level * 0.02f)) }
            };

            // 3. 随机抽取 2 个并同步处理 UI、背包与生效逻辑
            for (int i = 0; i < 2; i++)
            {
                // 从池中随机取出一个
                int index = Random.Range(0, rewardPool.Count);
                LootReward reward = rewardPool[index];
                rewardPool.RemoveAt(index); // 移除防止重复抽取

                // A. 实例化 UI 展示
                var itemObj = Instantiate(RewardItemPrefab, RewardContainer);
                var slot = itemObj.GetComponent<RewardItemSlot>();
                // 显示名称和等级（如：生命强化 Lv.1）
                slot.NameText.text = $"{reward.Name} Lv.{level}";

                // B. 存入基于 JSON 的背包系统
                inventory.AddReward(reward.Name, level, reward.Description);

                // C. 执行即时属性加成 Command（并保存到 PlayerPrefs）
                reward.OnApply?.Invoke();

                // 绑定点击调试
                slot.ClickBtn.onClick.AddListener(() => {
                    Debug.Log($"[已发放] {reward.Name} 等级:{level} - {reward.Description}");
                });
            }

            // 4. 最终存档 (InventorySystem 内部通常已经调用了 Save)
            Debug.Log("<color=green>奖励已自动同步至 JSON 背包与属性存档</color>");
        }

        public IArchitecture GetArchitecture() => SpaceWarApp.Interface;
    }
}