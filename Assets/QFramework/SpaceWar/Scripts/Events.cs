using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using QFramework;
using System.Threading.Tasks;

namespace  QFramework.SpaceWar 
{
    // 定义游戏结束事件
    public struct OnGameOverEvent { }

    // 关卡通过（胜利）事件 —— 补充这行
    public struct OnLevelPassedEvent { }


    // 定义升级事件
    public struct OnLevelUpEvent
    {
        public bool IsEpic; // 是否包含史诗 Buff 选项
    }


    public struct BackToStartMenuEvent { } // UI 返回主菜单

    public struct OnInventoryChangedEvent { } // 背包数据变化（用于刷新UI）
     
    public struct OpenLevelSelectEvent { }    // 进入关卡选择界面请求

    public struct OpenBagEvent { } // 打开背包事件

}
