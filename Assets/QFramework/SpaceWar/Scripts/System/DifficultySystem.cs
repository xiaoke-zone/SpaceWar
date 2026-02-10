using UnityEngine;
using QFramework;
using System.Collections.Generic;

namespace QFramework.SpaceWar
{
    
    public interface IDifficultySystem : ISystem
    {
        void SetLevel(int levelIndex); // 联动：进入关卡时设置当前关卡
        int GetCurrentLevel(); // 新增：让外部能获取当前是第几关
        DifficultyStage GetCurrentStage();
        BuffValueConfig GetCurrentBuffConfig();
        int GetTargetHP();
        float GetSpawnInterval(); 
        bool IsLastFiveSeconds(); // 新增：判断是否处于每一分钟的最后5秒


        // --- 新增接口 ---
        int GetTotalWaves();       // 获取当前关总波次
        int GetCurrentWave();      // 获取当前是第几波
        bool IsLastWave();         // 是否是最后一波
    }


    public class DifficultySystem : AbstractSystem, IDifficultySystem
    {
       // ======================== 核心自定义配置 ========================
        
        // 1. 关卡字典：在这里自定义每一关的长度和难度
        private readonly Dictionary<int, LevelConfig> mLevelConfigs = new Dictionary<int, LevelConfig>()
        {
            { 1, new LevelConfig { TotalMinutes = 1, DifficultyMult = 1.0f } }, // 第1关：3分钟
            { 2, new LevelConfig { TotalMinutes = 2, DifficultyMult = 1.5f } }, // 第2关：5分钟
            { 3, new LevelConfig { TotalMinutes = 3, DifficultyMult = 2.0f } }, // 第3关：5分钟
            { 4, new LevelConfig { TotalMinutes = 4, DifficultyMult = 3.0f } }, // 第4关：8分钟
            { 5, new LevelConfig { TotalMinutes = 5, DifficultyMult = 5.0f } } // 第5关：10分钟
        };

        // 2. Buff 模板配置：定义 0~5 分钟的基础 Buff 强度
        private readonly BuffValueConfig[] mBuffTemplates = new BuffValueConfig[]
        {
            new BuffValueConfig { CommonAtk = 10,  CommonFireRate = 0.25f, CommonCritRate = 0.05f, CommonCritDmg = 0.10f, EpicAtkMult = 2f, EpicCritRate = 0.10f, EpicCritDmg = 0.20f },
            new BuffValueConfig { CommonAtk = 20,  CommonFireRate = 0.50f, CommonCritRate = 0.10f, CommonCritDmg = 0.20f, EpicAtkMult = 2f, EpicCritRate = 0.20f, EpicCritDmg = 0.40f },
            new BuffValueConfig { CommonAtk = 40,  CommonFireRate = 0.50f, CommonCritRate = 0.10f, CommonCritDmg = 0.20f, EpicAtkMult = 2f, EpicCritRate = 0.20f, EpicCritDmg = 0.40f },
            new BuffValueConfig { CommonAtk = 80,  CommonFireRate = 1.00f, CommonCritRate = 0.20f, CommonCritDmg = 0.40f, EpicAtkMult = 4f, EpicCritRate = 0.40f, EpicCritDmg = 0.80f },
            new BuffValueConfig { CommonAtk = 160, CommonFireRate = 2.00f, CommonCritRate = 0.20f, CommonCritDmg = 0.40f, EpicAtkMult = 4f, EpicCritRate = 0.40f, EpicCritDmg = 0.80f }
        };

        // ================================================================
 

        private int mCurrentLevel = 1;

      

        //private int mCurrentLevel = 1;
        private float mLevelMultiplier => 1f + (mCurrentLevel - 1) * 0.5f; // 每升一关，难度提升50%


        protected override void OnInit() { }


        public void SetLevel(int levelIndex)
        {
            mCurrentLevel = levelIndex;
        }

        // 实现新增的接口方法
        public int GetCurrentLevel()
        {
            return mCurrentLevel;
        }


       

