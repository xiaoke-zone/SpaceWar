using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using QFramework;

namespace QFramework.SpaceWar 
{
    

    // 回收子弹的命令
    public class RecycleBulletCommand : AbstractCommand
    {
        private GameObject mBulletObj;
        public RecycleBulletCommand(GameObject bullet) => mBulletObj = bullet;

        //protected override void OnExecute()
        //{
        //    // 简单处理：直接销毁（进阶：使用 SimpleObjectPool 放入池子）
        //    Object.Destroy(mBulletObj);
        //}

        protected override void OnExecute()
        {
            // 回收到池子，不再销毁
            this.GetSystem<IPoolSystem>().Recycle("BulletPrefab", mBulletObj);
        }
    }
}
