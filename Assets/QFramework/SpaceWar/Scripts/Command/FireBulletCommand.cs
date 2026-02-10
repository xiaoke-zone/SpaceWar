using UnityEngine;
using QFramework;
using System.Collections.Generic;

namespace QFramework.SpaceWar
{
    // 申请子弹的命令
    public class FireBulletCommand : AbstractCommand
    {
        private Vector3 mPos;
        public FireBulletCommand(Vector3 pos) => mPos = pos;

        //protected override void OnExecute()
        //{
        //    var model = this.GetModel<GameModel>();

        //    // 逻辑：从池子生成子弹
        //    // 这里暂用简易生成，稍后可替换为真正的 PoolSystem
        //    var bulletPrefab = Resources.Load<GameObject>("BulletPrefab");
        //    var bulletObj = Object.Instantiate(bulletPrefab, mPos, Quaternion.identity);

        //    // 设置子弹伤害
        //    bulletObj.GetComponent<Bullet>().SetData(model.BulletDamage.Value);
        //}

        protected override void OnExecute()
        {
            var pool = this.GetSystem<IPoolSystem>();
            var model = this.GetModel<GameModel>();

            // 从池子拿子弹
            var bulletObj = pool.Allocate("BulletPrefab");
            bulletObj.transform.position = mPos;
            bulletObj.transform.rotation = Quaternion.identity;

            // 逻辑逻辑...
            this.GetSystem<IAudioSystem>().PlaySound("Shoot");

            //bulletObj.GetComponent<Bullet>().SetData(model.BulletDamage.Value);
            bulletObj.GetComponent<Bullet>().SetData(model.CurrentAtk.Value);
        }


    }

   
}