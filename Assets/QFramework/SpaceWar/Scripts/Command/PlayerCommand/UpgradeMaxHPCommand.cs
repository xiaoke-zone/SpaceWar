using UnityEngine;
using QFramework;

namespace QFramework.SpaceWar
{
    // 1. 生命强化：提升最大血量
    public class UpgradeMaxHPCommand : AbstractCommand
    {
        private readonly int mAddValue;
        public UpgradeMaxHPCommand(int val) => mAddValue = val;

        protected override void OnExecute()
        {
            var model = this.GetModel<GameModel>();
            model.CurrentHP.Value += mAddValue;
            // 补偿：提升上限时，通常把当前血量也补满
            model.CurrentHP.Value = model.CurrentHP.Value;

            // 存档
            PlayerPrefs.SetInt("Save_MaxHP", model.CurrentHP.Value);
            Debug.Log($"[存档] 最大血量提升至: {model.CurrentHP.Value}");
        }
    }


    public class UpgradeAtkCommand : AbstractCommand
    {
        private readonly int mAddValue;
        public UpgradeAtkCommand(int val) => mAddValue = val;

        protected override void OnExecute()
        {
            var model = this.GetModel<GameModel>();
            model.CurrentAtk.Value += mAddValue;
            // 补偿：提升上限时，通常把当前血量也补满
            model.CurrentAtk.Value = model.CurrentAtk.Value;

            // 存档
            PlayerPrefs.SetInt("Save_Atk", model.CurrentAtk.Value);
            Debug.Log($"[存档] 最大攻击提升至: {model.CurrentAtk.Value}");
        }
    }


    // 2. 精密准星：提升暴击率
    public class UpgradeCritRateCommand : AbstractCommand
    {
        private readonly float mAddRate;
        public UpgradeCritRateCommand(float rate) => mAddRate = rate;

        protected override void OnExecute()
        {
            var model = this.GetModel<GameModel>();
            model.CurrentCritRate.Value += mAddRate;

            // 存档
            PlayerPrefs.SetFloat("Save_CritRate", model.CurrentCritRate.Value);
            Debug.Log($"[存档] 暴击率提升至: {model.CurrentCritRate.Value * 100}%");
        }
    }

    // 3. 高能弹头：提升暴击伤害倍率
    public class UpgradeCritDmgCommand : AbstractCommand
    {
        private readonly float mAddDmg;
        public UpgradeCritDmgCommand(float dmg) => mAddDmg = dmg;

        protected override void OnExecute()
        {
            var model = this.GetModel<GameModel>();
            model.CurrentCritDmg.Value += mAddDmg;

            // 存档
            PlayerPrefs.SetFloat("Save_CritDmg", model.CurrentCritDmg.Value);
            Debug.Log($"[存档] 暴击伤害提升至: {model.CurrentCritDmg.Value * 100}%");
        }
    }

    // 4. 推进器改良：缩短射击间隔（提升射速）
    public class UpgradeFireRateCommand : AbstractCommand
    {
        private readonly float mReduceInterval;
        public UpgradeFireRateCommand(float reduce) => mReduceInterval = reduce;

        protected override void OnExecute()
        {
            var model = this.GetModel<GameModel>();
            // 射击间隔不能无限缩小，设定一个最小极限（例如 0.1s）
            float nextInterval = model.CurrentFireRate.Value - mReduceInterval;
            model.CurrentFireRate.Value = Mathf.Max(nextInterval, 0.1f);

            // 存档
            PlayerPrefs.SetFloat("Save_FireInterval", model.CurrentFireRate.Value);
            Debug.Log($"[存档] 射击间隔缩短至: {model.CurrentFireRate.Value}s");
        }
    }
}