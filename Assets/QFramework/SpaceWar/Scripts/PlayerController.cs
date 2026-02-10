using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using QFramework;

namespace QFramework.SpaceWar
{
    // 实现 IController 接口，使其能够访问 App 的模型和系统
    public class PlayerController : MonoBehaviour, IController
    {
        [Header("模型引用")]
        public GameObject SmallModel;
        public GameObject MediumModel;
        public GameObject LargeModel;

        [Header("移动设置")]
        public float MoveSpeed = 4f;

        [Header("子弹设置")]
        private float mFireTimer = 0; 
        private float mTimer = 0f;

        private GameModel mModel;
        private PlayerHPBar mPlayerHPBar; 


        void Awake()
        {
            // 获取模型层引用
            mModel = this.GetModel<GameModel>();

            mPlayerHPBar = GetComponentInChildren<PlayerHPBar>();



            // 监听等级变化（在 PlayerController 的 Awake 或 Start 里）
            mModel.Level.RegisterWithInitValue(level => {
                SmallModel.SetActive(level == 1);
                MediumModel.SetActive(level == 2);
                LargeModel.SetActive(level == 3);
            }).UnRegisterWhenGameObjectDestroyed(gameObject);

            this.RegisterEvent<OnGameOverEvent>(e => {
                this.enabled = false; // 禁用脚本，玩家不能再移动
                Debug.Log("游戏结束，操作已禁用");
            }).UnRegisterWhenGameObjectDestroyed(gameObject);


            // 监听自己的血量变化
            mModel.CurrentHP.RegisterWithInitValue(hp =>
            {
                if (mPlayerHPBar) mPlayerHPBar.UpdateHP(hp);
            }).UnRegisterWhenGameObjectDestroyed(gameObject);


           
        }

        void Update()
        {
            HandleMovement();
            HandleFire(); // 增加发射处理

            // 测试代码：按下空格键模拟吃道具加血，观察模型切换
            if (Input.GetKeyDown(KeyCode.Space))
            {
                // 通过 Command 修改数据，而不是直接修改 Value（符合架构规范）
                this.SendCommand(new PlayerAddHPCommand(90));
            }
        }

        private void HandleMovement()
        {
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");

            Vector3 moveDir = new Vector3(h, v, 0).normalized;
            transform.Translate(moveDir * MoveSpeed * Time.deltaTime);

            // 屏幕边界限制 (假设你的相机是正交 16:9)
            Vector3 pos = transform.position;
            pos.x = Mathf.Clamp(pos.x, -8.5f, 8.5f);
            pos.y = Mathf.Clamp(pos.y, -4.5f, 4.5f);
            transform.position = pos;
        }


        private void HandleFire()
        {
            // 1. 获取射速间隔（从 Model 读取，已经联动了 UpgradePanel 的修改）
            float interval = mModel.CurrentFireRate.Value;

            // 安全性检查：防止 interval 为 0 导致死循环
            if (interval < 0.01f) interval = 0.01f;

            mTimer += Time.deltaTime;

            // 2. 补偿模式发射：只要积攒的时间超过间隔，就发射子弹
            // 使用 while 可以确保在极高射速或掉帧时，子弹发射频率依然是均匀且正确的
            int safetyCount = 0; // 安全计数器，防止意外死循环
            while (mTimer >= interval && safetyCount < 10)
            {
                mTimer -= interval;
                Fire();
                safetyCount++;
            }
        }

        private void Fire()
        {
            this.SendCommand(new FireBulletCommand(transform.position));

            if (mModel.Level.Value == 2)
            {
                this.SendCommand(new FireBulletCommand(transform.position + Vector3.left * 0.5f));
                this.SendCommand(new FireBulletCommand(transform.position + Vector3.right * 0.5f));
            }
            if (mModel.Level.Value == 3)
            {
                this.SendCommand(new FireBulletCommand(transform.position + Vector3.left * 0.5f));
                this.SendCommand(new FireBulletCommand(transform.position + Vector3.left * 1f));
                this.SendCommand(new FireBulletCommand(transform.position + Vector3.right * 0.5f));
                this.SendCommand(new FireBulletCommand(transform.position + Vector3.right * 1f));
            }
        }



        // 必须实现：指定所属的架构
        public IArchitecture GetArchitecture() => SpaceWarApp.Interface;
    }
}


