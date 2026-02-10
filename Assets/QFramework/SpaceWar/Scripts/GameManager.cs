using UnityEngine;
using QFramework;

namespace QFramework.SpaceWar
{
    public class GameManager : MonoBehaviour, IController
    {
        private IEnemySpawnSystem mSpawnSystem;

        private IUpgradeSystem mUpgradeSystem;

        void Start()
        {
            mSpawnSystem = this.GetSystem<IEnemySpawnSystem>();

            mUpgradeSystem = this.GetSystem<IUpgradeSystem>();

            // 游戏一开始就启动生成逻辑
            this.SendCommand<StartGameCommand>();

          
        }

        void Update()
        {
            // 驱动 System 的每帧运行
            mSpawnSystem.OnUpdate();

            // 驱动升级系统的监控逻辑
            mUpgradeSystem.OnUpdate();
        }

        public IArchitecture GetArchitecture() => SpaceWarApp.Interface;
    }
}