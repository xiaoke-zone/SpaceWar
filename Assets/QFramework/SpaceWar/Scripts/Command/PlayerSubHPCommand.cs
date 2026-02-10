using QFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QFramework.SpaceWar
{
    public class PlayerSubHPCommand : AbstractCommand
    {
        private readonly int mDamage;

        public PlayerSubHPCommand(int damage)
        {
            mDamage = damage;
        }

        protected override void OnExecute()
        {
            var model = this.GetModel<GameModel>();

            // 扣除血量
            model.CurrentHP.Value -= mDamage;

            // 死亡判定
            if (model.CurrentHP.Value <= 0)
            {
                model.CurrentHP.Value = 0; // 修正负数

                // 1. 发送游戏结束事件 (Event)
                this.SendEvent<OnGameOverEvent>();

                // 2. 也可以直接在这里调用游戏结束命令 (Command)
                // this.SendCommand<GameOverCommand>();

                UnityEngine.Debug.Log("<color=red>玩家已阵亡，触发游戏结束流程</color>");
            }
        }
    }
}
