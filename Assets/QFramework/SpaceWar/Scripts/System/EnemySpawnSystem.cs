using UnityEngine;
using QFramework;
using System.Collections.Generic;

namespace QFramework.SpaceWar
{
    public interface IEnemySpawnSystem : ISystem
    {
        void StartSpawn();
        void StopSpawn();
        void OnUpdate();
    }

    public class EnemySpawnSystem : AbstractSystem, IEnemySpawnSystem
    { 

        // 用于控制生成的计时器（为了避免一帧内瞬间刷出 200 只导致的卡顿）
        private float mSpawnTimer = 0;
        private float mBatchSpawnInterval = 0.1f; // 每 0.1 秒尝试补一次怪


        private bool mIsSpawning = false;
        private float mSmallTimer = 0;
        private int mCurrentMinuteIndex = -1; // 记录当前是第几分钟，防止精英怪重复刷


        //private bool mIsSpawning = false;
        //private float mSmallTimer = 0;
        private float mEliteTimer = 0; // 新增：精英怪独立计时器
        private bool mBossSpawnedInCurrentStage = false; // 用于防止 Boss 重复生成



        //public void OnUpdate()
        //{
        //    if (!mIsSpawning) return;

        //    var diffSystem = this.GetSystem<IDifficultySystem>();
        //    var stage = diffSystem.GetCurrentStage();


        //    // --- 新增：如果当前阶段有 Boss 且已经生成，则不再刷其他怪 ---
        //    if (stage.HasBoss && mBossSpawnedInCurrentStage)
        //    {
        //        return;
        //    }

        //    // --- 1. 处理小怪生成 (均匀) ---
        //    mSmallTimer += Time.deltaTime;
        //    float smallInterval = diffSystem.GetSpawnInterval();

        //    if (mSmallTimer >= smallInterval)
        //    {
        //        mSmallTimer = 0;
        //        SpawnEnemy("EnemySmall", diffSystem.GetTargetHP(), 10);
        //    }

        //    // --- 2. 处理精英怪生成 (均匀分布) ---
        //    mEliteTimer += Time.deltaTime;

        //    // 计算精英怪间隔：60秒 / 阶段期望数量
        //    // 例如第一分钟 3 只，则每 20 秒出一只
        //    float eliteInterval = 60f / stage.EliteEnemyCount;

        //    if (mEliteTimer >= eliteInterval)
        //    {
        //        mEliteTimer = 0;
        //        // 精英怪血量设为当前阶段 TargetHP 的 5 倍
        //        SpawnEnemy("EnemyElite", diffSystem.GetTargetHP() * 5, 100);
        //    }

        //    // --- 3. 处理 Boss 生成 (依然放在阶段最后或特定时间) ---
        //    // Boss 通常不均匀分布，保持在有 Boss 的阶段接近结束时生成
        //    if (stage.HasBoss && !mBossSpawnedInCurrentStage && diffSystem.IsLastFiveSeconds())
        //    {
        //        mBossSpawnedInCurrentStage = true;
        //        SpawnEnemy("EnemyBoss", stage.MaxHP * 5, 2000);
        //    }

        //    // 跨阶段时重置 Boss 标记
        //    if (!stage.HasBoss) mBossSpawnedInCurrentStage = false;
        //}

        public void OnUpdate()
        {
            if (!mIsSpawning) return;

            var diffSystem = this.GetSystem<IDifficultySystem>();
            var stage = diffSystem.GetCurrentStage();

            // --- 新增：如果当前阶段有 Boss 且已经生成，则不再刷其他怪 ---
            if (stage.HasBoss && mBossSpawnedInCurrentStage)
            {
                return;
            }

            // --- 1. 处理小怪生成 ---
            mSmallTimer += Time.deltaTime;
            float smallInterval = diffSystem.GetSpawnInterval();
            if (mSmallTimer >= smallInterval)
            {
                mSmallTimer = 0;
                SpawnEnemy("EnemySmall", diffSystem.GetTargetHP(), 10);
            }

            // --- 2. 处理精英怪生成 ---
            mEliteTimer += Time.deltaTime;
            float eliteInterval = 60f / Mathf.Max(stage.EliteEnemyCount, 1); // 防止除以0
            if (mEliteTimer >= eliteInterval)
            {
                mEliteTimer = 0;
                SpawnEnemy("EnemyElite", diffSystem.GetTargetHP() * 5, 100);
            }

            // --- 3. 处理 Boss 生成 ---
            if (stage.HasBoss && !mBossSpawnedInCurrentStage && diffSystem.IsLastFiveSeconds())
            {
                mBossSpawnedInCurrentStage = true;
                // 注意：这里血量建议用 stage.MaxHP 的倍率，2000 为初始分数
                SpawnEnemy("EnemyBoss", stage.MaxHP * 10, 2000);

                // 可选：生成 Boss 时可以发送一个事件，让 UI 显示 "WARNING" 字样
                // this.SendEvent<OnBossSpawnedEvent>();
            }

            if (!stage.HasBoss) mBossSpawnedInCurrentStage = false;
        }


        private void MaintainEnemyCount()
        {
            var difficultySystem = this.GetSystem<IDifficultySystem>();
            var stage = difficultySystem.GetCurrentStage();

            // 1. 获取当前场上所有怪物的数量
            // 注意：请确保你的怪物 Prefab 挂了相应的 Tag
            int currentSmallCount = GameObject.FindGameObjectsWithTag("EnemySmall").Length;
            int currentEliteCount = GameObject.FindGameObjectsWithTag("EnemyElite").Length;

            // 2. 补齐小怪
            if (currentSmallCount < stage.SmallEnemyCount)
            {
                // 每次补位不多于 5 个，防止瞬时卡顿
                int needToSpawn = Mathf.Min(stage.SmallEnemyCount - currentSmallCount, 5);
                for (int i = 0; i < needToSpawn; i++)
                {
                    SpawnEnemy("EnemySmall", difficultySystem.GetTargetHP(), 10);
                }
            }

            // 3. 补齐精英怪
            if (currentEliteCount < stage.EliteEnemyCount)
            {
                // 精英怪血量设定为普通怪的 5 倍
                SpawnEnemy("EnemyElite", difficultySystem.GetTargetHP() * 5, 100);
            }

            // 4. 处理 Boss (如果阶段允许且场上没有 Boss)
            if (stage.HasBoss && GameObject.FindGameObjectsWithTag("EnemyBoss").Length == 0)
            {
                SpawnEnemy("EnemyBoss", stage.MaxHP, 2000);
            }
        }
         

        private void SpawnEnemy(string prefabName, int hp, int score)
        {
            var pool = this.GetSystem<IPoolSystem>();
            GameObject obj = pool.Allocate(prefabName);

            // 随机生成位置
            obj.transform.position = new Vector3(Random.Range(-4f, 4f), 10f, 0);

            var controller = obj.GetComponent<EnemyController>();
            controller.Init(hp, score);
            controller.MyPrefabName = prefabName;

            // 确保组件和 Tag 同步
            obj.tag = prefabName;
        }

        public void StartSpawn()
        {
            mIsSpawning = true;
            mSmallTimer = 0;
            mEliteTimer = 0;
        }

        public void StopSpawn() => mIsSpawning = false;
        protected override void OnInit() { }
         
    }
}