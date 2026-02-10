using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QFramework;

namespace  QFramework.SpaceWar 
{
    public class EnterLevelCommand : AbstractCommand
    {
        private int mLevelIndex;
        public EnterLevelCommand(int index) => mLevelIndex = index;

        protected override void OnExecute()
        {
            // 1. 设置难度系统的关卡号
            this.GetSystem<IDifficultySystem>().SetLevel(mLevelIndex);

            // 2. 加载场景
            UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
        }
    }
}
