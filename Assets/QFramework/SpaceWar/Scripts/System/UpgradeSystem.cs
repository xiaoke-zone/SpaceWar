using UnityEngine;
using QFramework;

namespace QFramework.SpaceWar
{
    public interface IUpgradeSystem : ISystem
    {
        // 供 EnemyController 调用：尝试触发小怪死亡带来的升级
        void TryTriggerSmallEnemyUpgrade();
        // 供 EnemyController 调用：强制触发精英怪带来的升级
        void TriggerEliteUpgrade();

        void OnUpdate();
    }
    public class UpgradeSystem : AbstractSystem, IUpgradeSystem
    {
        private bool mPendingSmallUpgrade = false; // 是否处于“等待小怪死亡触发升级”的状态
        private int mLastTriggerIndex = -1;       // 记录本分钟内已触发的次数(0-4)

        protected override void OnInit() { }

        // 在 GameManager 的 Update 中调用此系统的 OnUpdate
        public void OnUpdate()
        {
            float currentTime = Time.timeSinceLevelLoad;
            float secondsInMinute = currentTime % 60f; // 当前这一分钟跑了多少秒

            // 计算当前处于哪个 10 秒区间 (5s -> index 0, 15s -> index 1...)
            // 逻辑：(seconds - 5) / 10
            int timeIndex = Mathf.FloorToInt((secondsInMinute - 5f) / 10f);

            // 触发条件：
            // 1. timeIndex 在 0-4 之间（即 5s, 15s, 25s, 35s, 45s）
            // 2. 这个 index 还没被触发过
            // 3. 当前不处于等待状态（防止重复触发）
            if (timeIndex >= 0 && timeIndex < 5 && mLastTriggerIndex != timeIndex)
            {
                mPendingSmallUpgrade = true;
                mLastTriggerIndex = timeIndex;
                Debug.Log($"<color=cyan>时间达到 {secondsInMinute}s：下次击杀小怪将触发升级</color>");
            }

            // 每分钟重置计数器
            if (secondsInMinute < 1f && mLastTriggerIndex != -1)
            {
                mLastTriggerIndex = -1;
            }
        }

        public void TryTriggerSmallEnemyUpgrade()
        {
            if (mPendingSmallUpgrade)
            {
                mPendingSmallUpgrade = false;
                // 发送普通升级事件
                this.SendEvent(new OnLevelUpEvent { IsEpic = false });
            }
        }

        public void TriggerEliteUpgrade()
        {
            // 精英怪直接触发，不需要等待信号，且必定含有史诗选项
            this.SendEvent(new OnLevelUpEvent { IsEpic = true });
        }
    }
}