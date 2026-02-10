using UnityEngine;
using QFramework;

namespace QFramework.SpaceWar
{
    public class Bullet : MonoBehaviour, IController
    {
        public float Speed = 10f;
        private int mDamage;

        // 初始化子弹属性
        public void SetData(int damage)
        {
            mDamage = damage;
        }

        void Update()
        {
            // 向上飞行
            transform.Translate(Vector3.up * Speed * Time.deltaTime);

            // 飞出屏幕回收（假设高度为6）
            if (transform.position.y > 6*3f)
            {
                Recycle();
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            // 如果撞击到怪物（假设怪物标签是 Enemy）
            if (collision.CompareTag("Enemy"))
            {
                // 这里可以发送扣血消息给怪物，暂留接口
                // collision.GetComponent<IEnemy>().TakeDamage(mDamage);

                Recycle();

                
            }
        }

       

        public void Recycle()
        {
            this.SendCommand(new RecycleBulletCommand(this.gameObject));
        }

        public IArchitecture GetArchitecture() => SpaceWarApp.Interface;
    }
}