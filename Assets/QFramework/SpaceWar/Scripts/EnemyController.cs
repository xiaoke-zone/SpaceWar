using UnityEngine;
using QFramework;

namespace QFramework.SpaceWar
{
    public class EnemyController : MonoBehaviour, IController
    {
        public int HP;
        public float Speed = 2f;
        public string MyPrefabName;
        public GameObject[] allEnemys;

        private int mScoreValue; // 动态分值
        private EnemyHPBar mHPBar; // 引用头顶血条脚本

        private void Awake()
        {
            mHPBar = GetComponentInChildren<EnemyHPBar>();
        }
        // 初始化：由生成器调用
        public void Init(int hp, int scoreValue)
        {
            HP = hp;
            mScoreValue = scoreValue;
            // 初始化时显示满血
            if (mHPBar) mHPBar.UpdateHP(HP);

        }

        public void InitEnemys()
        {
            if (allEnemys != null && allEnemys.Length > 0)
            {
                foreach (var enemy in allEnemys)
                {
                    enemy.SetActive(false);
                }

                // 2. 随机产生一个索引下标
                int randomIndex = Random.Range(0, allEnemys.Length);

                // 3. 显示随机选中的那一个
                allEnemys[randomIndex].SetActive(true);

                //Debug.Log("当前显示的敌人是：" + allEnemys[randomIndex].name);
            }
        }


        void Update()
        {
            // 3D 空间下沿着 Z 轴负方向或 Y 轴负方向移动，取决于你的相机摆放
            // 假设是垂直往下掉，使用 Vector3.down
            transform.Translate(Vector3.down * Speed * Time.deltaTime, Space.World);

            if (transform.position.y < -1f) Recycle();
        }

      

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Bullet"))
            {
                HandleBulletCollision(other);

               
            }

            // 情况 B: 撞到玩家
            if (other.CompareTag("Player"))
            {
                // 1. 让玩家扣血 (根据敌人类型扣不同血量)
                int damage = 0;
                if (MyPrefabName == "EnemySmall") damage = 10;
                else if (MyPrefabName == "EnemyElite") damage = 50;
                else if (MyPrefabName == "EnemyBoss") damage = 100;

                this.SendCommand(new PlayerSubHPCommand(damage));

                // 2. 敌人自己撞毁回收
                Recycle();
            }

        }

    

        private void HandleBulletCollision(Collider other)
        {
            var model = this.GetModel<GameModel>();

            // 1. 获取基础攻击力
            int damage = model.CurrentAtk.Value;
            Debug.Log("  damage = model.CurrentAtk.Value   伤害是  " + damage);

            // 2. 联动点：计算暴击
            // Random.value 返回 0.0 到 1.0 之间的随机数
            if (Random.value < model.CurrentCritRate.Value)
            {
                // 最终伤害 = 攻击力 * 暴击倍率
                damage = Mathf.RoundToInt(damage * model.CurrentCritDmg.Value);

                // 可选：触发暴击视觉反馈（如变大或变色）
                //Debug.Log("<color=red>CRITICAL HIT!</color>");
            }

            // 3. 扣血
            TakeDamage(damage);

            // 4. 回收子弹
            var bulletScript = other.GetComponent<Bullet>();
            if (bulletScript != null) bulletScript.Recycle();
        }


       

        public void TakeDamage(int damage)
        {
            HP -= damage;
            if (mHPBar) mHPBar.UpdateHP(HP);

            if (HP <= 0)
            {
                // 1. 加分
                this.SendCommand(new AddScoreCommand(mScoreValue));

                // 2. 联动升级系统
                var upgradeSystem = this.GetSystem<IUpgradeSystem>();

                if (gameObject.CompareTag("EnemySmall"))
                {
                    upgradeSystem.TryTriggerSmallEnemyUpgrade();
                }
                else if (gameObject.CompareTag("EnemyElite"))
                {
                    upgradeSystem.TriggerEliteUpgrade();
                }
                else if (gameObject.CompareTag("EnemyBoss"))
                {
                    // --- 新增优化逻辑：Boss 死亡，全场清空 ---

                    // 清理所有小怪
                    GameObject[] smallEnemies = GameObject.FindGameObjectsWithTag("EnemySmall");
                    foreach (var enemy in smallEnemies)
                    {
                        // 调用该敌人的 Recycle，确保通过对象池回收而不是 Destroy
                        enemy.GetComponent<EnemyController>().Recycle();
                    }

                    // 清理所有精英怪
                    GameObject[] eliteEnemies = GameObject.FindGameObjectsWithTag("EnemyElite");
                    foreach (var enemy in eliteEnemies)
                    {
                        enemy.GetComponent<EnemyController>().Recycle();
                    }

                    // 如果打死的是 Boss，触发精英升级奖励（可选）并执行通关指令
                    //upgradeSystem.TriggerEliteUpgrade();
                    this.SendCommand(new LevelPassedCommand());
                }

                // 3. 执行回收（Boss 自己也要回收）
                Recycle();
            }
        }






        private void Die()
        {
            var upgradeSystem = this.GetSystem<IUpgradeSystem>();

            if (this.tag == "EnemySmall")
            {
                // 尝试触发时间点升级
                upgradeSystem.TryTriggerSmallEnemyUpgrade();
            }
            else if (this.tag == "EnemyElite")
            {
                // 必定触发精英升级
                upgradeSystem.TriggerEliteUpgrade();
            }
                
        }

        // 在 EnemyController 的死亡处理逻辑中
        private void OnDie()
        {
            var upgradeSystem = this.GetSystem<IUpgradeSystem>();

            // 根据 Tag 判断类型并尝试触发升级
            if (this.gameObject.CompareTag("EnemySmall"))
            {
                upgradeSystem.TryTriggerSmallEnemyUpgrade();
            }
            else if (this.gameObject.CompareTag("EnemyElite")  )
            {
                upgradeSystem.TriggerEliteUpgrade();
            } 

            // 原有的加分和回收逻辑...
            // this.GetModel<GameModel>().Score.Value += mScoreValue;
            // gameObject.Recycle(); 
        }



        private void Recycle()
        {
            this.GetSystem<IPoolSystem>().Recycle(MyPrefabName, gameObject);
        }

        public IArchitecture GetArchitecture() => SpaceWarApp.Interface;
    }
}