        /// <summary>
        /// 核心方法：获取当前关卡和当前时间的难度阶段
        /// </summary>
        public DifficultyStage GetCurrentStage()
        {
            float currentTime = Time.timeSinceLevelLoad;
            int currentMinute = Mathf.FloorToInt(currentTime / 60f);

            // 获取当前关卡配置，防止越界
            if (!mLevelConfigs.TryGetValue(mCurrentLevel, out var config))
            {
                config = new LevelConfig { TotalMinutes = 5, DifficultyMult = 1f };
            }

            // 计算当前处于第几分钟（不能超过关卡上限）
            int effectiveMinute = Mathf.Min(currentMinute, config.TotalMinutes - 1);

            // 基础难度随分钟自然爬升
            float minuteProgress = effectiveMinute * 1.0f;

            // 是否是本关的最后一分钟？
            bool isLastMinute = (effectiveMinute == config.TotalMinutes - 1);

            return new DifficultyStage
            {
                StartTime = effectiveMinute * 60,
                EndTime = (effectiveMinute + 1) * 60,
                // HP 随分钟基础值 * 关卡倍率
                MinHP = Mathf.RoundToInt((10 + effectiveMinute * 50) * config.DifficultyMult),
                MaxHP = Mathf.RoundToInt((60 + effectiveMinute * 100) * config.DifficultyMult),
                // 刷怪数量随分钟增加
                SmallEnemyCount = 30 + effectiveMinute * 20,
                EliteEnemyCount = 2 + (effectiveMinute / 2),
                // 关键点：只有在本关最后一分钟才会生成 Boss
                HasBoss = isLastMinute
            };
        }



 

        public float GetSpawnInterval()
        {
            var stage = GetCurrentStage();
            // 60秒除以小怪数量得出生成间隔
            return 60f / Mathf.Max(stage.SmallEnemyCount, 1);
        }

        public bool IsLastFiveSeconds()
        {
            float currentTime = Time.timeSinceLevelLoad;
            // 获取下一分钟的时间戳
            float nextMinuteMark = (Mathf.FloorToInt(currentTime / 60f) + 1) * 60f;
            return (nextMinuteMark - currentTime) <= 5.0f;
        }


 

        public int GetTargetHP()
        {
            float currentTime = Time.timeSinceLevelLoad;
            var stage = GetCurrentStage();
            float progress = Mathf.InverseLerp(stage.StartTime, stage.EndTime, currentTime);
            return Mathf.RoundToInt(Mathf.Lerp(stage.MinHP, stage.MaxHP, progress));
        }



 

        public BuffValueConfig GetCurrentBuffConfig()
        {
            int currentMinute = Mathf.FloorToInt(Time.timeSinceLevelLoad / 60f);
            // 索引取余或 Clamp，保证长时间游玩不会报错
            int index = Mathf.Clamp(currentMinute, 0, mBuffTemplates.Length - 1);
            return mBuffTemplates[index];
        }


        //public int GetTotalWaves()
        //{
        //    if (mLevelConfigs.TryGetValue(mCurrentLevel, out var config))
        //        return config.TotalMinutes;
        //    return 5;
        //}

        // --- 修改：获取当前关总波次 (每分钟3波) ---
        public int GetTotalWaves()
        {
            if (mLevelConfigs.TryGetValue(mCurrentLevel, out var config))
            {
                // 原来是 TotalMinutes，现在每一分钟有 3 波
                return config.TotalMinutes * 3;
            }
            return 15; // 默认 5 分钟的话就是 15 波
        }

        // --- 修改：获取当前是第几波 (每 20 秒一波) ---
        public int GetCurrentWave()
        {
            float currentTime = Time.timeSinceLevelLoad;
            if (currentTime < 0.1f) return 1;

            // 将 60f 改为 20f
            // 0-20s 是第1波，20-40s 是第2波，以此类推
            int wave = Mathf.FloorToInt(currentTime / 20f) + 1;

            return Mathf.Min(wave, GetTotalWaves());
        }

        public bool IsLastWave()
        {
            return GetCurrentWave() == GetTotalWaves();
        }

        //public int GetCurrentWave()
        //{
        //    // timeSinceLevelLoad / 60 得到当前波次索引，+1 变成直观数字
        //    int wave = Mathf.FloorToInt(Time.timeSinceLevelLoad / 60f) + 1;
        //    return Mathf.Min(wave, GetTotalWaves());
        //}


        //public int GetCurrentWave()
        //{
        //    float currentTime = Time.timeSinceLevelLoad;
        //    // 如果关卡刚开始，确保返回 1
        //    if (currentTime < 0.1f) return 1;

        //    //int wave = Mathf.FloorToInt(currentTime / 60f) + 1;
        //    int wave = Mathf.FloorToInt(currentTime / 60f) + 1;
        //    return Mathf.Min(wave, GetTotalWaves());
        //}

        //public bool IsLastWave()
        //{
        //    return GetCurrentWave() == GetTotalWaves();
        //}

    }
}