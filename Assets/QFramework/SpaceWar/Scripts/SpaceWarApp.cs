using QFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QFramework.SpaceWar
{
    // 1. 定义架构类
    public class SpaceWarApp : Architecture<SpaceWarApp>
    {
        protected override void Init()
        {
            // 在这里注册 Model 和 System（稍后补充）
            this.RegisterModel(new GameModel());

            this.RegisterSystem<IPoolSystem>(new PoolSystem()); // 注册池子系统

            this.RegisterSystem<IEnemySpawnSystem>(new EnemySpawnSystem());

            // 必须注册这个系统，否则其他地方 GetSystem 会报空指针
            this.RegisterSystem<IDifficultySystem>(new DifficultySystem());

            this.RegisterSystem<IUpgradeSystem>(new UpgradeSystem());

            this.RegisterSystem<ILevelSystem>(new LevelSystem());

            this.RegisterSystem<IInventorySystem>(new InventorySystem());   

            this.RegisterSystem<IAudioSystem>(new AudioSystem());
        }
    }
}
