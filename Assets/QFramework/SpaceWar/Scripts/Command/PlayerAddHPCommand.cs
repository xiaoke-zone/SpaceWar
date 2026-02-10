using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using QFramework;
using System.Threading.Tasks;

namespace QFramework.SpaceWar 
{
    public class PlayerAddHPCommand : AbstractCommand
    {
        private readonly int mAmount;
        public PlayerAddHPCommand(int amount) => mAmount = amount;

        protected override void OnExecute()
        {
            // 获取模型并修改血量
            var model = this.GetModel<GameModel>();
            model.CurrentHP.Value += mAmount;
        }
    }
}
