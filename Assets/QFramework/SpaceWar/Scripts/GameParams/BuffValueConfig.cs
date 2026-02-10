using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace  QFramework.SpaceWar 
{

    public class BuffValueConfig
    {
        // 普通 Buff 增量
        public int CommonAtk;
        public float CommonFireRate; // 25% 存为 0.25f
        public float CommonCritRate;
        public float CommonCritDmg;

        // 史诗 Buff 增量
        public float EpicAtkMult;   // 攻击力 * 2 存为 2.0f
        public float EpicCritRate;
        public float EpicCritDmg;
    }
}
