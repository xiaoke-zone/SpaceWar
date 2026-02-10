using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QFramework;
using UnityEngine;

namespace QFramework.SpaceWar 
{
    public class StartGameCommand : AbstractCommand
    {
        protected override void OnExecute()
        {
           

            var model = this.GetModel<GameModel>();

            // 1. 核心属性同步：将装备加成后的 Final 属性快照给局内 Current 属性
            // 这样战斗逻辑（如子弹发射、敌人撞击）直接读取 Current 即可
            model.CurrentHP.Value = model.FinalHP.Value;       // 满血进场
            model.CurrentAtk.Value = model.FinalAtk.Value;      // 基础攻击力同步
            model.CurrentFireRate.Value = model.FinalFireRate.Value; // 射击间隔同步
            model.CurrentCritRate.Value = model.FinalCritRate.Value; // 暴击率同步
            model.CurrentCritDmg.Value = model.FinalCritDmg.Value;  // 暴击伤害同步

            // 2. 游戏状态重置
            model.Score.Value = 0;          // 分数归零
            model.BulletCount.Value = 1;    // 局内初始子弹数量（也可以根据装备调整）

            // 3. 启动系统逻辑
            this.GetSystem<IEnemySpawnSystem>().StartSpawn();

            Debug.Log($"[GameStart] 初始化完成: 血量={model.CurrentHP.Value}, 射击间隔={model.CurrentFireRate.Value}s");
        }
    }
}
