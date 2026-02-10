using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QFramework.SpaceWar 
{
    public class DifficultyStage
    {
        public float StartTime;      // 阶段开始时间（秒）
        public float EndTime;        // 阶段结束时间（秒）
        public int MinHP;            // 阶段开始时的怪物血量
        public int MaxHP;            // 阶段结束时的怪物血量
        public int SmallEnemyCount;  // 期望的小怪同时在场数量
        public int EliteEnemyCount;  // 期望的精英怪在场数量
        public bool HasBoss;         // 是否在该阶段生成 Boss
    }
}
