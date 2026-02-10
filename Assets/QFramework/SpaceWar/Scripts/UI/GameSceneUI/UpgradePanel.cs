using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using QFramework;

namespace QFramework.SpaceWar
{
    public class UpgradePanel : MonoBehaviour, IController
    {
        [Header("UI Components")]
        public GameObject LayoutRoot;      // 挂载 CanvasGroup 或 Panel
        public Button[] OptionButtons;     // 拖入 3 个 Button
        public TMP_Text[] NameTexts;       // 拖入按钮下的标题
        public TMP_Text[] DescTexts;       // 拖入按钮下的文字

        private List<BuffData> mCurrentOptions = new List<BuffData>();

        void Awake()
        {
            LayoutRoot.SetActive(false);
            // 注册升级事件
            this.RegisterEvent<OnLevelUpEvent>(e => Show(e.IsEpic))
                .UnRegisterWhenGameObjectDestroyed(gameObject);
        }

        private void Show(bool isEpic)
        {
            Time.timeScale = 0f;
            LayoutRoot.SetActive(true);
            GenerateOptions(isEpic);
            RefreshUI();
        }

        private void GenerateOptions(bool isEpic)
        {
            mCurrentOptions.Clear();
            var diffSystem = this.GetSystem<IDifficultySystem>();
            var model = this.GetModel<GameModel>();

            // 过滤：射速达到 0.1s 或 暴击达到 100% 后不再出现
            List<BuffType> availableTypes = new List<BuffType> { BuffType.AtkUp, BuffType.CritDmgUp };
            if (model.CurrentFireRate.Value > 0.1f) availableTypes.Add(BuffType.FireRateUp);
            if (model.CurrentCritRate.Value < 1.0f) availableTypes.Add(BuffType.CritRateUp);

            for (int i = 0; i < 3; i++)
            {
                // 精英怪触发或史诗升级的第一个槽位强制给史诗
                bool isRare = (isEpic && i == 0);
                BuffType randomType = availableTypes[Random.Range(0, availableTypes.Count)];
                mCurrentOptions.Add(CreateBuffData(randomType, isRare ? BuffRarity.Rare : BuffRarity.Common));
            }
        }

        private BuffData CreateBuffData(BuffType type, BuffRarity rarity)
        {
            var config = this.GetSystem<IDifficultySystem>().GetCurrentBuffConfig();
            BuffData data = new BuffData { Type = type, Rarity = rarity };

            switch (type)
            {
                case BuffType.AtkUp:
                    data.Name = rarity == BuffRarity.Rare ? "史诗攻击" : "攻击提升";
                    data.Description = rarity == BuffRarity.Rare ? $"攻击力 x{config.EpicAtkMult}" : $"攻击力 +{config.CommonAtk}";
                    break;
                case BuffType.FireRateUp:
                    data.Name = rarity == BuffRarity.Rare ? "狂暴射击" : "射速提升";
                    data.Description = rarity == BuffRarity.Rare ? "射速提升 50%" : $"射速提升 {config.CommonFireRate * 100}%";
                    break;
                case BuffType.CritRateUp:
                    data.Name = rarity == BuffRarity.Rare ? "精准打击" : "暴击提升";
                    data.Description = $"暴击率 +{(rarity == BuffRarity.Rare ? config.EpicCritRate : config.CommonCritRate) * 100}%";
                    break;
                case BuffType.CritDmgUp:
                    data.Name = rarity == BuffRarity.Rare ? "毁灭暴击" : "爆伤提升";
                    data.Description = $"暴击伤害 +{(rarity == BuffRarity.Rare ? config.EpicCritDmg : config.CommonCritDmg) * 100}%";
                    break;
            }
            return data;
        }

        private void RefreshUI()
        {
            for (int i = 0; i < OptionButtons.Length; i++)
            {
                var data = mCurrentOptions[i];
                NameTexts[i].text = data.Name;
                DescTexts[i].text = data.Description;

                // 重点：直接修改 Button 的颜色
                // 史诗级(Rare)用紫色，普通用白色或淡青色
                Color targetColor = data.Rarity == BuffRarity.Rare ? new Color(0.7f, 0.3f, 1f) : Color.white;
                OptionButtons[i].image.color = targetColor;

                OptionButtons[i].onClick.RemoveAllListeners();
                OptionButtons[i].onClick.AddListener(() => OnSelect(data));
            }
        }

        private void OnSelect(BuffData data)
        {
            var model = this.GetModel<GameModel>();
            var config = this.GetSystem<IDifficultySystem>().GetCurrentBuffConfig();

            // 数值应用
            switch (data.Type)
            {
                case BuffType.AtkUp:
                    if (data.Rarity == BuffRarity.Rare) model.CurrentAtk.Value = Mathf.RoundToInt(model.CurrentAtk.Value * config.EpicAtkMult);
                    else model.CurrentAtk.Value += config.CommonAtk;
                    break;
                //case BuffType.FireRateUp:
                //    float factor = data.Rarity == BuffRarity.Rare ? 1.5f : (1 + config.CommonFireRate);
                //    model.FireInterval.Value = Mathf.Max(0.1f, model.FireInterval.Value / factor);
                //    break;

                // 在 UpgradePanel.cs 的 OnSelect 方法中
                case BuffType.FireRateUp:
                    float factor = data.Rarity == BuffRarity.Rare ? 1.5f : (1 + config.CommonFireRate);

                    // 计算新间隔
                    float nextInterval = model.CurrentFireRate.Value / factor;

                    // 联动点：设定物理上限（比如 0.05s 已经是每秒 20 发，非常快了）
                    model.CurrentFireRate.Value = Mathf.Max(0.05f, nextInterval);
                    break;
                case BuffType.CritRateUp:
                    float add = data.Rarity == BuffRarity.Rare ? config.EpicCritRate : config.CommonCritRate;
                    model.CurrentCritRate.Value = Mathf.Min(1.0f, model.CurrentCritRate.Value + add);
                    break;
                case BuffType.CritDmgUp:
                    model.CurrentCritDmg.Value += (data.Rarity == BuffRarity.Rare ? config.EpicCritDmg : config.CommonCritDmg);
                    break;
            }

            Time.timeScale = 1.0f;
            LayoutRoot.SetActive(false);
        }

        public IArchitecture GetArchitecture() => SpaceWarApp.Interface;
    }
}